using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteInstanceAccessControlAttributeConfiguration>))]
public sealed class XAmzTargetDeleteInstanceAccessControlAttributeConfiguration : OpenStringEnum<XAmzTargetDeleteInstanceAccessControlAttributeConfiguration>
{
    private XAmzTargetDeleteInstanceAccessControlAttributeConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteInstanceAccessControlAttributeConfiguration SwbExternalServiceDeleteInstanceAccessControlAttributeConfiguration = new(
        "SWBExternalService.DeleteInstanceAccessControlAttributeConfiguration");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDeleteInstanceAccessControlAttributeConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceDeleteInstanceAccessControlAttributeConfiguration => onSwbExternalServiceDeleteInstanceAccessControlAttributeConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDeleteInstanceAccessControlAttributeConfiguration,
        Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceDeleteInstanceAccessControlAttributeConfiguration) onSwbExternalServiceDeleteInstanceAccessControlAttributeConfiguration();
        else otherwise(Value);
    }
}
