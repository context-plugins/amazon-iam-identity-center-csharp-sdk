using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeGroup>))]
public sealed class XAmzTargetDescribeGroup : OpenStringEnum<XAmzTargetDescribeGroup>
{
    private XAmzTargetDescribeGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeGroup AwsIdentityStoreDescribeGroup = new(
        "AWSIdentityStore.DescribeGroup");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreDescribeGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreDescribeGroup => onAwsIdentityStoreDescribeGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreDescribeGroup, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreDescribeGroup) onAwsIdentityStoreDescribeGroup();
        else otherwise(Value);
    }
}
