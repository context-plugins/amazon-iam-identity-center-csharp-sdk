using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateUser>))]
public sealed class XAmzTargetCreateUser : OpenStringEnum<XAmzTargetCreateUser>
{
    private XAmzTargetCreateUser(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateUser AwsIdentityStoreCreateUser = new("AWSIdentityStore.CreateUser");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreCreateUser, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreCreateUser => onAwsIdentityStoreCreateUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreCreateUser, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreCreateUser) onAwsIdentityStoreCreateUser();
        else otherwise(Value);
    }
}
