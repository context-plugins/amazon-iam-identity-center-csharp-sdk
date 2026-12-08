using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetProvisionPermissionSet>))]
public sealed class XAmzTargetProvisionPermissionSet : OpenStringEnum<XAmzTargetProvisionPermissionSet>
{
    private XAmzTargetProvisionPermissionSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetProvisionPermissionSet SwbExternalServiceProvisionPermissionSet = new(
        "SWBExternalService.ProvisionPermissionSet");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceProvisionPermissionSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceProvisionPermissionSet => onSwbExternalServiceProvisionPermissionSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceProvisionPermissionSet, Action<string> otherwise)
    {
        if (this == SwbExternalServiceProvisionPermissionSet) onSwbExternalServiceProvisionPermissionSet();
        else otherwise(Value);
    }
}
