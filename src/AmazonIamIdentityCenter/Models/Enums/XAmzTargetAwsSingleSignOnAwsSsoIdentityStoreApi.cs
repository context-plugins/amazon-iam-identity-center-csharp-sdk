using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsSingleSignOnAwsSsoIdentityStoreApi>))]
public sealed class XAmzTargetAwsSingleSignOnAwsSsoIdentityStoreApi : OpenStringEnum<XAmzTargetAwsSingleSignOnAwsSsoIdentityStoreApi>
{
    private XAmzTargetAwsSingleSignOnAwsSsoIdentityStoreApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsSingleSignOnAwsSsoIdentityStoreApi AwsIdentityStoreIsMemberInGroups = new(
        "AWSIdentityStore.IsMemberInGroups");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreIsMemberInGroups, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreIsMemberInGroups => onAwsIdentityStoreIsMemberInGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreIsMemberInGroups, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreIsMemberInGroups) onAwsIdentityStoreIsMemberInGroups();
        else otherwise(Value);
    }
}
