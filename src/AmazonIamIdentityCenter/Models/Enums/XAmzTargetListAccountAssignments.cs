using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAccountAssignments>))]
public sealed class XAmzTargetListAccountAssignments : OpenStringEnum<XAmzTargetListAccountAssignments>
{
    private XAmzTargetListAccountAssignments(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAccountAssignments SwbExternalServiceListAccountAssignments = new(
        "SWBExternalService.ListAccountAssignments");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListAccountAssignments,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceListAccountAssignments => onSwbExternalServiceListAccountAssignments(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListAccountAssignments, Action<string> otherwise)
    {
        if (this == SwbExternalServiceListAccountAssignments) onSwbExternalServiceListAccountAssignments();
        else otherwise(Value);
    }
}
