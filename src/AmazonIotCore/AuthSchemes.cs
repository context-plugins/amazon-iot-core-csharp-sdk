using AmazonIotCore.Core;
using AmazonIotCore.Core.Authentication;
using AmazonIotCore.Core.Authentication.ApiKey;

namespace AmazonIotCore;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonIotCoreClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_IOT_CORE_SIGV4"));
    }
}
