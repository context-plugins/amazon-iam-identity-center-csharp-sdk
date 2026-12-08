using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetUserId>))]
public sealed class XAmzTargetGetUserId : OpenStringEnum<XAmzTargetGetUserId>
{
    private XAmzTargetGetUserId(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetUserId AwsIdentityStoreGetUserId = new("AWSIdentityStore.GetUserId");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreGetUserId, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreGetUserId => onAwsIdentityStoreGetUserId(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreGetUserId, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreGetUserId) onAwsIdentityStoreGetUserId();
        else otherwise(Value);
    }
}
