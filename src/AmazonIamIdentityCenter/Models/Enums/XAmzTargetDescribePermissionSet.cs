using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribePermissionSet>))]
public sealed class XAmzTargetDescribePermissionSet : OpenStringEnum<XAmzTargetDescribePermissionSet>
{
    private XAmzTargetDescribePermissionSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribePermissionSet SwbExternalServiceDescribePermissionSet = new(
        "SWBExternalService.DescribePermissionSet");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDescribePermissionSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceDescribePermissionSet => onSwbExternalServiceDescribePermissionSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDescribePermissionSet, Action<string> otherwise)
    {
        if (this == SwbExternalServiceDescribePermissionSet) onSwbExternalServiceDescribePermissionSet();
        else otherwise(Value);
    }
}
