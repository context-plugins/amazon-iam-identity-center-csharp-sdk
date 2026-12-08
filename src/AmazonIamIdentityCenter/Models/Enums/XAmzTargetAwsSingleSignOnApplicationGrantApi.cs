using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsSingleSignOnApplicationGrantApi>))]
public sealed class XAmzTargetAwsSingleSignOnApplicationGrantApi : OpenStringEnum<XAmzTargetAwsSingleSignOnApplicationGrantApi>
{
    private XAmzTargetAwsSingleSignOnApplicationGrantApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsSingleSignOnApplicationGrantApi SwbExternalServicePutApplicationGrant = new(
        "SWBExternalService.PutApplicationGrant");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServicePutApplicationGrant,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServicePutApplicationGrant => onSwbExternalServicePutApplicationGrant(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServicePutApplicationGrant, Action<string> otherwise)
    {
        if (this == SwbExternalServicePutApplicationGrant) onSwbExternalServicePutApplicationGrant();
        else otherwise(Value);
    }
}
