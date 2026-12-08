using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetInlinePolicyForPermissionSet>))]
public sealed class XAmzTargetGetInlinePolicyForPermissionSet : OpenStringEnum<XAmzTargetGetInlinePolicyForPermissionSet>
{
    private XAmzTargetGetInlinePolicyForPermissionSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetInlinePolicyForPermissionSet SwbExternalServiceGetInlinePolicyForPermissionSet = new(
        "SWBExternalService.GetInlinePolicyForPermissionSet");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceGetInlinePolicyForPermissionSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceGetInlinePolicyForPermissionSet => onSwbExternalServiceGetInlinePolicyForPermissionSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceGetInlinePolicyForPermissionSet, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceGetInlinePolicyForPermissionSet) onSwbExternalServiceGetInlinePolicyForPermissionSet();
        else otherwise(Value);
    }
}
