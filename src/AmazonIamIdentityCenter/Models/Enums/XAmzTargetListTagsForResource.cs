using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource SwbExternalServiceListTagsForResource = new(
        "SWBExternalService.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceListTagsForResource => onSwbExternalServiceListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListTagsForResource, Action<string> otherwise)
    {
        if (this == SwbExternalServiceListTagsForResource) onSwbExternalServiceListTagsForResource();
        else otherwise(Value);
    }
}
