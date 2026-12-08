using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutInlinePolicyToPermissionSet>))]
public sealed class XAmzTargetPutInlinePolicyToPermissionSet : OpenStringEnum<XAmzTargetPutInlinePolicyToPermissionSet>
{
    private XAmzTargetPutInlinePolicyToPermissionSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutInlinePolicyToPermissionSet SwbExternalServicePutInlinePolicyToPermissionSet = new(
        "SWBExternalService.PutInlinePolicyToPermissionSet");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServicePutInlinePolicyToPermissionSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServicePutInlinePolicyToPermissionSet => onSwbExternalServicePutInlinePolicyToPermissionSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServicePutInlinePolicyToPermissionSet, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServicePutInlinePolicyToPermissionSet) onSwbExternalServicePutInlinePolicyToPermissionSet();
        else otherwise(Value);
    }
}
