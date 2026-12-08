using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAttachManagedPolicyToPermissionSet>))]
public sealed class XAmzTargetAttachManagedPolicyToPermissionSet : OpenStringEnum<XAmzTargetAttachManagedPolicyToPermissionSet>
{
    private XAmzTargetAttachManagedPolicyToPermissionSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAttachManagedPolicyToPermissionSet SwbExternalServiceAttachManagedPolicyToPermissionSet = new(
        "SWBExternalService.AttachManagedPolicyToPermissionSet");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceAttachManagedPolicyToPermissionSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceAttachManagedPolicyToPermissionSet => onSwbExternalServiceAttachManagedPolicyToPermissionSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceAttachManagedPolicyToPermissionSet, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceAttachManagedPolicyToPermissionSet) onSwbExternalServiceAttachManagedPolicyToPermissionSet();
        else otherwise(Value);
    }
}
