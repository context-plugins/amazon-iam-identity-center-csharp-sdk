using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateAccountAssignment>))]
public sealed class XAmzTargetCreateAccountAssignment : OpenStringEnum<XAmzTargetCreateAccountAssignment>
{
    private XAmzTargetCreateAccountAssignment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateAccountAssignment SwbExternalServiceCreateAccountAssignment = new(
        "SWBExternalService.CreateAccountAssignment");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceCreateAccountAssignment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceCreateAccountAssignment => onSwbExternalServiceCreateAccountAssignment(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceCreateAccountAssignment, Action<string> otherwise)
    {
        if (this == SwbExternalServiceCreateAccountAssignment) onSwbExternalServiceCreateAccountAssignment();
        else otherwise(Value);
    }
}
