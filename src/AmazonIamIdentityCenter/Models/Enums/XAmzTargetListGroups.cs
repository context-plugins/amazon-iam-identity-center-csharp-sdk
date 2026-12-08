using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListGroups>))]
public sealed class XAmzTargetListGroups : OpenStringEnum<XAmzTargetListGroups>
{
    private XAmzTargetListGroups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListGroups AwsIdentityStoreListGroups = new("AWSIdentityStore.ListGroups");

    public TResult Match<TResult>(Func<TResult> onAwsIdentityStoreListGroups, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsIdentityStoreListGroups => onAwsIdentityStoreListGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsIdentityStoreListGroups, Action<string> otherwise)
    {
        if (this == AwsIdentityStoreListGroups) onAwsIdentityStoreListGroups();
        else otherwise(Value);
    }
}
