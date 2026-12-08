using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeInstance>))]
public sealed class XAmzTargetDescribeInstance : OpenStringEnum<XAmzTargetDescribeInstance>
{
    private XAmzTargetDescribeInstance(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeInstance SwbExternalServiceDescribeInstance = new(
        "SWBExternalService.DescribeInstance");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDescribeInstance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceDescribeInstance => onSwbExternalServiceDescribeInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDescribeInstance, Action<string> otherwise)
    {
        if (this == SwbExternalServiceDescribeInstance) onSwbExternalServiceDescribeInstance();
        else otherwise(Value);
    }
}
