using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsSingleSignOnApplicationApi>))]
public sealed class XAmzTargetAwsSingleSignOnApplicationApi : OpenStringEnum<XAmzTargetAwsSingleSignOnApplicationApi>
{
    private XAmzTargetAwsSingleSignOnApplicationApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsSingleSignOnApplicationApi SwbExternalServiceCreateApplication = new(
        "SWBExternalService.CreateApplication");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceCreateApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceCreateApplication => onSwbExternalServiceCreateApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceCreateApplication, Action<string> otherwise)
    {
        if (this == SwbExternalServiceCreateApplication) onSwbExternalServiceCreateApplication();
        else otherwise(Value);
    }
}
