using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeGroupMembership>))]
public sealed class XAmzTargetDescribeGroupMembership : OpenStringEnum<XAmzTargetDescribeGroupMembership>
{
    private XAmzTargetDescribeGroupMembership(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeGroupMembership AwsIdentityStoreDescribeGroupMembership = new(
        "AWSIdentityStore.DescribeGroupMembership");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreDescribeGroupMembership,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreDescribeGroupMembership => onAwsIdentityStoreDescribeGroupMembership(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreDescribeGroupMembership, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreDescribeGroupMembership) onAwsIdentityStoreDescribeGroupMembership();
        else otherwise(Value);
    }
}
