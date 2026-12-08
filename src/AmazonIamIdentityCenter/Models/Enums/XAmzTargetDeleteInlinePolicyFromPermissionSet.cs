using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteInlinePolicyFromPermissionSet>))]
public sealed class XAmzTargetDeleteInlinePolicyFromPermissionSet : OpenStringEnum<XAmzTargetDeleteInlinePolicyFromPermissionSet>
{
    private XAmzTargetDeleteInlinePolicyFromPermissionSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteInlinePolicyFromPermissionSet SwbExternalServiceDeleteInlinePolicyFromPermissionSet = new(
        "SWBExternalService.DeleteInlinePolicyFromPermissionSet");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDeleteInlinePolicyFromPermissionSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceDeleteInlinePolicyFromPermissionSet => onSwbExternalServiceDeleteInlinePolicyFromPermissionSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDeleteInlinePolicyFromPermissionSet, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceDeleteInlinePolicyFromPermissionSet) onSwbExternalServiceDeleteInlinePolicyFromPermissionSet();
        else otherwise(Value);
    }
}
