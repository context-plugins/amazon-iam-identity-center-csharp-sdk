using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateGroup>))]
public sealed class XAmzTargetCreateGroup : OpenStringEnum<XAmzTargetCreateGroup>
{
    private XAmzTargetCreateGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateGroup AwsIdentityStoreCreateGroup = new("AWSIdentityStore.CreateGroup");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreCreateGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreCreateGroup => onAwsIdentityStoreCreateGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreCreateGroup, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreCreateGroup) onAwsIdentityStoreCreateGroup();
        else otherwise(Value);
    }
}
