using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListManagedPoliciesInPermissionSet>))]
public sealed class XAmzTargetListManagedPoliciesInPermissionSet : OpenStringEnum<XAmzTargetListManagedPoliciesInPermissionSet>
{
    private XAmzTargetListManagedPoliciesInPermissionSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListManagedPoliciesInPermissionSet SwbExternalServiceListManagedPoliciesInPermissionSet = new(
        "SWBExternalService.ListManagedPoliciesInPermissionSet");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListManagedPoliciesInPermissionSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceListManagedPoliciesInPermissionSet => onSwbExternalServiceListManagedPoliciesInPermissionSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListManagedPoliciesInPermissionSet, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceListManagedPoliciesInPermissionSet) onSwbExternalServiceListManagedPoliciesInPermissionSet();
        else otherwise(Value);
    }
}
