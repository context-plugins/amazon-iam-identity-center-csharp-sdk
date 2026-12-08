using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The reason for the throttling exception.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonKmsThrottlingException>))]
public sealed class ReasonKmsThrottlingException : OpenStringEnum<ReasonKmsThrottlingException>
{
    private ReasonKmsThrottlingException(string value) : base(value)
    {
    }

    public static readonly ReasonKmsThrottlingException KmsThrottlingException = new("KMS_ThrottlingException");

    public TResult Match<TResult>(Func<TResult> onKmsThrottlingException, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KmsThrottlingException => onKmsThrottlingException(),
            _ => otherwise(Value)
        };

    public void Match(Action onKmsThrottlingException, Action<string> otherwise)
    {
        if (this == KmsThrottlingException) onKmsThrottlingException();
        else otherwise(Value);
    }
}
