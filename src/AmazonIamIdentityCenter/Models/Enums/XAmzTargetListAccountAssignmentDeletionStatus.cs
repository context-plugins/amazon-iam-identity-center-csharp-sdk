using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAccountAssignmentDeletionStatus>))]
public sealed class XAmzTargetListAccountAssignmentDeletionStatus : OpenStringEnum<XAmzTargetListAccountAssignmentDeletionStatus>
{
    private XAmzTargetListAccountAssignmentDeletionStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAccountAssignmentDeletionStatus SwbExternalServiceListAccountAssignmentDeletionStatus = new(
        "SWBExternalService.ListAccountAssignmentDeletionStatus");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListAccountAssignmentDeletionStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceListAccountAssignmentDeletionStatus => onSwbExternalServiceListAccountAssignmentDeletionStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListAccountAssignmentDeletionStatus, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceListAccountAssignmentDeletionStatus) onSwbExternalServiceListAccountAssignmentDeletionStatus();
        else otherwise(Value);
    }
}
