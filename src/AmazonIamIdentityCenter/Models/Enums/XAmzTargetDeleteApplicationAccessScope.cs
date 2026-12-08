using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteApplicationAccessScope>))]
public sealed class XAmzTargetDeleteApplicationAccessScope : OpenStringEnum<XAmzTargetDeleteApplicationAccessScope>
{
    private XAmzTargetDeleteApplicationAccessScope(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteApplicationAccessScope SwbExternalServiceDeleteApplicationAccessScope = new(
        "SWBExternalService.DeleteApplicationAccessScope");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDeleteApplicationAccessScope,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceDeleteApplicationAccessScope => onSwbExternalServiceDeleteApplicationAccessScope(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDeleteApplicationAccessScope, Action<string> otherwise)
    {
        if (this == SwbExternalServiceDeleteApplicationAccessScope) onSwbExternalServiceDeleteApplicationAccessScope();
        else otherwise(Value);
    }
}
