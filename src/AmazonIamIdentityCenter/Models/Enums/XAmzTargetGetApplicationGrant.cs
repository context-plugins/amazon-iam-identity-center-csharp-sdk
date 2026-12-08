using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetApplicationGrant>))]
public sealed class XAmzTargetGetApplicationGrant : OpenStringEnum<XAmzTargetGetApplicationGrant>
{
    private XAmzTargetGetApplicationGrant(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetApplicationGrant SwbExternalServiceGetApplicationGrant = new(
        "SWBExternalService.GetApplicationGrant");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceGetApplicationGrant,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceGetApplicationGrant => onSwbExternalServiceGetApplicationGrant(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceGetApplicationGrant, Action<string> otherwise)
    {
        if (this == SwbExternalServiceGetApplicationGrant) onSwbExternalServiceGetApplicationGrant();
        else otherwise(Value);
    }
}
