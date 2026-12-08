using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget SwbExternalServicePutApplicationAccessScope = new(
        "SWBExternalService.PutApplicationAccessScope");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServicePutApplicationAccessScope,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServicePutApplicationAccessScope => onSwbExternalServicePutApplicationAccessScope(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServicePutApplicationAccessScope, Action<string> otherwise)
    {
        if (this == SwbExternalServicePutApplicationAccessScope) onSwbExternalServicePutApplicationAccessScope();
        else otherwise(Value);
    }
}
