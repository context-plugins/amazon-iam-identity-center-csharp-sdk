using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsSingleSignOnTrustedTokenIssuerApi>))]
public sealed class XAmzTargetAwsSingleSignOnTrustedTokenIssuerApi : OpenStringEnum<XAmzTargetAwsSingleSignOnTrustedTokenIssuerApi>
{
    private XAmzTargetAwsSingleSignOnTrustedTokenIssuerApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsSingleSignOnTrustedTokenIssuerApi SwbExternalServiceCreateTrustedTokenIssuer = new(
        "SWBExternalService.CreateTrustedTokenIssuer");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceCreateTrustedTokenIssuer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceCreateTrustedTokenIssuer => onSwbExternalServiceCreateTrustedTokenIssuer(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceCreateTrustedTokenIssuer, Action<string> otherwise)
    {
        if (this == SwbExternalServiceCreateTrustedTokenIssuer) onSwbExternalServiceCreateTrustedTokenIssuer();
        else otherwise(Value);
    }
}
