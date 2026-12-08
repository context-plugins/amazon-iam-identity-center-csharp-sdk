using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPermissionSets>))]
public sealed class XAmzTargetListPermissionSets : OpenStringEnum<XAmzTargetListPermissionSets>
{
    private XAmzTargetListPermissionSets(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPermissionSets SwbExternalServiceListPermissionSets = new(
        "SWBExternalService.ListPermissionSets");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListPermissionSets,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceListPermissionSets => onSwbExternalServiceListPermissionSets(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListPermissionSets, Action<string> otherwise)
    {
        if (this == SwbExternalServiceListPermissionSets) onSwbExternalServiceListPermissionSets();
        else otherwise(Value);
    }
}
