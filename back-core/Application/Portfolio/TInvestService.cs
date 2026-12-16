using System.Text.Json;
using API.Infrastructure.Integrations.TBank.Contracts;
using API.Infrastructure.Integrations.TBank;
using API.Infrastructure.Persistence;
using API.Application.Portfolio.Models;
using API.Infrastructure.DependencyInjection;
using API.Infrastructure.Persistence.Entities;
using API.Infrastructure.Logging;
using Microsoft.EntityFrameworkCore;
using PortfolioEntity = API.Infrastructure.Persistence.Entities.Portfolio;

namespace API.Application.Portfolio;

public class TInvestService(TInvestProxy proxy, EntityStorage storage) : IScopedDependency
{
    private const string OpenStatus = "ACCOUNT_STATUS_OPEN";
    private const string ClosedStatus = "ACCOUNT_STATUS_CLOSED";
    private const string ReadOnlyAccess = "ACCOUNT_ACCESS_LEVEL_READ_ONLY";
    private const string PortfolioCurrency = "RUB";
    private static readonly DateTimeOffset CouponCalendarEnd = new(2040, 12, 31, 23, 59, 59, TimeSpan.Zero);

    public async Task<TInvestAccount[]> GetAllAccountsAsync(string accessToken)
    {
        var accounts = await proxy.GetTInvestAccount(accessToken);

        return accounts.Accounts.Select(x => new TInvestAccount
        {
            Id = x.Id,
            Name = GetAccountName(x),
            Type = x.Type,
            IsReadonly = x.AccessLevel == ReadOnlyAccess,
            IsClosed = IsClosed(x)
        }).ToArray();
    }

    public async Task SaveAccountAsync(string accessToken, string[] brokerAccountIds, int userId, bool force = false)
    {
        if (brokerAccountIds is not { Length: > 0 })
            throw new TInvestAccountValidationException("Выберите хотя бы один счёт Т-Инвестиций.");

        var accounts = await proxy.GetTInvestAccount(accessToken, includeAllStatuses: true);

        await SavePortfoliosAsync(accounts.Accounts, brokerAccountIds, userId);
        foreach (var brokerAccountId in brokerAccountIds)
            await SyncPositionsAsync(accessToken, brokerAccountId, userId, force);
    }

