using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutApplicationSessionConfiguration>))]
public sealed class XAmzTargetPutApplicationSessionConfiguration : OpenStringEnum<XAmzTargetPutApplicationSessionConfiguration>
{
    private XAmzTargetPutApplicationSessionConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutApplicationSessionConfiguration SwbExternalServicePutApplicationSessionConfiguration = new(
        "SWBExternalService.PutApplicationSessionConfiguration");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServicePutApplicationSessionConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServicePutApplicationSessionConfiguration => onSwbExternalServicePutApplicationSessionConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServicePutApplicationSessionConfiguration, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServicePutApplicationSessionConfiguration) onSwbExternalServicePutApplicationSessionConfiguration();
        else otherwise(Value);
    }
}
