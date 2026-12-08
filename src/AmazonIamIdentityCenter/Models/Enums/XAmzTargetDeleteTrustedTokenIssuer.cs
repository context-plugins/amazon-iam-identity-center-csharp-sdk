using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteTrustedTokenIssuer>))]
public sealed class XAmzTargetDeleteTrustedTokenIssuer : OpenStringEnum<XAmzTargetDeleteTrustedTokenIssuer>
{
    private XAmzTargetDeleteTrustedTokenIssuer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteTrustedTokenIssuer SwbExternalServiceDeleteTrustedTokenIssuer = new(
        "SWBExternalService.DeleteTrustedTokenIssuer");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDeleteTrustedTokenIssuer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceDeleteTrustedTokenIssuer => onSwbExternalServiceDeleteTrustedTokenIssuer(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDeleteTrustedTokenIssuer, Action<string> otherwise)
    {
        if (this == SwbExternalServiceDeleteTrustedTokenIssuer) onSwbExternalServiceDeleteTrustedTokenIssuer();
        else otherwise(Value);
    }
}
