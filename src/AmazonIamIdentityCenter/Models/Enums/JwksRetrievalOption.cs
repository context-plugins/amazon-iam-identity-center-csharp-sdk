using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The method that the trusted token issuer can use to retrieve the JSON Web Key Set used to verify a JWT.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JwksRetrievalOption>))]
public sealed class JwksRetrievalOption : OpenStringEnum<JwksRetrievalOption>
{
    private JwksRetrievalOption(string value) : base(value)
    {
    }

    public static readonly JwksRetrievalOption OpenIdDiscovery = new("OPEN_ID_DISCOVERY");

    public TResult Match<TResult>(Func<TResult> onOpenIdDiscovery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenIdDiscovery => onOpenIdDiscovery(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenIdDiscovery, Action<string> otherwise)
    {
        if (this == OpenIdDiscovery) onOpenIdDiscovery();
        else otherwise(Value);
    }
}
