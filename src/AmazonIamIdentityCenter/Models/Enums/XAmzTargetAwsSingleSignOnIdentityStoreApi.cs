using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsSingleSignOnIdentityStoreApi>))]
public sealed class XAmzTargetAwsSingleSignOnIdentityStoreApi : OpenStringEnum<XAmzTargetAwsSingleSignOnIdentityStoreApi>
{
    private XAmzTargetAwsSingleSignOnIdentityStoreApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsSingleSignOnIdentityStoreApi AwsIdentityStoreDescribeIdentityStore = new(
        "AWSIdentityStore.DescribeIdentityStore");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreDescribeIdentityStore,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreDescribeIdentityStore => onAwsIdentityStoreDescribeIdentityStore(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreDescribeIdentityStore, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreDescribeIdentityStore) onAwsIdentityStoreDescribeIdentityStore();
        else otherwise(Value);
    }
}
