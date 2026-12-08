using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAccountAssignmentsForPrincipal>))]
public sealed class XAmzTargetListAccountAssignmentsForPrincipal : OpenStringEnum<XAmzTargetListAccountAssignmentsForPrincipal>
{
    private XAmzTargetListAccountAssignmentsForPrincipal(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAccountAssignmentsForPrincipal SwbExternalServiceListAccountAssignmentsForPrincipal = new(
        "SWBExternalService.ListAccountAssignmentsForPrincipal");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListAccountAssignmentsForPrincipal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceListAccountAssignmentsForPrincipal => onSwbExternalServiceListAccountAssignmentsForPrincipal(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListAccountAssignmentsForPrincipal, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceListAccountAssignmentsForPrincipal) onSwbExternalServiceListAccountAssignmentsForPrincipal();
        else otherwise(Value);
    }
}
