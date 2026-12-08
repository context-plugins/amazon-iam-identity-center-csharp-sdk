using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListApplicationAssignments>))]
public sealed class XAmzTargetListApplicationAssignments : OpenStringEnum<XAmzTargetListApplicationAssignments>
{
    private XAmzTargetListApplicationAssignments(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListApplicationAssignments SwbExternalServiceListApplicationAssignments = new(
        "SWBExternalService.ListApplicationAssignments");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListApplicationAssignments,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceListApplicationAssignments => onSwbExternalServiceListApplicationAssignments(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListApplicationAssignments, Action<string> otherwise)
    {
        if (this == SwbExternalServiceListApplicationAssignments) onSwbExternalServiceListApplicationAssignments();
        else otherwise(Value);
    }
}
