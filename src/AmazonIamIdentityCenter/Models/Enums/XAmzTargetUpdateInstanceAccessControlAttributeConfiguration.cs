using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateInstanceAccessControlAttributeConfiguration>))]
public sealed class XAmzTargetUpdateInstanceAccessControlAttributeConfiguration : OpenStringEnum<XAmzTargetUpdateInstanceAccessControlAttributeConfiguration>
{
    private XAmzTargetUpdateInstanceAccessControlAttributeConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateInstanceAccessControlAttributeConfiguration SwbExternalServiceUpdateInstanceAccessControlAttributeConfiguration = new(
        "SWBExternalService.UpdateInstanceAccessControlAttributeConfiguration");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceUpdateInstanceAccessControlAttributeConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceUpdateInstanceAccessControlAttributeConfiguration => onSwbExternalServiceUpdateInstanceAccessControlAttributeConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceUpdateInstanceAccessControlAttributeConfiguration,
        Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceUpdateInstanceAccessControlAttributeConfiguration) onSwbExternalServiceUpdateInstanceAccessControlAttributeConfiguration();
        else otherwise(Value);
    }
}
