using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The type of trusted token issuer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrustedTokenIssuerTypeTrustedTokenIssuerMetadata>))]
public sealed class TrustedTokenIssuerTypeTrustedTokenIssuerMetadata : OpenStringEnum<TrustedTokenIssuerTypeTrustedTokenIssuerMetadata>
{
    private TrustedTokenIssuerTypeTrustedTokenIssuerMetadata(string value) : base(value)
    {
    }

    public static readonly TrustedTokenIssuerTypeTrustedTokenIssuerMetadata OidcJwt = new("OIDC_JWT");

    public TResult Match<TResult>(Func<TResult> onOidcJwt, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OidcJwt => onOidcJwt(),
            _ => otherwise(Value)
        };

    public void Match(Action onOidcJwt, Action<string> otherwise)
    {
        if (this == OidcJwt) onOidcJwt();
        else otherwise(Value);
    }
}
