using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeInstanceAccessControlAttributeConfiguration>))]
public sealed class XAmzTargetDescribeInstanceAccessControlAttributeConfiguration : OpenStringEnum<XAmzTargetDescribeInstanceAccessControlAttributeConfiguration>
{
    private XAmzTargetDescribeInstanceAccessControlAttributeConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeInstanceAccessControlAttributeConfiguration SwbExternalServiceDescribeInstanceAccessControlAttributeConfiguration = new(
        "SWBExternalService.DescribeInstanceAccessControlAttributeConfiguration");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDescribeInstanceAccessControlAttributeConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceDescribeInstanceAccessControlAttributeConfiguration => onSwbExternalServiceDescribeInstanceAccessControlAttributeConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDescribeInstanceAccessControlAttributeConfiguration,
        Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceDescribeInstanceAccessControlAttributeConfiguration) onSwbExternalServiceDescribeInstanceAccessControlAttributeConfiguration();
        else otherwise(Value);
    }
}
