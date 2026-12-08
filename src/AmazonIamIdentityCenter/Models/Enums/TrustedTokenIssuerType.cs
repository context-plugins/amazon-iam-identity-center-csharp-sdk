using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The type of the trusted token issuer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrustedTokenIssuerType>))]
public sealed class TrustedTokenIssuerType : OpenStringEnum<TrustedTokenIssuerType>
{
    private TrustedTokenIssuerType(string value) : base(value)
    {
    }

    public static readonly TrustedTokenIssuerType OidcJwt = new("OIDC_JWT");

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
