using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The protocol that the application provider uses to perform federation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FederationProtocol>))]
public sealed class FederationProtocol : OpenStringEnum<FederationProtocol>
{
    private FederationProtocol(string value) : base(value)
    {
    }

    public static readonly FederationProtocol Saml = new("SAML");

    public static readonly FederationProtocol Oauth = new("OAUTH");

    public TResult Match<TResult>(Func<TResult> onSaml, Func<TResult> onOauth, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Saml => onSaml(),
            _ when this == Oauth => onOauth(),
            _ => otherwise(Value)
        };

    public void Match(Action onSaml, Action onOauth, Action<string> otherwise)
    {
        if (this == Saml) onSaml();
        else if (this == Oauth) onOauth();
        else otherwise(Value);
    }
}
