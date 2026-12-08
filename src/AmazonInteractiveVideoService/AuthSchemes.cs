using AmazonInteractiveVideoService.Core;
using AmazonInteractiveVideoService.Core.Authentication;
using AmazonInteractiveVideoService.Core.Authentication.ApiKey;

namespace AmazonInteractiveVideoService;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonInteractiveVideoServiceClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_INTERACTIVE_VIDEO_SERVICE_SIGV4"));
    }
}
