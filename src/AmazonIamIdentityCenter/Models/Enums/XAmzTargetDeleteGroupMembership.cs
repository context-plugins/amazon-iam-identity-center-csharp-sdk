using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteGroupMembership>))]
public sealed class XAmzTargetDeleteGroupMembership : OpenStringEnum<XAmzTargetDeleteGroupMembership>
{
    private XAmzTargetDeleteGroupMembership(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteGroupMembership AwsIdentityStoreDeleteGroupMembership = new(
        "AWSIdentityStore.DeleteGroupMembership");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreDeleteGroupMembership,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreDeleteGroupMembership => onAwsIdentityStoreDeleteGroupMembership(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreDeleteGroupMembership, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreDeleteGroupMembership) onAwsIdentityStoreDeleteGroupMembership();
        else otherwise(Value);
    }
}
