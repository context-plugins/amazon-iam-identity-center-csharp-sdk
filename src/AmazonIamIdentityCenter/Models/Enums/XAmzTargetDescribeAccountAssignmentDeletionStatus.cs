using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAccountAssignmentDeletionStatus>))]
public sealed class XAmzTargetDescribeAccountAssignmentDeletionStatus : OpenStringEnum<XAmzTargetDescribeAccountAssignmentDeletionStatus>
{
    private XAmzTargetDescribeAccountAssignmentDeletionStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAccountAssignmentDeletionStatus SwbExternalServiceDescribeAccountAssignmentDeletionStatus = new(
        "SWBExternalService.DescribeAccountAssignmentDeletionStatus");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDescribeAccountAssignmentDeletionStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceDescribeAccountAssignmentDeletionStatus => onSwbExternalServiceDescribeAccountAssignmentDeletionStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDescribeAccountAssignmentDeletionStatus, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceDescribeAccountAssignmentDeletionStatus) onSwbExternalServiceDescribeAccountAssignmentDeletionStatus();
        else otherwise(Value);
    }
}
