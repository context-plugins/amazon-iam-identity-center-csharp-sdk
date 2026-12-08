using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateGroupMembership>))]
public sealed class XAmzTargetCreateGroupMembership : OpenStringEnum<XAmzTargetCreateGroupMembership>
{
    private XAmzTargetCreateGroupMembership(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateGroupMembership AwsIdentityStoreCreateGroupMembership = new(
        "AWSIdentityStore.CreateGroupMembership");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreCreateGroupMembership,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreCreateGroupMembership => onAwsIdentityStoreCreateGroupMembership(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreCreateGroupMembership, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreCreateGroupMembership) onAwsIdentityStoreCreateGroupMembership();
        else otherwise(Value);
    }
}
