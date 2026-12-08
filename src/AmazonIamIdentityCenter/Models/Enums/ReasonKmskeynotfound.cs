using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// Indicates the reason for a resource not found error when the service is unable to access a Customer Managed KMS key. For non-KMS permission errors, this field is not included.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonKmskeynotfound>))]
public sealed class ReasonKmskeynotfound : OpenStringEnum<ReasonKmskeynotfound>
{
    private ReasonKmskeynotfound(string value) : base(value)
    {
    }

    public static readonly ReasonKmskeynotfound KmsKeyNotFound = new("KMS_KEY_NOT_FOUND");

    public TResult Match<TResult>(Func<TResult> onKmsKeyNotFound, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KmsKeyNotFound => onKmsKeyNotFound(),
            _ => otherwise(Value)
        };

    public void Match(Action onKmsKeyNotFound, Action<string> otherwise)
    {
        if (this == KmsKeyNotFound) onKmsKeyNotFound();
        else otherwise(Value);
    }
}
