using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListApplicationAccessScopes>))]
public sealed class XAmzTargetListApplicationAccessScopes : OpenStringEnum<XAmzTargetListApplicationAccessScopes>
{
    private XAmzTargetListApplicationAccessScopes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListApplicationAccessScopes SwbExternalServiceListApplicationAccessScopes = new(
        "SWBExternalService.ListApplicationAccessScopes");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListApplicationAccessScopes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceListApplicationAccessScopes => onSwbExternalServiceListApplicationAccessScopes(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListApplicationAccessScopes, Action<string> otherwise)
    {
        if (this == SwbExternalServiceListApplicationAccessScopes) onSwbExternalServiceListApplicationAccessScopes();
        else otherwise(Value);
    }
}
