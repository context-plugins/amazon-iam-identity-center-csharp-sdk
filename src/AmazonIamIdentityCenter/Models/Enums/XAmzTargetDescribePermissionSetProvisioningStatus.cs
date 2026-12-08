using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribePermissionSetProvisioningStatus>))]
public sealed class XAmzTargetDescribePermissionSetProvisioningStatus : OpenStringEnum<XAmzTargetDescribePermissionSetProvisioningStatus>
{
    private XAmzTargetDescribePermissionSetProvisioningStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribePermissionSetProvisioningStatus SwbExternalServiceDescribePermissionSetProvisioningStatus = new(
        "SWBExternalService.DescribePermissionSetProvisioningStatus");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDescribePermissionSetProvisioningStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceDescribePermissionSetProvisioningStatus => onSwbExternalServiceDescribePermissionSetProvisioningStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDescribePermissionSetProvisioningStatus, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceDescribePermissionSetProvisioningStatus) onSwbExternalServiceDescribePermissionSetProvisioningStatus();
        else otherwise(Value);
    }
}
