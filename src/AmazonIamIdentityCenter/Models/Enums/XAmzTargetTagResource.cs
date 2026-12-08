using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource SwbExternalServiceTagResource = new("SWBExternalService.TagResource");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceTagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceTagResource => onSwbExternalServiceTagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceTagResource, Action<string> otherwise)
    {
        if (this == SwbExternalServiceTagResource) onSwbExternalServiceTagResource();
        else otherwise(Value);
    }
}
