using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeApplicationProvider>))]
public sealed class XAmzTargetDescribeApplicationProvider : OpenStringEnum<XAmzTargetDescribeApplicationProvider>
{
    private XAmzTargetDescribeApplicationProvider(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeApplicationProvider SwbExternalServiceDescribeApplicationProvider = new(
        "SWBExternalService.DescribeApplicationProvider");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDescribeApplicationProvider,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceDescribeApplicationProvider => onSwbExternalServiceDescribeApplicationProvider(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDescribeApplicationProvider, Action<string> otherwise)
    {
        if (this == SwbExternalServiceDescribeApplicationProvider) onSwbExternalServiceDescribeApplicationProvider();
        else otherwise(Value);
    }
}
