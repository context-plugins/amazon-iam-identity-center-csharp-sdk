using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetPermissionsBoundaryForPermissionSet>))]
public sealed class XAmzTargetGetPermissionsBoundaryForPermissionSet : OpenStringEnum<XAmzTargetGetPermissionsBoundaryForPermissionSet>
{
    private XAmzTargetGetPermissionsBoundaryForPermissionSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetPermissionsBoundaryForPermissionSet SwbExternalServiceGetPermissionsBoundaryForPermissionSet = new(
        "SWBExternalService.GetPermissionsBoundaryForPermissionSet");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceGetPermissionsBoundaryForPermissionSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceGetPermissionsBoundaryForPermissionSet => onSwbExternalServiceGetPermissionsBoundaryForPermissionSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceGetPermissionsBoundaryForPermissionSet, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceGetPermissionsBoundaryForPermissionSet) onSwbExternalServiceGetPermissionsBoundaryForPermissionSet();
        else otherwise(Value);
    }
}
