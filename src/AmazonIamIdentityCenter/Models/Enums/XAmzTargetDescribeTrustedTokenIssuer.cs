using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeTrustedTokenIssuer>))]
public sealed class XAmzTargetDescribeTrustedTokenIssuer : OpenStringEnum<XAmzTargetDescribeTrustedTokenIssuer>
{
    private XAmzTargetDescribeTrustedTokenIssuer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeTrustedTokenIssuer SwbExternalServiceDescribeTrustedTokenIssuer = new(
        "SWBExternalService.DescribeTrustedTokenIssuer");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDescribeTrustedTokenIssuer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceDescribeTrustedTokenIssuer => onSwbExternalServiceDescribeTrustedTokenIssuer(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDescribeTrustedTokenIssuer, Action<string> otherwise)
    {
        if (this == SwbExternalServiceDescribeTrustedTokenIssuer) onSwbExternalServiceDescribeTrustedTokenIssuer();
        else otherwise(Value);
    }
}
