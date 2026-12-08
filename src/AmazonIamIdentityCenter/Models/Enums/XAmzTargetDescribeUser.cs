using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeUser>))]
public sealed class XAmzTargetDescribeUser : OpenStringEnum<XAmzTargetDescribeUser>
{
    private XAmzTargetDescribeUser(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeUser AwsIdentityStoreDescribeUser = new("AWSIdentityStore.DescribeUser");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreDescribeUser, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreDescribeUser => onAwsIdentityStoreDescribeUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreDescribeUser, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreDescribeUser) onAwsIdentityStoreDescribeUser();
        else otherwise(Value);
    }
}
