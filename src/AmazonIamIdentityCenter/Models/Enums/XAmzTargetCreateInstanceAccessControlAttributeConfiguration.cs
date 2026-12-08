using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateInstanceAccessControlAttributeConfiguration>))]
public sealed class XAmzTargetCreateInstanceAccessControlAttributeConfiguration : OpenStringEnum<XAmzTargetCreateInstanceAccessControlAttributeConfiguration>
{
    private XAmzTargetCreateInstanceAccessControlAttributeConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateInstanceAccessControlAttributeConfiguration SwbExternalServiceCreateInstanceAccessControlAttributeConfiguration = new(
        "SWBExternalService.CreateInstanceAccessControlAttributeConfiguration");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceCreateInstanceAccessControlAttributeConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceCreateInstanceAccessControlAttributeConfiguration => onSwbExternalServiceCreateInstanceAccessControlAttributeConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceCreateInstanceAccessControlAttributeConfiguration,
        Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceCreateInstanceAccessControlAttributeConfiguration) onSwbExternalServiceCreateInstanceAccessControlAttributeConfiguration();
        else otherwise(Value);
    }
}
