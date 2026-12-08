using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListGroupMembershipsForMember>))]
public sealed class XAmzTargetListGroupMembershipsForMember : OpenStringEnum<XAmzTargetListGroupMembershipsForMember>
{
    private XAmzTargetListGroupMembershipsForMember(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListGroupMembershipsForMember AwsIdentityStoreListGroupMembershipsForMember = new(
        "AWSIdentityStore.ListGroupMembershipsForMember");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreListGroupMembershipsForMember,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsIdentityStoreListGroupMembershipsForMember => onAwsIdentityStoreListGroupMembershipsForMember(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreListGroupMembershipsForMember, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreListGroupMembershipsForMember) onAwsIdentityStoreListGroupMembershipsForMember();
        else otherwise(Value);
    }
}
