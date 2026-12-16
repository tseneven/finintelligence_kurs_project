using System.Net.Http.Headers;
using System.Text.Json.Serialization;
using API.Infrastructure.DependencyInjection;
using API.Infrastructure.Helpers;

namespace API.Application.Services.TBankIntegation;

public class TInvestProxy(IHttpClientFactory clientFactory) : IScopedDependency
{

    public Task<TInvestAccountsResponse> GetTInvestAccount(string accessToken, bool includeAllStatuses = false)
    {
        return PostAsync<TInvestAccountsResponse, TInvestAccountsRequest>(
            "tinkoff.public.invest.api.contract.v1.UsersService/GetAccounts",
            accessToken,
            new TInvestAccountsRequest
            {
                Status = includeAllStatuses ? "ACCOUNT_STATUS_ALL" : "ACCOUNT_STATUS_OPEN"
            });
    }

    public Task<TInvestPortfolioResponse> GetTInvestPortfolio(string accessToken, string accountId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accountId);

        return PostAsync<TInvestPortfolioResponse, TInvestPortfolioRequest>(
            "tinkoff.public.invest.api.contract.v1.OperationsService/GetPortfolio",
            accessToken,
            new TInvestPortfolioRequest { AccountId = accountId });
    }

    public Task<TInvestPositionsResponse> GetTInvestPositions(string accessToken, string accountId)
    {
        return PostAsync<TInvestPositionsResponse, TInvestPortfolioRequest>(
            "tinkoff.public.invest.api.contract.v1.OperationsService/GetPositions",
            accessToken, new TInvestPortfolioRequest { AccountId = accountId });
    }

    public Task<TInvestInstrumentResponse> GetTInvestInstrument(
        string accessToken, string? instrumentUid, string? figi)
    {
        var id = string.IsNullOrWhiteSpace(instrumentUid) ? figi : instrumentUid;
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        return PostAsync<TInvestInstrumentResponse, TInvestInstrumentRequest>(
            "tinkoff.public.invest.api.contract.v1.InstrumentsService/GetInstrumentBy",
            accessToken,
            new TInvestInstrumentRequest
            {
                Id = id.Trim(),
                IdType = string.IsNullOrWhiteSpace(instrumentUid)
                    ? "INSTRUMENT_ID_TYPE_FIGI"
                    : "INSTRUMENT_ID_TYPE_UID"
            });
    }

    public Task<TInvestDividendsResponse> GetDividends(
        string accessToken, string instrumentId, DateTimeOffset from, DateTimeOffset to)
    {
        return PostAsync<TInvestDividendsResponse, TInvestPaymentCalendarRequest>(
            "tinkoff.public.invest.api.contract.v1.InstrumentsService/GetDividends",
            accessToken,
            new TInvestPaymentCalendarRequest(instrumentId, from, to));
    }

    public Task<TInvestBondCouponsResponse> GetBondCoupons(
        string accessToken, string instrumentId, DateTimeOffset? from = null, DateTimeOffset? to = null)
    {
        return PostAsync<TInvestBondCouponsResponse, TInvestPaymentCalendarRequest>(
            "tinkoff.public.invest.api.contract.v1.InstrumentsService/GetBondCoupons",
            accessToken,
            new TInvestPaymentCalendarRequest(instrumentId, from, to));
    }

    private async Task<TResponse> PostAsync<TResponse, TRequest>(string path, string accessToken, TRequest request) where TResponse : class
    {
        using var client = clientFactory.CreateClient(TInvestHttpClient.Name);
        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, path);
        
        httpRequest.Content = JsonContent.Create(request);
        // Токен доступа к API Т-Инвестиций передаём в заголовке Authorization.
        httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken.Trim());

        using var response = await client.SendAsync(httpRequest);
        response.EnsureSuccessStatusCode();
    
        var result = await response.Content.ReadFromJsonAsync<TResponse>()
            ?? throw new System.Text.Json.JsonException("Empty T-Invest response");

        Logger.Success($"Постучали на ручку {httpRequest.RequestUri}");
        return result;
    }
}

internal sealed class TInvestInstrumentRequest
{
    // Идентификатор инструмента. Передаём UID или FIGI.
    [JsonPropertyName("id")] public required string Id { get; init; }
    // Тип переданного идентификатора.
    [JsonPropertyName("idType")] public required string IdType { get; init; }
}

