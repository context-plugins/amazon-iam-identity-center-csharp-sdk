using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAccountAssignmentCreationStatus>))]
public sealed class XAmzTargetListAccountAssignmentCreationStatus : OpenStringEnum<XAmzTargetListAccountAssignmentCreationStatus>
{
    private XAmzTargetListAccountAssignmentCreationStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAccountAssignmentCreationStatus SwbExternalServiceListAccountAssignmentCreationStatus = new(
        "SWBExternalService.ListAccountAssignmentCreationStatus");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListAccountAssignmentCreationStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceListAccountAssignmentCreationStatus => onSwbExternalServiceListAccountAssignmentCreationStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListAccountAssignmentCreationStatus, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceListAccountAssignmentCreationStatus) onSwbExternalServiceListAccountAssignmentCreationStatus();
        else otherwise(Value);
    }
}
