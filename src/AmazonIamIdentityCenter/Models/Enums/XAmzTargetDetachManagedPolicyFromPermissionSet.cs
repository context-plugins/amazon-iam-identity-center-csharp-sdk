using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDetachManagedPolicyFromPermissionSet>))]
public sealed class XAmzTargetDetachManagedPolicyFromPermissionSet : OpenStringEnum<XAmzTargetDetachManagedPolicyFromPermissionSet>
{
    private XAmzTargetDetachManagedPolicyFromPermissionSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDetachManagedPolicyFromPermissionSet SwbExternalServiceDetachManagedPolicyFromPermissionSet = new(
        "SWBExternalService.DetachManagedPolicyFromPermissionSet");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDetachManagedPolicyFromPermissionSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceDetachManagedPolicyFromPermissionSet => onSwbExternalServiceDetachManagedPolicyFromPermissionSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDetachManagedPolicyFromPermissionSet, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceDetachManagedPolicyFromPermissionSet) onSwbExternalServiceDetachManagedPolicyFromPermissionSet();
        else otherwise(Value);
    }
}