    public async Task<bool> SyncPositionsAsync(string accessToken, string brokerAccountId, int userId, bool force = false)
    {
        try
        {
            var portfolioId = await storage.Select<PortfolioEntity>()
                .Where(x => x.UserId == userId && x.BrokerAccountId == brokerAccountId)
                .OrderBy(x => x.Id)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync();
            if (portfolioId is null)
            {
                Logger.Warn("Позиции не отсинхронизировали, счёт не нашли");
                return false;
            }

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
            var names = await SyncInstrumentsAsync(accessToken, portfolio.Positions, force);
            await storage.CreateAsync(snapshot);

            LogSyncResult("позиций", snapshot.Positions.Count, snapshot.Positions.Select(position =>
                Guid.TryParse(position.BrokerInstrumentUid, out var uid) && names.TryGetValue(uid, out var name)
                    ? name
                    : position.Ticker));
            return true;
        }
        catch (Exception ex)
        {
            Logger.Error("Упс... Не получилось отсинхронизировать позиции", ex);
            throw;
        }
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
                Type = Enum.IsDefined((PortfolioPositionType)position.Type)
                    ? (PortfolioPositionType)position.Type
                    : PortfolioPositionType.Unknown,
                Currency = position.Currency,
                Quantity = position.Quantity,
                AveragePurchasePrice = position.AveragePurchasePrice
            }).ToArray()
        };
    }

    private async Task<Dictionary<Guid, string>> SyncInstrumentsAsync(
        string accessToken, TInvestPortfolioPosition[] positions, bool force = false)
    {
        var instruments = positions
            .Select(position => (Uid: Guid.TryParse(position.InstrumentUid, out var uid) ? uid : Guid.Empty,
                position.InstrumentType, position.Ticker))
            .Where(position => position.Uid != Guid.Empty)
            .DistinctBy(position => position.Uid)
            .ToArray();
        var uids = instruments.Select(instrument => instrument.Uid).ToArray();

        var cached = await storage.Select<AssetInstrument>()
            .AsNoTracking()
            .Where(instrument => uids.Contains(instrument.InstrumentUid))
            .ToDictionaryAsync(instrument => instrument.InstrumentUid);
        var names = cached.Values.Where(instrument => !string.IsNullOrWhiteSpace(instrument.Name))
            .ToDictionary(instrument => instrument.InstrumentUid, instrument => instrument.Name!);
        var updatedNames = new List<string>();
        var dividendNames = new List<string>();
        var couponNames = new List<string>();
        var couponPeriodCount = 0;
        foreach (var (uid, type, ticker) in instruments)
        {
            var label = names.GetValueOrDefault(uid) ?? ticker ?? uid.ToString();
            try
            {
                cached.TryGetValue(uid, out var instrument);
                if (force || !names.ContainsKey(uid))
                {
                    var updated = await SyncInstrumentNameAsync(accessToken, uid, instrument);
                    if (updated?.Name is { } updatedName)
                    {
                        instrument = updated;
                        label = updatedName;
                        names[uid] = label;
                        updatedNames.Add(label);
                    }
                }

                if (instrument is null)
                    continue;

                var now = DateTimeOffset.UtcNow;
                switch (type)
                {
                    case "share":
                        if (await SyncDividendAsync(accessToken, uid, instrument.Id, now, force))
                            dividendNames.Add(label);
                        break;
                    case "bond":
                        var count = await SyncCouponsAsync(accessToken, uid, instrument.Id, now, force);
                        if (count > 0)
                        {
                            couponPeriodCount += count;
                            couponNames.Add(label);
                        }
                        break;
                }
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                Logger.Error($"Упс... В Т-Инвестициях не нашли данные по {label}, пошли дальше", ex);
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            {
                Logger.Error($"Упс... Упёрлись в лимит Т-Инвестиций на {label}, дальше пока не стучим", ex);
                break;
            }
        }

        LogSyncResult("инструментов в справочнике", updatedNames.Count, updatedNames);
        LogSyncResult("дивидендных выплат", dividendNames.Count, dividendNames);
        LogSyncResult("купонных периодов", couponPeriodCount, couponNames);
        return names;
    }

    private static void LogSyncResult(string what, int count, IEnumerable<string> names)
    {
        if (count == 0)
            Logger.Warn($"Отсинхронизировали {what}: 0");
        else
            Logger.Success($"Отсинхронизировали {what}: {count}. Вот что записали: {string.Join(", ", names)}");
    }

    private async Task<AssetInstrument?> SyncInstrumentNameAsync(string accessToken, Guid uid, AssetInstrument? instrument)
    {
        var details = (await proxy.GetTInvestInstrument(accessToken, uid.ToString(), figi: null)).Instrument;
        if (details is null || !Guid.TryParse(details.Uid, out var returnedUid) || returnedUid != uid
            || string.IsNullOrWhiteSpace(details.Name))
            return null;

        var figi = string.IsNullOrWhiteSpace(details.Figi) ? null : details.Figi.Trim();
        var name = details.Name.Trim();
        if (instrument is null)
        {
            return await storage.CreateEntityAsync(new AssetInstrument
            {
                InstrumentUid = uid,
                Figi = figi,
                Name = name
            });
        }

        instrument.Figi = figi ?? instrument.Figi;
        instrument.Name = name;
        await storage.UpdateAsync(instrument);
        return instrument;
    }

    private async Task<bool> SyncDividendAsync(
        string accessToken, Guid uid, int instrumentId, DateTimeOffset now, bool force = false)
    {
        var payout = await storage.Select<AssetPayout>().AsNoTracking()
            .SingleOrDefaultAsync(x => x.AssetInstrumentId == instrumentId);
        if (!force && payout?.SyncDate >= now.AddDays(-14))
            return false;

        var from = now.AddMonths(-12);
        var response = await proxy.GetDividends(accessToken, uid.ToString(), from, now.AddMonths(12));
        var dividends = response.Dividends
            .Where(x => x.DividendNet?.Currency is { Length: 3 }
                        && !string.Equals(x.DividendType, "Cancelled", StringComparison.OrdinalIgnoreCase))
            .ToArray();
        var selected = dividends
                           .Where(x => x.DeclaredDate <= now && (x.PaymentDate ?? x.RecordDate) > now)
                           .OrderByDescending(x => x.DeclaredDate)
                           .ThenByDescending(x => x.PaymentDate ?? x.RecordDate)
                           .FirstOrDefault()
                       ?? dividends.Where(x => x.PaymentDate >= from && x.PaymentDate <= now)
                           .OrderByDescending(x => x.PaymentDate)
                           .FirstOrDefault();

        if (selected is null)
        {
            if (payout is not null)
                await storage.DeleteAsync(payout);
            return false;
        }

        payout ??= new AssetPayout
        {
            AssetInstrumentId = instrumentId,
            Currency = selected.DividendNet!.Currency!
        };
        payout.Amount = selected.DividendNet!.ToDecimal();
        payout.Currency = selected.DividendNet.Currency!;
        payout.Percentage = selected.YieldValue?.ToDecimal();
        payout.PaymentDate = selected.PaymentDate is { } date ? DateOnly.FromDateTime(date.UtcDateTime) : null;
        payout.SyncDate = DateTimeOffset.UtcNow;
        if (payout.Id == 0)
            await storage.CreateAsync(payout);
        else
            await storage.UpdateAsync(payout);
        return true;
    }

    private async Task<int> SyncCouponsAsync(
        string accessToken, Guid uid, int instrumentId, DateTimeOffset now, bool force = false)
    {
        var existing = await storage.Select<AssetCouponPeriod>().AsNoTracking()
            .Where(x => x.AssetInstrumentId == instrumentId)
            .ToListAsync();
        if (!force && existing.Count > 0 && existing.All(x => x.SyncDate >= now.AddDays(-14)))
            return 0;

        if (CouponCalendarEnd < now)
        {
            if (existing.Count > 0)
                await storage.SaveCouponPeriodsAsync(existing, []);
            return 0;
        }

        var response = await proxy.GetBondCoupons(accessToken, uid.ToString(), now, CouponCalendarEnd);
        var syncDate = DateTimeOffset.UtcNow;
        var periods = new List<AssetCouponPeriod>();
        AssetCouponPeriod? period = null;
        long? previousNumber = null;
        foreach (var coupon in response.Events.OrderBy(x => x.CouponDate).ThenBy(x => x.CouponNumber))
        {
            if (coupon.CouponDate is not { } date || coupon.PayOneBond?.Currency is not { Length: 3 } currency)
            {
                period = null;
                continue;
            }
            if (date < now || date > CouponCalendarEnd)
                continue;

            var paymentDate = DateOnly.FromDateTime(date.UtcDateTime);
            var amount = coupon.PayOneBond.ToDecimal();
            var frequency = GetCouponFrequency(coupon.CouponPeriod);
            var consecutive = previousNumber is null || coupon.CouponNumber is null
                                                     || coupon.CouponNumber == previousNumber + 1;
            if (period is not null && consecutive && period.Amount == amount
                && period.Currency == currency && period.PaymentFrequency == frequency)
            {
                period.EndDate = paymentDate;
            }
            else
            {
                period = new AssetCouponPeriod
                {
                    AssetInstrumentId = instrumentId,
                    Amount = amount,
                    Currency = currency,
                    StartDate = paymentDate,
                    EndDate = paymentDate,
                    PaymentFrequency = frequency,
                    SyncDate = syncDate
                };
                periods.Add(period);
            }

            previousNumber = coupon.CouponNumber;
        }

        await storage.SaveCouponPeriodsAsync(existing, periods);
        return periods.Count;
    }

    private static CouponPaymentFrequency GetCouponFrequency(int? days) => days switch
    {
        >= 28 and <= 31 => CouponPaymentFrequency.Monthly,
        >= 59 and <= 62 => CouponPaymentFrequency.EveryTwoMonths,
        >= 89 and <= 93 => CouponPaymentFrequency.Quarterly,
        >= 181 and <= 184 => CouponPaymentFrequency.Semiannual,
        365 or 366 => CouponPaymentFrequency.Annual,
        null or <= 0 => CouponPaymentFrequency.Unknown,
        _ => CouponPaymentFrequency.Irregular
    };

    private async Task SavePortfoliosAsync(Account[] accounts, string[] brokerAccountIds, int userId)
    {
        var selectedAccounts = brokerAccountIds
            .Distinct(StringComparer.Ordinal)
            .Select(id => GetValidatedAccount(accounts, id))
            .ToArray();

        var existingIds = await storage.Select<PortfolioEntity>()
            .Where(portfolio => portfolio.UserId == userId)
            .Select(portfolio => portfolio.BrokerAccountId)
            .ToListAsync();
        var existingAccounts = existingIds.ToHashSet(StringComparer.Ordinal);

        var newPortfolios = selectedAccounts
            .Where(account => !existingAccounts.Contains(account.Id))
            .Select(account => new PortfolioEntity
            {
                UserId = userId,
                Name = GetAccountName(account),
                BrokerAccountId = account.Id
            })
            .ToArray();

        if (newPortfolios.Length > 0)
            await storage.CreateManyEntityAsync(newPortfolios);
    }

    private static Holdings MapPosition(TInvestPortfolioPosition position)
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

        return new Holdings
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

    private static string GetAccountName(Account account) =>
        string.IsNullOrWhiteSpace(account.Name) ? account.Id : account.Name;

    private static bool IsClosed(Account account) =>
        account.Status == ClosedStatus
        || (account.ClosedDate is { } closedDate && closedDate != DateTimeOffset.UnixEpoch);
}
