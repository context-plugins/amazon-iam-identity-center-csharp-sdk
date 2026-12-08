using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The reason for the validation exception.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonKmsInvalidKeyUsageException>))]
public sealed class ReasonKmsInvalidKeyUsageException : OpenStringEnum<ReasonKmsInvalidKeyUsageException>
{
    private ReasonKmsInvalidKeyUsageException(string value) : base(value)
    {
    }

    public static readonly ReasonKmsInvalidKeyUsageException KmsInvalidKeyUsageException = new(
        "KMS_InvalidKeyUsageException");

    public static readonly ReasonKmsInvalidKeyUsageException KmsInvalidStateException = new(
        "KMS_InvalidStateException");

    public static readonly ReasonKmsInvalidKeyUsageException KmsDisabledException = new("KMS_DisabledException");

    public TResult Match<TResult>(Func<TResult> onKmsInvalidKeyUsageException,
        Func<TResult> onKmsInvalidStateException,
        Func<TResult> onKmsDisabledException,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KmsInvalidKeyUsageException => onKmsInvalidKeyUsageException(),
            _ when this == KmsInvalidStateException => onKmsInvalidStateException(),
            _ when this == KmsDisabledException => onKmsDisabledException(),
            _ => otherwise(Value)
        };

    public void Match(Action onKmsInvalidKeyUsageException,
        Action onKmsInvalidStateException,
        Action onKmsDisabledException,
        Action<string> otherwise)
    {
        if (this == KmsInvalidKeyUsageException) onKmsInvalidKeyUsageException();
        else if (this == KmsInvalidStateException) onKmsInvalidStateException();
        else if (this == KmsDisabledException) onKmsDisabledException();
        else otherwise(Value);
    }
}
