using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeApplication>))]
public sealed class XAmzTargetDescribeApplication : OpenStringEnum<XAmzTargetDescribeApplication>
{
    private XAmzTargetDescribeApplication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeApplication SwbExternalServiceDescribeApplication = new(
        "SWBExternalService.DescribeApplication");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDescribeApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceDescribeApplication => onSwbExternalServiceDescribeApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDescribeApplication, Action<string> otherwise)
    {
        if (this == SwbExternalServiceDescribeApplication) onSwbExternalServiceDescribeApplication();
        else otherwise(Value);
    }
}
