using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreatePermissionSet>))]
public sealed class XAmzTargetCreatePermissionSet : OpenStringEnum<XAmzTargetCreatePermissionSet>
{
    private XAmzTargetCreatePermissionSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreatePermissionSet SwbExternalServiceCreatePermissionSet = new(
        "SWBExternalService.CreatePermissionSet");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceCreatePermissionSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceCreatePermissionSet => onSwbExternalServiceCreatePermissionSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceCreatePermissionSet, Action<string> otherwise)
    {
        if (this == SwbExternalServiceCreatePermissionSet) onSwbExternalServiceCreatePermissionSet();
        else otherwise(Value);
    }
}
