using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteAccountAssignment>))]
public sealed class XAmzTargetDeleteAccountAssignment : OpenStringEnum<XAmzTargetDeleteAccountAssignment>
{
    private XAmzTargetDeleteAccountAssignment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteAccountAssignment SwbExternalServiceDeleteAccountAssignment = new(
        "SWBExternalService.DeleteAccountAssignment");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDeleteAccountAssignment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceDeleteAccountAssignment => onSwbExternalServiceDeleteAccountAssignment(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDeleteAccountAssignment, Action<string> otherwise)
    {
        if (this == SwbExternalServiceDeleteAccountAssignment) onSwbExternalServiceDeleteAccountAssignment();
        else otherwise(Value);
    }
}
