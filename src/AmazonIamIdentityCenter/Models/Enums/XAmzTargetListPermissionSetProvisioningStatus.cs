using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPermissionSetProvisioningStatus>))]
public sealed class XAmzTargetListPermissionSetProvisioningStatus : OpenStringEnum<XAmzTargetListPermissionSetProvisioningStatus>
{
    private XAmzTargetListPermissionSetProvisioningStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPermissionSetProvisioningStatus SwbExternalServiceListPermissionSetProvisioningStatus = new(
        "SWBExternalService.ListPermissionSetProvisioningStatus");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListPermissionSetProvisioningStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceListPermissionSetProvisioningStatus => onSwbExternalServiceListPermissionSetProvisioningStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListPermissionSetProvisioningStatus, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceListPermissionSetProvisioningStatus) onSwbExternalServiceListPermissionSetProvisioningStatus();
        else otherwise(Value);
    }
}
