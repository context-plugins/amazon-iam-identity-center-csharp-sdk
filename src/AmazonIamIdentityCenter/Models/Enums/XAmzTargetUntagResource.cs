using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource SwbExternalServiceUntagResource = new(
        "SWBExternalService.UntagResource");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceUntagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceUntagResource => onSwbExternalServiceUntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceUntagResource, Action<string> otherwise)
    {
        if (this == SwbExternalServiceUntagResource) onSwbExternalServiceUntagResource();
        else otherwise(Value);
    }
}
