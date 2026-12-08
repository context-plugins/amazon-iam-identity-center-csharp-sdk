using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteUser>))]
public sealed class XAmzTargetDeleteUser : OpenStringEnum<XAmzTargetDeleteUser>
{
    private XAmzTargetDeleteUser(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteUser AwsIdentityStoreDeleteUser = new("AWSIdentityStore.DeleteUser");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreDeleteUser, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreDeleteUser => onAwsIdentityStoreDeleteUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreDeleteUser, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreDeleteUser) onAwsIdentityStoreDeleteUser();
        else otherwise(Value);
    }
}
