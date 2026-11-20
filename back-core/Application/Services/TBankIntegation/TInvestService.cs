using API.Infrastructure.DependencyInjection;

namespace API.Application.Services.TBankIntegation;

public class TInvestService(TInvestProxy proxy) : IScopedDependency
{
    public async Task<TInvestAccount[]> GetAllAccountsAsync(string accessToken)
    {
        var accounts = await proxy.GetTInvestAccount(accessToken);

        return accounts.Accounts.Select(x => new TInvestAccount
        {
            Name = x.Name,
            Type = x.Type,
            IsReadonly = x.AccessLevel == "ACCOUNT_ACCESS_LEVEL_READ_ONLY",
            IsClosed = x.Status == "ACCOUNT_STATUS_CLOSED"
        }).ToArray();
    }
}

public class TInvestAccount()
{
    public string Name { get; set; }
    public string Type { get; set; }
    public bool IsReadonly { get; set; }
    public bool IsClosed { get; set; }
}
