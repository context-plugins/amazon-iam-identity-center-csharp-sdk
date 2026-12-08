using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateApplication>))]
public sealed class XAmzTargetUpdateApplication : OpenStringEnum<XAmzTargetUpdateApplication>
{
    private XAmzTargetUpdateApplication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateApplication SwbExternalServiceUpdateApplication = new(
        "SWBExternalService.UpdateApplication");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceUpdateApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceUpdateApplication => onSwbExternalServiceUpdateApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceUpdateApplication, Action<string> otherwise)
    {
        if (this == SwbExternalServiceUpdateApplication) onSwbExternalServiceUpdateApplication();
        else otherwise(Value);
    }
}
