using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteGroup>))]
public sealed class XAmzTargetDeleteGroup : OpenStringEnum<XAmzTargetDeleteGroup>
{
    private XAmzTargetDeleteGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteGroup AwsIdentityStoreDeleteGroup = new("AWSIdentityStore.DeleteGroup");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreDeleteGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreDeleteGroup => onAwsIdentityStoreDeleteGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreDeleteGroup, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreDeleteGroup) onAwsIdentityStoreDeleteGroup();
        else otherwise(Value);
    }
}
