using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetApplicationAccessScope>))]
public sealed class XAmzTargetGetApplicationAccessScope : OpenStringEnum<XAmzTargetGetApplicationAccessScope>
{
    private XAmzTargetGetApplicationAccessScope(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetApplicationAccessScope SwbExternalServiceGetApplicationAccessScope = new(
        "SWBExternalService.GetApplicationAccessScope");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceGetApplicationAccessScope,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceGetApplicationAccessScope => onSwbExternalServiceGetApplicationAccessScope(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceGetApplicationAccessScope, Action<string> otherwise)
    {
        if (this == SwbExternalServiceGetApplicationAccessScope) onSwbExternalServiceGetApplicationAccessScope();
        else otherwise(Value);
    }
}
