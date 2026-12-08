using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteInstance>))]
public sealed class XAmzTargetDeleteInstance : OpenStringEnum<XAmzTargetDeleteInstance>
{
    private XAmzTargetDeleteInstance(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteInstance SwbExternalServiceDeleteInstance = new(
        "SWBExternalService.DeleteInstance");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDeleteInstance, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceDeleteInstance => onSwbExternalServiceDeleteInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDeleteInstance, Action<string> otherwise)
    {
        if (this == SwbExternalServiceDeleteInstance) onSwbExternalServiceDeleteInstance();
        else otherwise(Value);
    }
}
