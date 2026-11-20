using System.Net.Http.Headers;
using System.Text.Json.Serialization;
using API.Infrastructure.DependencyInjection;

namespace API.Application.Services.TBankIntegation;

public class TInvestProxy(HttpClient client) : IScopedDependency
{
    public async Task<TInvestAccountsResponse> GetTInvestAccount(string accessToken)
    {
        var account = await PostAsync<TInvestAccountsResponse, TInvestAccountsRequest>(
            "https://invest-public-api.tbank.ru/rest/tinkoff.public.invest.api.contract.v1.UsersService/GetAccounts", accessToken,
            new TInvestAccountsRequest());

        return account;
    }


    private async Task<TResponse> PostAsync<TResponse, TRequest>(string path, string accessToken, TRequest request) where TResponse : class
    {
        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, path)
        {
            Content = JsonContent.Create(request)
        };

        httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken.Trim());

        using var response = await client.SendAsync(httpRequest);
        response.EnsureSuccessStatusCode();
    
        return await response.Content.ReadFromJsonAsync<TResponse>() ?? throw new System.Text.Json.JsonException("Empty T-Invest response");
    }
}

public class TInvestAccountsRequest
{
    [JsonPropertyName("status")] public string Status { get; private set; } = "ACCOUNT_STATUS_OPEN";
}

public class TInvestAccountsResponse
{
    [JsonPropertyName("accounts")] public Account[] Accounts { get; set; } = [];
}

public class Account
{
    [JsonPropertyName("id")] public string Id { get; set; }
    [JsonPropertyName("type")] public string Type { get; set; }
    [JsonPropertyName("name")] public string Name { get; set; }
    [JsonPropertyName("status")] public string Status { get; set; }
    [JsonPropertyName("openedDate")] public DateTime OpenedDate { get; set; }
    [JsonPropertyName("closedDate")] public DateTime? ClosedDate { get; set; }
    [JsonPropertyName("accessLevel")] public string AccessLevel { get; set; }
}
