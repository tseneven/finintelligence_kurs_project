using System.Text.Json;
using API.Application.DTO;
using API.Application.DTO.TInvest;
using API.Infrastructure.DependencyInjection;
using API.Infrastructure.Entities;
using API.Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;

namespace API.Application.Services.TBankIntegation;

public class TInvestService(TInvestProxy proxy, EntityStorage storage) : IScopedDependency
{
    private const string OpenStatus = "ACCOUNT_STATUS_OPEN";
    private const string ClosedStatus = "ACCOUNT_STATUS_CLOSED";
    private const string ReadOnlyAccess = "ACCOUNT_ACCESS_LEVEL_READ_ONLY";
    private const string PortfolioCurrency = "RUB";

    public async Task<TInvestAccount[]> GetAllAccountsAsync(string accessToken)
    {
        var accounts = await proxy.GetTInvestAccount(accessToken);

        return accounts.Accounts.Select(x => new TInvestAccount
        {
            Id = x.Id,
            Name = x.Name,
            Type = x.Type,
            IsReadonly = x.AccessLevel == ReadOnlyAccess,
            IsClosed = IsClosed(x)
        }).ToArray();
    }

    public async Task SaveAccountAsync(string accessToken, string[] brokerAccountIds, int userId)
    {
        if (brokerAccountIds is not { Length: > 0 })
            throw new TInvestAccountValidationException("Выберите хотя бы один счёт Т-Инвестиций.");

        var accounts = await proxy.GetTInvestAccount(accessToken, includeAllStatuses: true);

        await SavePortfoliosAsync(accounts.Accounts, brokerAccountIds, userId);
        foreach (var brokerAccountId in brokerAccountIds)
            await SyncPositionsAsync(accessToken, brokerAccountId, userId);
    }

    public async Task<bool> SyncPositionsAsync(string accessToken, string brokerAccountId, int userId)
    {
        var portfolioId = await storage.Select<Portfolio>()
            .Where(x => x.UserId == userId && x.BrokerAccountId == brokerAccountId)
            .OrderBy(x => x.Id)
            .Select(x => (int?)x.Id)
            .FirstOrDefaultAsync();
        if (portfolioId is null)
            return false;

        var snapshot = new PortfolioSnapshot
        {
            PortfolioId = portfolioId.Value,
            BrokerAccountId = brokerAccountId,
            Currency = PortfolioCurrency
        };

        var portfolioTask = proxy.GetTInvestPortfolio(accessToken, brokerAccountId);
        var positionsTask = proxy.GetTInvestPositions(accessToken, brokerAccountId);
        await Task.WhenAll(portfolioTask, positionsTask);

        var portfolio = await portfolioTask;
        if (portfolio.AccountId != brokerAccountId || portfolio.Positions is null)
            throw new JsonException("Т-Инвестиции вернули некорректный ответ при запросе позиций.");

        var positions = await positionsTask;
        if (positions.Money is null || positions.LimitsLoadingInProgress
            || (positions.AccountId is not null && positions.AccountId != brokerAccountId))
            throw new JsonException("Т-Инвестиции не вернули остаток денег по счёту.");

        snapshot.CashBalance = positions.Money
            .Where(x => string.Equals(x.Currency, PortfolioCurrency, StringComparison.OrdinalIgnoreCase))
            .Sum(x => x.ToDecimal());
        snapshot.Positions = portfolio.Positions.Select(MapPosition).ToList();
        await storage.CreateAsync(snapshot);

        return true;
    }

    public async Task<PortfolioSnapshotDto?> GetLatestSnapshotAsync(string brokerAccountId, int userId)
    {
        var snapshot = await storage.Select<PortfolioSnapshot>()
            .AsNoTracking()
            .Where(x => x.Portfolio.BrokerAccountId == brokerAccountId && x.Portfolio.UserId == userId)
            .OrderByDescending(x => x.CreationTime)
            .ThenByDescending(x => x.Id)
            .Include(x => x.Positions)
            .FirstOrDefaultAsync();
        if (snapshot is null)
            return null;

        return new PortfolioSnapshotDto
        {
            Id = snapshot.Id,
            BrokerAccountId = snapshot.BrokerAccountId,
            CreationTime = snapshot.CreationTime,
            Currency = snapshot.Currency,
            CashBalance = snapshot.CashBalance,
            Positions = snapshot.Positions.Select(position => new PortfolioSnapshotPositionDto
            {
                Id = position.Id,
                BrokerInstrumentUid = position.BrokerInstrumentUid,
                Ticker = position.Ticker,
                Name = position.Name,
                Type = position.Type,
                Currency = position.Currency,
                Quantity = position.Quantity,
                AveragePurchasePrice = position.AveragePurchasePrice
            }).ToArray()
        };
    }

    private async Task SavePortfoliosAsync(Account[] accounts, string[] brokerAccountIds, int userId)
    {
        await storage.CreateManyEntityAsync(brokerAccountIds
            .Distinct(StringComparer.Ordinal)
            .Select(id => GetValidatedAccount(accounts, id))
            .Select(account => new Portfolio
            {
                UserId = userId,
                Name = account.Name,
                BrokerAccountId = account.Id
            })
            .ToArray());
    }

    private static PortfolioPosition MapPosition(TInvestPortfolioPosition position)
    {
        if (string.IsNullOrWhiteSpace(position.InstrumentUid) || position.Quantity is null)
            throw new JsonException("В позиции Т-Инвестиций отсутствует UID инструмента или количество.");

        if (string.IsNullOrWhiteSpace(position.Ticker))
            throw new JsonException($"Т-Инвестиции не вернули тикер инструмента «{position.InstrumentUid}».");

        var type = position.InstrumentType switch
        {
            "share" => PortfolioPositionType.Share,
            "bond" => PortfolioPositionType.Bond,
            "etf" => PortfolioPositionType.Etf,
            "currency" => PortfolioPositionType.Currency,
            "futures" => PortfolioPositionType.Futures,
            "option" => PortfolioPositionType.Option,
            _ => PortfolioPositionType.Unknown
        };

        return new PortfolioPosition
        {
            BrokerInstrumentUid = position.InstrumentUid,
            Ticker = position.Ticker,
            Type = (short)type,
            Currency = (position.AveragePositionPrice?.Currency ?? position.CurrentPrice?.Currency ?? PortfolioCurrency)
                .ToUpperInvariant(),
            Quantity = position.Quantity.ToDecimal(),
            AveragePurchasePrice = position.AveragePositionPrice?.ToDecimal()
        };
    }

    private static Account GetValidatedAccount(Account[] accounts, string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new TInvestAccountValidationException("В списке выбранных счетов есть пустой идентификатор.");

        var account = accounts.FirstOrDefault(x => x.Id == id);
        if (account is null)
            throw new TInvestAccountValidationException($"Счёт Т-Инвестиций «{id}» недоступен по указанному токену.");

        if (IsClosed(account))
            throw new TInvestAccountValidationException($"Счёт Т-Инвестиций «{id}» закрыт.");

        if (account.Status != OpenStatus)
            throw new TInvestAccountValidationException($"Счёт Т-Инвестиций «{id}» должен иметь статус {OpenStatus}.");

        if (account.AccessLevel != ReadOnlyAccess)
            throw new TInvestAccountValidationException(
                $"Для счёта Т-Инвестиций «{id}» нужен доступ только на чтение ({ReadOnlyAccess}).");

        return account;
    }

    private static bool IsClosed(Account account) =>
        account.Status == ClosedStatus
        || (account.ClosedDate is { } closedDate && closedDate != DateTimeOffset.UnixEpoch);
}
