using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// A string that uniquely identifies a reason for the error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonKmsNotFoundExceptionAwsSingleSignOnOperationsApi>))]
public sealed class ReasonKmsNotFoundExceptionAwsSingleSignOnOperationsApi : OpenStringEnum<ReasonKmsNotFoundExceptionAwsSingleSignOnOperationsApi>
{
    private ReasonKmsNotFoundExceptionAwsSingleSignOnOperationsApi(string value) : base(value)
    {
    }

    public static readonly ReasonKmsNotFoundExceptionAwsSingleSignOnOperationsApi KmsNotFoundException = new(
        "KMS_NotFoundException");

    public static readonly ReasonKmsNotFoundExceptionAwsSingleSignOnOperationsApi KmsInvalidKeyUsageException = new(
        "KMS_InvalidKeyUsageException");

    public static readonly ReasonKmsNotFoundExceptionAwsSingleSignOnOperationsApi KmsInvalidStateException = new(
        "KMS_InvalidStateException");

    public static readonly ReasonKmsNotFoundExceptionAwsSingleSignOnOperationsApi KmsDisabledException = new(
        "KMS_DisabledException");

    public TResult Match<TResult>(Func<TResult> onKmsNotFoundException,
        Func<TResult> onKmsInvalidKeyUsageException,
        Func<TResult> onKmsInvalidStateException,
        Func<TResult> onKmsDisabledException,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KmsNotFoundException => onKmsNotFoundException(),
            _ when this == KmsInvalidKeyUsageException => onKmsInvalidKeyUsageException(),
            _ when this == KmsInvalidStateException => onKmsInvalidStateException(),
            _ when this == KmsDisabledException => onKmsDisabledException(),
            _ => otherwise(Value)
        };

    public void Match(Action onKmsNotFoundException,
        Action onKmsInvalidKeyUsageException,
        Action onKmsInvalidStateException,
        Action onKmsDisabledException,
        Action<string> otherwise)
    {
        if (this == KmsNotFoundException) onKmsNotFoundException();
        else if (this == KmsInvalidKeyUsageException) onKmsInvalidKeyUsageException();
        else if (this == KmsInvalidStateException) onKmsInvalidStateException();
        else if (this == KmsDisabledException) onKmsDisabledException();
        else otherwise(Value);
    }
}
