using API.Infrastructure.DependencyInjection;

namespace API.Infrastructure.Helpers;

public class EnvHelper : IScopedDependency
{
    public string TBankToken
    {
        get
        {
            var token = Environment.GetEnvironmentVariable("TBANK_TOKEN");
            if (string.IsNullOrWhiteSpace(token))
                throw new InvalidOperationException("Задайте переменную окружения TBANK_TOKEN.");

            return token;
        }
    }
}
