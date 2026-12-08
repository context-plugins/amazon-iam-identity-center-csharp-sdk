using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeApplicationAssignment>))]
public sealed class XAmzTargetDescribeApplicationAssignment : OpenStringEnum<XAmzTargetDescribeApplicationAssignment>
{
    private XAmzTargetDescribeApplicationAssignment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeApplicationAssignment SwbExternalServiceDescribeApplicationAssignment = new(
        "SWBExternalService.DescribeApplicationAssignment");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDescribeApplicationAssignment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceDescribeApplicationAssignment => onSwbExternalServiceDescribeApplicationAssignment(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDescribeApplicationAssignment, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceDescribeApplicationAssignment) onSwbExternalServiceDescribeApplicationAssignment();
        else otherwise(Value);
    }
}
