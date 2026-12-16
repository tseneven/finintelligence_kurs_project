using System.Security.Cryptography.X509Certificates;

namespace API.Application.Services.TBankIntegration;

internal static class TInvestHttpClient
{
    internal const string Name = "TInvest";
    internal static readonly Uri BaseAddress = new("https://invest-public-api.tbank.ru/rest/");

    internal static SocketsHttpHandler CreateHandler()
    {
        var chainPolicy = new X509ChainPolicy
        {
            TrustMode = X509ChainTrustMode.CustomRootTrust,
            RevocationMode = X509RevocationMode.Online
        };
        var certificatePath = Path.Combine(AppContext.BaseDirectory, "Certificates", "t-invest-root-ca.pem");
        chainPolicy.CustomTrustStore.ImportFromPemFile(certificatePath);

        var handler = new SocketsHttpHandler { AllowAutoRedirect = false };
        handler.SslOptions.CertificateChainPolicy = chainPolicy;
        return handler;
    }
}
