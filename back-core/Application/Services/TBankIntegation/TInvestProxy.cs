using System.Net.Http.Headers;
using System.Text.Json.Serialization;
using API.Infrastructure.DependencyInjection;

namespace API.Application.Services.TBankIntegation;

public class TInvestProxy(HttpClient client) : IScopedDependency
{
    public async Task<TInvestAccountsResponse> GetTInvestAccount(string accessToken, bool includeAllStatuses = false)
    {
        var account = await PostAsync<TInvestAccountsResponse, TInvestAccountsRequest>(
            "https://invest-public-api.tbank.ru/rest/tinkoff.public.invest.api.contract.v1.UsersService/GetAccounts", accessToken,
            new TInvestAccountsRequest
            {
                Status = includeAllStatuses ? "ACCOUNT_STATUS_ALL" : "ACCOUNT_STATUS_OPEN"
            });

        return account;
    }

    public Task<TInvestPortfolioResponse> GetTInvestPortfolio(string accessToken, string accountId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accountId);

        return PostAsync<TInvestPortfolioResponse, TInvestPortfolioRequest>(
            "https://invest-public-api.tbank.ru/rest/tinkoff.public.invest.api.contract.v1.OperationsService/GetPortfolio",
            accessToken,
            new TInvestPortfolioRequest { AccountId = accountId });
    }

    public Task<TInvestPositionsResponse> GetTInvestPositions(string accessToken, string accountId)
    {
        return PostAsync<TInvestPositionsResponse, TInvestPortfolioRequest>(
            "https://invest-public-api.tbank.ru/rest/tinkoff.public.invest.api.contract.v1.OperationsService/GetPositions",
            accessToken, new TInvestPortfolioRequest { AccountId = accountId });
    }

    private async Task<TResponse> PostAsync<TResponse, TRequest>(string path, string accessToken, TRequest request) where TResponse : class
    {
        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, path);
        
        httpRequest.Content = JsonContent.Create(request);
        httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken.Trim());

        using var response = await client.SendAsync(httpRequest);
        response.EnsureSuccessStatusCode();
    
        return await response.Content.ReadFromJsonAsync<TResponse>() ?? throw new System.Text.Json.JsonException("Empty T-Invest response");
    }
}

public class TInvestAccountsRequest
{
    // Фильтр по статусу счёта.
    [JsonPropertyName("status")] public required string Status { get; init; }
}

public class TInvestAccountsResponse
{
    // Счета, доступные по токену.
    [JsonPropertyName("accounts")] public Account[] Accounts { get; set; } = [];
}

public class Account
{
    // ID брокерского счёта.
    [JsonPropertyName("id")] public string Id { get; set; }

    // Тип счёта.
    [JsonPropertyName("type")] public string Type { get; set; }

    // Название счёта.
    [JsonPropertyName("name")] public string Name { get; set; }

    // Статус счёта.
    [JsonPropertyName("status")] public string Status { get; set; }

    // Дата открытия.
    [JsonPropertyName("openedDate")] public DateTime OpenedDate { get; set; }

    // Дата закрытия, если указана.
    [JsonPropertyName("closedDate")] public DateTimeOffset? ClosedDate { get; set; }

    // Уровень доступа к счёту.
    [JsonPropertyName("accessLevel")] public string AccessLevel { get; set; }
}

public class TInvestPortfolioRequest
{
    // ID счёта для запроса портфеля.
    [JsonPropertyName("accountId")] public required string AccountId { get; set; }
}

public class TInvestPortfolioResponse
{
    // ID счёта портфеля.
    [JsonPropertyName("accountId")] public string? AccountId { get; set; }

    // Позиции портфеля.
    [JsonPropertyName("positions")] public TInvestPortfolioPosition[] Positions { get; set; } = [];
}

public class TInvestPositionsResponse
{
    [JsonPropertyName("accountId")] public string? AccountId { get; set; }
    [JsonPropertyName("money")] public TInvestMoneyValue[] Money { get; set; } = [];
    [JsonPropertyName("limitsLoadingInProgress")] public bool LimitsLoadingInProgress { get; set; }
}

public class TInvestPortfolioPosition
{
    // FIGI инструмента.
    [JsonPropertyName("figi")] public string? Figi { get; set; }

    // UID инструмента.
    [JsonPropertyName("instrumentUid")] public string? InstrumentUid { get; set; }

    // UID позиции.
    [JsonPropertyName("positionUid")] public string? PositionUid { get; set; }

    // Тикер инструмента.
    [JsonPropertyName("ticker")] public string? Ticker { get; set; }

    // Код секции торгов.
    [JsonPropertyName("classCode")] public string? ClassCode { get; set; }

    // Тип инструмента.
    [JsonPropertyName("instrumentType")] public string? InstrumentType { get; set; }

    // Количество в штуках.
    [JsonPropertyName("quantity")] public TInvestQuotation? Quantity { get; set; }

    // Средняя цена покупки.
    [JsonPropertyName("averagePositionPrice")] public TInvestMoneyValue? AveragePositionPrice { get; set; }

    // Текущая цена за штуку.
    [JsonPropertyName("currentPrice")] public TInvestMoneyValue? CurrentPrice { get; set; }

    // Признак блокировки.
    [JsonPropertyName("blocked")] public bool Blocked { get; set; }
}

public class TInvestQuotation
{
    // Целая часть строкой.
    [JsonPropertyName("units")] public string? Units { get; set; }

    // Дробная часть в миллиардных долях.
    [JsonPropertyName("nano")] public int Nano { get; set; }

    public decimal ToDecimal() => TInvestNumbers.ToDecimal(Units, Nano);
}

public class TInvestMoneyValue : TInvestQuotation
{
    // Код валюты ISO 4217.
    [JsonPropertyName("currency")] public string? Currency { get; set; }
}
