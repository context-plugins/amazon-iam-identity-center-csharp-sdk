using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListGroupMemberships>))]
public sealed class XAmzTargetListGroupMemberships : OpenStringEnum<XAmzTargetListGroupMemberships>
{
    private XAmzTargetListGroupMemberships(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListGroupMemberships AwsIdentityStoreListGroupMemberships = new(
        "AWSIdentityStore.ListGroupMemberships");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreListGroupMemberships,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreListGroupMemberships => onAwsIdentityStoreListGroupMemberships(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreListGroupMemberships, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreListGroupMemberships) onAwsIdentityStoreListGroupMemberships();
        else otherwise(Value);
    }
}
