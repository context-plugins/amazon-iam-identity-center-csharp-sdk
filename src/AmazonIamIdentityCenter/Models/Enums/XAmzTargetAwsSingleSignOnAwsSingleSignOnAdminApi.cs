using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsSingleSignOnAwsSingleSignOnAdminApi>))]
public sealed class XAmzTargetAwsSingleSignOnAwsSingleSignOnAdminApi : OpenStringEnum<XAmzTargetAwsSingleSignOnAwsSingleSignOnAdminApi>
{
    private XAmzTargetAwsSingleSignOnAwsSingleSignOnAdminApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsSingleSignOnAwsSingleSignOnAdminApi SwbExternalServiceAttachCustomerManagedPolicyReferenceToPermissionSet = new(
        "SWBExternalService.AttachCustomerManagedPolicyReferenceToPermissionSet");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceAttachCustomerManagedPolicyReferenceToPermissionSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceAttachCustomerManagedPolicyReferenceToPermissionSet => onSwbExternalServiceAttachCustomerManagedPolicyReferenceToPermissionSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceAttachCustomerManagedPolicyReferenceToPermissionSet,
        Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceAttachCustomerManagedPolicyReferenceToPermissionSet) onSwbExternalServiceAttachCustomerManagedPolicyReferenceToPermissionSet();
        else otherwise(Value);
    }
}
