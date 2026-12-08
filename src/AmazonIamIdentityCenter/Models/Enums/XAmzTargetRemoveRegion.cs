using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemoveRegion>))]
public sealed class XAmzTargetRemoveRegion : OpenStringEnum<XAmzTargetRemoveRegion>
{
    private XAmzTargetRemoveRegion(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemoveRegion SwbExternalServiceRemoveRegion = new(
        "SWBExternalService.RemoveRegion");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceRemoveRegion, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceRemoveRegion => onSwbExternalServiceRemoveRegion(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceRemoveRegion, Action<string> otherwise)
    {
        if (this == SwbExternalServiceRemoveRegion) onSwbExternalServiceRemoveRegion();
        else otherwise(Value);
    }
}
