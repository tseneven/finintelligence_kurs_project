using System.Net.Http.Headers;
using System.Text.Json;
using API.Infrastructure.Integrations.TBank.Contracts;
using API.Infrastructure.DependencyInjection;
using API.Infrastructure.Logging;

namespace API.Infrastructure.Integrations.TBank;

public class TInvestProxy(IHttpClientFactory clientFactory) : IScopedDependency
{

    public async Task<TInvestAccountsResponse> GetTInvestAccount(string accessToken, bool includeAllStatuses = false)
    {
        var response = await PostAsync<TInvestAccountsResponse, TInvestAccountsRequest>(
            "tinkoff.public.invest.api.contract.v1.UsersService/GetAccounts",
            accessToken,
            new TInvestAccountsRequest
            {
                Status = includeAllStatuses ? "ACCOUNT_STATUS_ALL" : "ACCOUNT_STATUS_OPEN"
            });

        if (response.Accounts is null)
            throw new JsonException("Т-Инвестиции не вернули список счетов.");
        if (response.Accounts.Any(account => account is null
            || string.IsNullOrWhiteSpace(account.Id) || string.IsNullOrWhiteSpace(account.Type)))
            throw new JsonException("Т-Инвестиции вернули счёт без ID или типа.");

        return response;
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
        httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken.Trim());

        using var response = await client.SendAsync(httpRequest);
        response.EnsureSuccessStatusCode();
    
        var result = await response.Content.ReadFromJsonAsync<TResponse>()
            ?? throw new JsonException("Empty T-Invest response");

        Logger.Success($"Постучали на ручку {httpRequest.RequestUri}");
        return result;
    }
}
