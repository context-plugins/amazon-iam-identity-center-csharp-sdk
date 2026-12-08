using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteApplication>))]
public sealed class XAmzTargetDeleteApplication : OpenStringEnum<XAmzTargetDeleteApplication>
{
    private XAmzTargetDeleteApplication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteApplication SwbExternalServiceDeleteApplication = new(
        "SWBExternalService.DeleteApplication");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDeleteApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceDeleteApplication => onSwbExternalServiceDeleteApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDeleteApplication, Action<string> otherwise)
    {
        if (this == SwbExternalServiceDeleteApplication) onSwbExternalServiceDeleteApplication();
        else otherwise(Value);
    }
}
