using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsSingleSignOnApplicationAssignmentApi>))]
public sealed class XAmzTargetAwsSingleSignOnApplicationAssignmentApi : OpenStringEnum<XAmzTargetAwsSingleSignOnApplicationAssignmentApi>
{
    private XAmzTargetAwsSingleSignOnApplicationAssignmentApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsSingleSignOnApplicationAssignmentApi SwbExternalServiceCreateApplicationAssignment = new(
        "SWBExternalService.CreateApplicationAssignment");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceCreateApplicationAssignment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceCreateApplicationAssignment => onSwbExternalServiceCreateApplicationAssignment(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceCreateApplicationAssignment, Action<string> otherwise)
    {
        if (this == SwbExternalServiceCreateApplicationAssignment) onSwbExternalServiceCreateApplicationAssignment();
        else otherwise(Value);
    }
}
