using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListCustomerManagedPolicyReferencesInPermissionSet>))]
public sealed class XAmzTargetListCustomerManagedPolicyReferencesInPermissionSet : OpenStringEnum<XAmzTargetListCustomerManagedPolicyReferencesInPermissionSet>
{
    private XAmzTargetListCustomerManagedPolicyReferencesInPermissionSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListCustomerManagedPolicyReferencesInPermissionSet SwbExternalServiceListCustomerManagedPolicyReferencesInPermissionSet = new(
        "SWBExternalService.ListCustomerManagedPolicyReferencesInPermissionSet");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListCustomerManagedPolicyReferencesInPermissionSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceListCustomerManagedPolicyReferencesInPermissionSet => onSwbExternalServiceListCustomerManagedPolicyReferencesInPermissionSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListCustomerManagedPolicyReferencesInPermissionSet,
        Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceListCustomerManagedPolicyReferencesInPermissionSet) onSwbExternalServiceListCustomerManagedPolicyReferencesInPermissionSet();
        else otherwise(Value);
    }
}
