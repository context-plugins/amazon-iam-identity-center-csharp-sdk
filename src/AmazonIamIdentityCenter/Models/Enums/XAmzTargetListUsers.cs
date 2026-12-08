using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListUsers>))]
public sealed class XAmzTargetListUsers : OpenStringEnum<XAmzTargetListUsers>
{
    private XAmzTargetListUsers(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListUsers AwsIdentityStoreListUsers = new("AWSIdentityStore.ListUsers");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreListUsers, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreListUsers => onAwsIdentityStoreListUsers(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreListUsers, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreListUsers) onAwsIdentityStoreListUsers();
        else otherwise(Value);
    }
}
