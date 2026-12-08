using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListIdentityStores>))]
public sealed class XAmzTargetListIdentityStores : OpenStringEnum<XAmzTargetListIdentityStores>
{
    private XAmzTargetListIdentityStores(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListIdentityStores AwsIdentityStoreListIdentityStores = new(
        "AWSIdentityStore.ListIdentityStores");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreListIdentityStores,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreListIdentityStores => onAwsIdentityStoreListIdentityStores(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreListIdentityStores, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreListIdentityStores) onAwsIdentityStoreListIdentityStores();
        else otherwise(Value);
    }
}
