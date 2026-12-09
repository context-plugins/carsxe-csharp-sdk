using Carsxe.Core;
using Carsxe.Core.Authentication;
using Carsxe.Core.Authentication.ApiKey;

namespace Carsxe;

internal sealed class AuthSchemes
{
    public IAuthScheme ApiKeyQuery { get; }
    public IAuthScheme X402Payment { get; }
    public IAuthScheme RecallsBatchToken { get; }

    public AuthSchemes(CarsxeClientOptions options)
    {
        ApiKeyQuery =
            ApiKeyQueryScheme.Create(
                "ApiKeyQuery",
                "key",
                options.ApiKeyQueryProvider,
                options.ApiKeyQuery ?? EnvironmentVariables.Get("CARSXE_API_KEY_QUERY"));
        X402Payment =
            ApiKeyHeaderScheme.Create(
                "X402Payment",
                "PAYMENT-SIGNATURE",
                options.X402PaymentProvider,
                options.X402Payment ?? EnvironmentVariables.Get("CARSXE_X402_PAYMENT"));
        RecallsBatchToken =
            ApiKeyHeaderScheme.Create(
                "RecallsBatchToken",
                "X-CarsXE-Batch-Token",
                options.RecallsBatchTokenProvider,
                options.RecallsBatchToken ?? EnvironmentVariables.Get("CARSXE_RECALLS_BATCH_TOKEN"));
    }
}
