using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPermissionSetsProvisionedToAccount>))]
public sealed class XAmzTargetListPermissionSetsProvisionedToAccount : OpenStringEnum<XAmzTargetListPermissionSetsProvisionedToAccount>
{
    private XAmzTargetListPermissionSetsProvisionedToAccount(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPermissionSetsProvisionedToAccount SwbExternalServiceListPermissionSetsProvisionedToAccount = new(
        "SWBExternalService.ListPermissionSetsProvisionedToAccount");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListPermissionSetsProvisionedToAccount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceListPermissionSetsProvisionedToAccount => onSwbExternalServiceListPermissionSetsProvisionedToAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListPermissionSetsProvisionedToAccount, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceListPermissionSetsProvisionedToAccount) onSwbExternalServiceListPermissionSetsProvisionedToAccount();
        else otherwise(Value);
    }
}
