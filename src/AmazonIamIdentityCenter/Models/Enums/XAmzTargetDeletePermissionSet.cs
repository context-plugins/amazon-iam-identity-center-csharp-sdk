using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeletePermissionSet>))]
public sealed class XAmzTargetDeletePermissionSet : OpenStringEnum<XAmzTargetDeletePermissionSet>
{
    private XAmzTargetDeletePermissionSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeletePermissionSet SwbExternalServiceDeletePermissionSet = new(
        "SWBExternalService.DeletePermissionSet");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDeletePermissionSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceDeletePermissionSet => onSwbExternalServiceDeletePermissionSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDeletePermissionSet, Action<string> otherwise)
    {
        if (this == SwbExternalServiceDeletePermissionSet) onSwbExternalServiceDeletePermissionSet();
        else otherwise(Value);
    }
}
