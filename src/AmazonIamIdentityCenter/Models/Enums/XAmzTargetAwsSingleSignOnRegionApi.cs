using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsSingleSignOnRegionApi>))]
public sealed class XAmzTargetAwsSingleSignOnRegionApi : OpenStringEnum<XAmzTargetAwsSingleSignOnRegionApi>
{
    private XAmzTargetAwsSingleSignOnRegionApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsSingleSignOnRegionApi SwbExternalServiceAddRegion = new(
        "SWBExternalService.AddRegion");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceAddRegion, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceAddRegion => onSwbExternalServiceAddRegion(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceAddRegion, Action<string> otherwise)
    {
        if (this == SwbExternalServiceAddRegion) onSwbExternalServiceAddRegion();
        else otherwise(Value);
    }
}
