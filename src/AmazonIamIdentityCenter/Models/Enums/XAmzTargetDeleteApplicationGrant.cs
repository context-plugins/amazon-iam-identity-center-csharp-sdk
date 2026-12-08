using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteApplicationGrant>))]
public sealed class XAmzTargetDeleteApplicationGrant : OpenStringEnum<XAmzTargetDeleteApplicationGrant>
{
    private XAmzTargetDeleteApplicationGrant(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteApplicationGrant SwbExternalServiceDeleteApplicationGrant = new(
        "SWBExternalService.DeleteApplicationGrant");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDeleteApplicationGrant,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceDeleteApplicationGrant => onSwbExternalServiceDeleteApplicationGrant(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDeleteApplicationGrant, Action<string> otherwise)
    {
        if (this == SwbExternalServiceDeleteApplicationGrant) onSwbExternalServiceDeleteApplicationGrant();
        else otherwise(Value);
    }
}
