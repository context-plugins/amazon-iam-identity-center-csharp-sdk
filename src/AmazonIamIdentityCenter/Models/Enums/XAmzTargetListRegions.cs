using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListRegions>))]
public sealed class XAmzTargetListRegions : OpenStringEnum<XAmzTargetListRegions>
{
    private XAmzTargetListRegions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListRegions SwbExternalServiceListRegions = new("SWBExternalService.ListRegions");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListRegions, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceListRegions => onSwbExternalServiceListRegions(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListRegions, Action<string> otherwise)
    {
        if (this == SwbExternalServiceListRegions) onSwbExternalServiceListRegions();
        else otherwise(Value);
    }
}
