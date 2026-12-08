using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAccountAssignmentCreationStatus>))]
public sealed class XAmzTargetDescribeAccountAssignmentCreationStatus : OpenStringEnum<XAmzTargetDescribeAccountAssignmentCreationStatus>
{
    private XAmzTargetDescribeAccountAssignmentCreationStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAccountAssignmentCreationStatus SwbExternalServiceDescribeAccountAssignmentCreationStatus = new(
        "SWBExternalService.DescribeAccountAssignmentCreationStatus");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDescribeAccountAssignmentCreationStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceDescribeAccountAssignmentCreationStatus => onSwbExternalServiceDescribeAccountAssignmentCreationStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDescribeAccountAssignmentCreationStatus, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceDescribeAccountAssignmentCreationStatus) onSwbExternalServiceDescribeAccountAssignmentCreationStatus();
        else otherwise(Value);
    }
}
