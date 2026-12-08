using AmazonIamIdentityCenter.Core;
using AmazonIamIdentityCenter.Core.Authentication;
using AmazonIamIdentityCenter.Core.Authentication.ApiKey;

namespace AmazonIamIdentityCenter;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonIamIdentityCenterClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_IAM_IDENTITY_CENTER_SIGV4"));
    }
}
