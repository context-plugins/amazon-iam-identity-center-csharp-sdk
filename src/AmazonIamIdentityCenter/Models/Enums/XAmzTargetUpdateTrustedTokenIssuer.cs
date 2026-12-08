using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateTrustedTokenIssuer>))]
public sealed class XAmzTargetUpdateTrustedTokenIssuer : OpenStringEnum<XAmzTargetUpdateTrustedTokenIssuer>
{
    private XAmzTargetUpdateTrustedTokenIssuer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateTrustedTokenIssuer SwbExternalServiceUpdateTrustedTokenIssuer = new(
        "SWBExternalService.UpdateTrustedTokenIssuer");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceUpdateTrustedTokenIssuer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceUpdateTrustedTokenIssuer => onSwbExternalServiceUpdateTrustedTokenIssuer(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceUpdateTrustedTokenIssuer, Action<string> otherwise)
    {
        if (this == SwbExternalServiceUpdateTrustedTokenIssuer) onSwbExternalServiceUpdateTrustedTokenIssuer();
        else otherwise(Value);
    }
}
