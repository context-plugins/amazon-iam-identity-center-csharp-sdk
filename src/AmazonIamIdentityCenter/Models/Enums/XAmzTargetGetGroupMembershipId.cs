using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetGroupMembershipId>))]
public sealed class XAmzTargetGetGroupMembershipId : OpenStringEnum<XAmzTargetGetGroupMembershipId>
{
    private XAmzTargetGetGroupMembershipId(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetGroupMembershipId AwsIdentityStoreGetGroupMembershipId = new(
        "AWSIdentityStore.GetGroupMembershipId");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreGetGroupMembershipId,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreGetGroupMembershipId => onAwsIdentityStoreGetGroupMembershipId(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreGetGroupMembershipId, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreGetGroupMembershipId) onAwsIdentityStoreGetGroupMembershipId();
        else otherwise(Value);
    }
}
