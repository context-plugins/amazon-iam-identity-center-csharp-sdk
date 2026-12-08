using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTrustedTokenIssuers>))]
public sealed class XAmzTargetListTrustedTokenIssuers : OpenStringEnum<XAmzTargetListTrustedTokenIssuers>
{
    private XAmzTargetListTrustedTokenIssuers(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTrustedTokenIssuers SwbExternalServiceListTrustedTokenIssuers = new(
        "SWBExternalService.ListTrustedTokenIssuers");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListTrustedTokenIssuers,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceListTrustedTokenIssuers => onSwbExternalServiceListTrustedTokenIssuers(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListTrustedTokenIssuers, Action<string> otherwise)
    {
        if (this == SwbExternalServiceListTrustedTokenIssuers) onSwbExternalServiceListTrustedTokenIssuers();
        else otherwise(Value);
    }
}
