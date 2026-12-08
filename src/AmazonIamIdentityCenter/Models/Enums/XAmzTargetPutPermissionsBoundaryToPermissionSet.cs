using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutPermissionsBoundaryToPermissionSet>))]
public sealed class XAmzTargetPutPermissionsBoundaryToPermissionSet : OpenStringEnum<XAmzTargetPutPermissionsBoundaryToPermissionSet>
{
    private XAmzTargetPutPermissionsBoundaryToPermissionSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutPermissionsBoundaryToPermissionSet SwbExternalServicePutPermissionsBoundaryToPermissionSet = new(
        "SWBExternalService.PutPermissionsBoundaryToPermissionSet");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServicePutPermissionsBoundaryToPermissionSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServicePutPermissionsBoundaryToPermissionSet => onSwbExternalServicePutPermissionsBoundaryToPermissionSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServicePutPermissionsBoundaryToPermissionSet, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServicePutPermissionsBoundaryToPermissionSet) onSwbExternalServicePutPermissionsBoundaryToPermissionSet();
        else otherwise(Value);
    }
}
