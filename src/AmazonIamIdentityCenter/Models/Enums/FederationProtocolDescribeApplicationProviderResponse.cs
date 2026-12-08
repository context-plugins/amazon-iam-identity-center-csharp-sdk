using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The protocol used to federate to the application provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FederationProtocolDescribeApplicationProviderResponse>))]
public sealed class FederationProtocolDescribeApplicationProviderResponse : OpenStringEnum<FederationProtocolDescribeApplicationProviderResponse>
{
    private FederationProtocolDescribeApplicationProviderResponse(string value) : base(value)
    {
    }

    public static readonly FederationProtocolDescribeApplicationProviderResponse Saml = new("SAML");

    public static readonly FederationProtocolDescribeApplicationProviderResponse Oauth = new("OAUTH");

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
