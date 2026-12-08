using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListInstances>))]
public sealed class XAmzTargetListInstances : OpenStringEnum<XAmzTargetListInstances>
{
    private XAmzTargetListInstances(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListInstances SwbExternalServiceListInstances = new(
        "SWBExternalService.ListInstances");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListInstances, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceListInstances => onSwbExternalServiceListInstances(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListInstances, Action<string> otherwise)
    {
        if (this == SwbExternalServiceListInstances) onSwbExternalServiceListInstances();
        else otherwise(Value);
    }
}
