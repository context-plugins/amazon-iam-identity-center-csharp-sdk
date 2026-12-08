using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListApplicationAssignmentsForPrincipal>))]
public sealed class XAmzTargetListApplicationAssignmentsForPrincipal : OpenStringEnum<XAmzTargetListApplicationAssignmentsForPrincipal>
{
    private XAmzTargetListApplicationAssignmentsForPrincipal(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListApplicationAssignmentsForPrincipal SwbExternalServiceListApplicationAssignmentsForPrincipal = new(
        "SWBExternalService.ListApplicationAssignmentsForPrincipal");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListApplicationAssignmentsForPrincipal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceListApplicationAssignmentsForPrincipal => onSwbExternalServiceListApplicationAssignmentsForPrincipal(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListApplicationAssignmentsForPrincipal, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceListApplicationAssignmentsForPrincipal) onSwbExternalServiceListApplicationAssignmentsForPrincipal();
        else otherwise(Value);
    }
}
