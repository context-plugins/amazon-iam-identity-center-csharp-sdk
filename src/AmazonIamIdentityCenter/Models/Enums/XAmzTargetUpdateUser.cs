using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateUser>))]
public sealed class XAmzTargetUpdateUser : OpenStringEnum<XAmzTargetUpdateUser>
{
    private XAmzTargetUpdateUser(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateUser AwsIdentityStoreUpdateUser = new("AWSIdentityStore.UpdateUser");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreUpdateUser, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreUpdateUser => onAwsIdentityStoreUpdateUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreUpdateUser, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreUpdateUser) onAwsIdentityStoreUpdateUser();
        else otherwise(Value);
    }
}
