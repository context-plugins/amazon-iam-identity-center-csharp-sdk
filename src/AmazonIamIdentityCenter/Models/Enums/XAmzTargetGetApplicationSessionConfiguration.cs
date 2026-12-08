using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetApplicationSessionConfiguration>))]
public sealed class XAmzTargetGetApplicationSessionConfiguration : OpenStringEnum<XAmzTargetGetApplicationSessionConfiguration>
{
    private XAmzTargetGetApplicationSessionConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetApplicationSessionConfiguration SwbExternalServiceGetApplicationSessionConfiguration = new(
        "SWBExternalService.GetApplicationSessionConfiguration");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceGetApplicationSessionConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceGetApplicationSessionConfiguration => onSwbExternalServiceGetApplicationSessionConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceGetApplicationSessionConfiguration, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceGetApplicationSessionConfiguration) onSwbExternalServiceGetApplicationSessionConfiguration();
        else otherwise(Value);
    }
}
