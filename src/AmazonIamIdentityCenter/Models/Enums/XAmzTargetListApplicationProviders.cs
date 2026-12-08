using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListApplicationProviders>))]
public sealed class XAmzTargetListApplicationProviders : OpenStringEnum<XAmzTargetListApplicationProviders>
{
    private XAmzTargetListApplicationProviders(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListApplicationProviders SwbExternalServiceListApplicationProviders = new(
        "SWBExternalService.ListApplicationProviders");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListApplicationProviders,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceListApplicationProviders => onSwbExternalServiceListApplicationProviders(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListApplicationProviders, Action<string> otherwise)
    {
        if (this == SwbExternalServiceListApplicationProviders) onSwbExternalServiceListApplicationProviders();
        else otherwise(Value);
    }
}
