using MindbodyPublicApi.Core;
using MindbodyPublicApi.Core.Authentication;
using MindbodyPublicApi.Core.Authentication.ApiKey;

namespace MindbodyPublicApi;

internal sealed class AuthSchemes
{
    public IAuthScheme ApiKey { get; }

    public AuthSchemes(MindbodyPublicApiClientOptions options)
    {
        ApiKey =
            ApiKeyHeaderScheme.Create(
                "ApiKey",
                "API-Key",
                options.ApiKeyProvider,
                options.ApiKey ?? EnvironmentVariables.Get("MINDBODY_PUBLIC_API_API_KEY"));
    }
}
