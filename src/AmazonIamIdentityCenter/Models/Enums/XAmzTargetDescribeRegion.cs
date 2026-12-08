using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeRegion>))]
public sealed class XAmzTargetDescribeRegion : OpenStringEnum<XAmzTargetDescribeRegion>
{
    private XAmzTargetDescribeRegion(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeRegion SwbExternalServiceDescribeRegion = new(
        "SWBExternalService.DescribeRegion");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDescribeRegion, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceDescribeRegion => onSwbExternalServiceDescribeRegion(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDescribeRegion, Action<string> otherwise)
    {
        if (this == SwbExternalServiceDescribeRegion) onSwbExternalServiceDescribeRegion();
        else otherwise(Value);
    }
}
