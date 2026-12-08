using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsSingleSignOnInstanceApi>))]
public sealed class XAmzTargetAwsSingleSignOnInstanceApi : OpenStringEnum<XAmzTargetAwsSingleSignOnInstanceApi>
{
    private XAmzTargetAwsSingleSignOnInstanceApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsSingleSignOnInstanceApi SwbExternalServiceCreateInstance = new(
        "SWBExternalService.CreateInstance");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceCreateInstance, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceCreateInstance => onSwbExternalServiceCreateInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceCreateInstance, Action<string> otherwise)
    {
        if (this == SwbExternalServiceCreateInstance) onSwbExternalServiceCreateInstance();
        else otherwise(Value);
    }
}
