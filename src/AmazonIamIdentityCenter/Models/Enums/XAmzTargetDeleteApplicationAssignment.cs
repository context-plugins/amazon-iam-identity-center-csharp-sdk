using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteApplicationAssignment>))]
public sealed class XAmzTargetDeleteApplicationAssignment : OpenStringEnum<XAmzTargetDeleteApplicationAssignment>
{
    private XAmzTargetDeleteApplicationAssignment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteApplicationAssignment SwbExternalServiceDeleteApplicationAssignment = new(
        "SWBExternalService.DeleteApplicationAssignment");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDeleteApplicationAssignment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceDeleteApplicationAssignment => onSwbExternalServiceDeleteApplicationAssignment(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDeleteApplicationAssignment, Action<string> otherwise)
    {
        if (this == SwbExternalServiceDeleteApplicationAssignment) onSwbExternalServiceDeleteApplicationAssignment();
        else otherwise(Value);
    }
}
