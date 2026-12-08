using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetGroupId>))]
public sealed class XAmzTargetGetGroupId : OpenStringEnum<XAmzTargetGetGroupId>
{
    private XAmzTargetGetGroupId(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetGroupId AwsIdentityStoreGetGroupId = new("AWSIdentityStore.GetGroupId");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreGetGroupId, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreGetGroupId => onAwsIdentityStoreGetGroupId(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreGetGroupId, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreGetGroupId) onAwsIdentityStoreGetGroupId();
        else otherwise(Value);
    }
}
