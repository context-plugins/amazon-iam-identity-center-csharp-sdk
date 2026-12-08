using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The reason for the resource not found exception.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonKmsNotFoundExceptionWithoutKmsInvalidKeyUsageException>))]
public sealed class ReasonKmsNotFoundExceptionWithoutKmsInvalidKeyUsageException : OpenStringEnum<ReasonKmsNotFoundExceptionWithoutKmsInvalidKeyUsageException>
{
    private ReasonKmsNotFoundExceptionWithoutKmsInvalidKeyUsageException(string value) : base(value)
    {
    }

    public static readonly ReasonKmsNotFoundExceptionWithoutKmsInvalidKeyUsageException KmsNotFoundException = new(
        "KMS_NotFoundException");

    public TResult Match<TResult>(Func<TResult> onKmsNotFoundException, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KmsNotFoundException => onKmsNotFoundException(),
            _ => otherwise(Value)
        };

    public void Match(Action onKmsNotFoundException, Action<string> otherwise)
    {
        if (this == KmsNotFoundException) onKmsNotFoundException();
        else otherwise(Value);
    }
}
