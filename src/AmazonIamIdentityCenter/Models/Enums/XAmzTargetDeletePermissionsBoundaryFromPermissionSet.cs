using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeletePermissionsBoundaryFromPermissionSet>))]
public sealed class XAmzTargetDeletePermissionsBoundaryFromPermissionSet : OpenStringEnum<XAmzTargetDeletePermissionsBoundaryFromPermissionSet>
{
    private XAmzTargetDeletePermissionsBoundaryFromPermissionSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeletePermissionsBoundaryFromPermissionSet SwbExternalServiceDeletePermissionsBoundaryFromPermissionSet = new(
        "SWBExternalService.DeletePermissionsBoundaryFromPermissionSet");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDeletePermissionsBoundaryFromPermissionSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceDeletePermissionsBoundaryFromPermissionSet => onSwbExternalServiceDeletePermissionsBoundaryFromPermissionSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDeletePermissionsBoundaryFromPermissionSet, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceDeletePermissionsBoundaryFromPermissionSet) onSwbExternalServiceDeletePermissionsBoundaryFromPermissionSet();
        else otherwise(Value);
    }
}
