using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateInstance>))]
public sealed class XAmzTargetUpdateInstance : OpenStringEnum<XAmzTargetUpdateInstance>
{
    private XAmzTargetUpdateInstance(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateInstance SwbExternalServiceUpdateInstance = new(
        "SWBExternalService.UpdateInstance");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceUpdateInstance, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceUpdateInstance => onSwbExternalServiceUpdateInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceUpdateInstance, Action<string> otherwise)
    {
        if (this == SwbExternalServiceUpdateInstance) onSwbExternalServiceUpdateInstance();
        else otherwise(Value);
    }
}