public sealed class TInvestInstrumentResponse
{
    // Карточка запрошенного инструмента.
    [JsonPropertyName("instrument")] public required TInvestInstrument Instrument { get; init; }
}

public sealed class TInvestInstrument
{
    // Уникальный идентификатор инструмента в Т-Инвестициях.
    [JsonPropertyName("uid")] public string? Uid { get; init; }
    // FIGI инструмента, если он присвоен.
    [JsonPropertyName("figi")] public string? Figi { get; init; }
    // Название инструмента.
    [JsonPropertyName("name")] public required string Name { get; init; }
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
    // ID брокерского счёта, по которому вернули позиции.
    [JsonPropertyName("accountId")] public string? AccountId { get; set; }
    // Денежные остатки по валютам.
    [JsonPropertyName("money")] public TInvestMoneyValue[] Money { get; set; } = [];
    // Признак того, что лимиты по счёту ещё загружаются.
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

internal sealed class TInvestPaymentCalendarRequest
{
    public TInvestPaymentCalendarRequest(string instrumentId, DateTimeOffset? from, DateTimeOffset? to)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instrumentId);
        if (from is { } start && to is { } end)
            ArgumentOutOfRangeException.ThrowIfLessThan(end, start, nameof(to));

        InstrumentId = instrumentId.Trim();
        From = from?.UtcDateTime;
        To = to?.UtcDateTime;
    }

    // Идентификатор инструмента. API принимает UID, FIGI или тикер с кодом секции через подчёркивание.
    [JsonPropertyName("instrumentId")] public string InstrumentId { get; }
    // Начало диапазона в UTC. Для дивидендов фильтр по дате реестра, для купонов — по дате выплаты.
    [JsonPropertyName("from"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? From { get; }

    // Конец того же диапазона в UTC.
    [JsonPropertyName("to"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? To { get; }
}

public sealed class TInvestDividendsResponse
{
    // Дивидендные события за запрошенный период.
    [JsonPropertyName("dividends")] public TInvestDividend[] Dividends { get; init; } = [];
}

public sealed class TInvestDividend
{
    // Сумма дивиденда на одну ценную бумагу с указанием валюты.
    [JsonPropertyName("dividendNet")] public TInvestMoneyValue? DividendNet { get; init; }
    // Дивидендная доходность, которую рассчитали Т-Инвестиции.
    [JsonPropertyName("yieldValue")] public TInvestQuotation? YieldValue { get; init; }
    // Дата объявления дивиденда в UTC.
    [JsonPropertyName("declaredDate")] public DateTimeOffset? DeclaredDate { get; init; }
    // Дата фиксации реестра для выплаты дивиденда в UTC.
    [JsonPropertyName("recordDate")] public DateTimeOffset? RecordDate { get; init; }
    // Дата выплаты дивиденда в UTC.
    [JsonPropertyName("paymentDate")] public DateTimeOffset? PaymentDate { get; init; }
    // Тип дивидендного события. Например, Regular Cash или Cancelled.
    [JsonPropertyName("dividendType")] public string? DividendType { get; init; }
}

public sealed class TInvestBondCouponsResponse
{
    // Купонные выплаты за запрошенный период.
    [JsonPropertyName("events")] public TInvestBondCoupon[] Events { get; init; } = [];
}

public sealed class TInvestBondCoupon
{
    // Порядковый номер купона по выпуску облигации.
    [JsonPropertyName("couponNumber")] public long? CouponNumber { get; init; }
    // Сумма купона на одну облигацию с указанием валюты.
    [JsonPropertyName("payOneBond")] public TInvestMoneyValue? PayOneBond { get; init; }
    // Дата выплаты купона в UTC.
    [JsonPropertyName("couponDate")] public DateTimeOffset? CouponDate { get; init; }
    // Дата начала купонного периода.
    [JsonPropertyName("couponStartDate")] public DateTimeOffset? CouponStartDate { get; init; }
    // Дата окончания купонного периода.
    [JsonPropertyName("couponEndDate")] public DateTimeOffset? CouponEndDate { get; init; }
    // Длительность купонного периода в днях.
    [JsonPropertyName("couponPeriod")] public int? CouponPeriod { get; init; }
}
