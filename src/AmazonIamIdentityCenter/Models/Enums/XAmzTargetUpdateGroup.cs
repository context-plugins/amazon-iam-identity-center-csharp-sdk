using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateGroup>))]
public sealed class XAmzTargetUpdateGroup : OpenStringEnum<XAmzTargetUpdateGroup>
{
    private XAmzTargetUpdateGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateGroup AwsIdentityStoreUpdateGroup = new("AWSIdentityStore.UpdateGroup");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreUpdateGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreUpdateGroup => onAwsIdentityStoreUpdateGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreUpdateGroup, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreUpdateGroup) onAwsIdentityStoreUpdateGroup();
        else otherwise(Value);
    }
}
