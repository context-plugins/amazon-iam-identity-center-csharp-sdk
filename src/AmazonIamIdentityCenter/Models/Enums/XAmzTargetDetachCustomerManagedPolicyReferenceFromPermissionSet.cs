using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDetachCustomerManagedPolicyReferenceFromPermissionSet>))]
public sealed class XAmzTargetDetachCustomerManagedPolicyReferenceFromPermissionSet : OpenStringEnum<XAmzTargetDetachCustomerManagedPolicyReferenceFromPermissionSet>
{
    private XAmzTargetDetachCustomerManagedPolicyReferenceFromPermissionSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDetachCustomerManagedPolicyReferenceFromPermissionSet SwbExternalServiceDetachCustomerManagedPolicyReferenceFromPermissionSet = new(
        "SWBExternalService.DetachCustomerManagedPolicyReferenceFromPermissionSet");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDetachCustomerManagedPolicyReferenceFromPermissionSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceDetachCustomerManagedPolicyReferenceFromPermissionSet => onSwbExternalServiceDetachCustomerManagedPolicyReferenceFromPermissionSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDetachCustomerManagedPolicyReferenceFromPermissionSet,
        Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceDetachCustomerManagedPolicyReferenceFromPermissionSet) onSwbExternalServiceDetachCustomerManagedPolicyReferenceFromPermissionSet();
        else otherwise(Value);
    }
}
