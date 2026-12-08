using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAccountsForProvisionedPermissionSet>))]
public sealed class XAmzTargetListAccountsForProvisionedPermissionSet : OpenStringEnum<XAmzTargetListAccountsForProvisionedPermissionSet>
{
    private XAmzTargetListAccountsForProvisionedPermissionSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAccountsForProvisionedPermissionSet SwbExternalServiceListAccountsForProvisionedPermissionSet = new(
        "SWBExternalService.ListAccountsForProvisionedPermissionSet");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListAccountsForProvisionedPermissionSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceListAccountsForProvisionedPermissionSet => onSwbExternalServiceListAccountsForProvisionedPermissionSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListAccountsForProvisionedPermissionSet, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceListAccountsForProvisionedPermissionSet) onSwbExternalServiceListAccountsForProvisionedPermissionSet();
        else otherwise(Value);
    }
}
