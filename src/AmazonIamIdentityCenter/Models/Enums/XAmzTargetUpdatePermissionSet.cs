using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdatePermissionSet>))]
public sealed class XAmzTargetUpdatePermissionSet : OpenStringEnum<XAmzTargetUpdatePermissionSet>
{
    private XAmzTargetUpdatePermissionSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdatePermissionSet SwbExternalServiceUpdatePermissionSet = new(
        "SWBExternalService.UpdatePermissionSet");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceUpdatePermissionSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceUpdatePermissionSet => onSwbExternalServiceUpdatePermissionSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceUpdatePermissionSet, Action<string> otherwise)
    {
        if (this == SwbExternalServiceUpdatePermissionSet) onSwbExternalServiceUpdatePermissionSet();
        else otherwise(Value);
    }
}
