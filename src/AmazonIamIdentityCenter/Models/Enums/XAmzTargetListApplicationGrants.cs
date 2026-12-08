using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListApplicationGrants>))]
public sealed class XAmzTargetListApplicationGrants : OpenStringEnum<XAmzTargetListApplicationGrants>
{
    private XAmzTargetListApplicationGrants(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListApplicationGrants SwbExternalServiceListApplicationGrants = new(
        "SWBExternalService.ListApplicationGrants");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListApplicationGrants,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceListApplicationGrants => onSwbExternalServiceListApplicationGrants(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListApplicationGrants, Action<string> otherwise)
    {
        if (this == SwbExternalServiceListApplicationGrants) onSwbExternalServiceListApplicationGrants();
        else otherwise(Value);
    }
}
