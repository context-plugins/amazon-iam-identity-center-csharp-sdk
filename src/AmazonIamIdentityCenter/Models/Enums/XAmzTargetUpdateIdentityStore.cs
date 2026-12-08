using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateIdentityStore>))]
public sealed class XAmzTargetUpdateIdentityStore : OpenStringEnum<XAmzTargetUpdateIdentityStore>
{
    private XAmzTargetUpdateIdentityStore(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateIdentityStore AwsIdentityStoreUpdateIdentityStore = new(
        "AWSIdentityStore.UpdateIdentityStore");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreUpdateIdentityStore,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreUpdateIdentityStore => onAwsIdentityStoreUpdateIdentityStore(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreUpdateIdentityStore, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreUpdateIdentityStore) onAwsIdentityStoreUpdateIdentityStore();
        else otherwise(Value);
    }
}
