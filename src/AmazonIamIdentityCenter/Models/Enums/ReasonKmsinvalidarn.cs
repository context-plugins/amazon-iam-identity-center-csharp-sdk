using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// Indicates the reason for the validation error when the service is unable to access a Customer Managed KMS key. For non-KMS permission errors, this field is not included.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonKmsinvalidarn>))]
public sealed class ReasonKmsinvalidarn : OpenStringEnum<ReasonKmsinvalidarn>
{
    private ReasonKmsinvalidarn(string value) : base(value)
    {
    }

    public static readonly ReasonKmsinvalidarn KmsInvalidArn = new("KMS_INVALID_ARN");

    public static readonly ReasonKmsinvalidarn KmsInvalidKeyUsage = new("KMS_INVALID_KEY_USAGE");

    public static readonly ReasonKmsinvalidarn KmsInvalidState = new("KMS_INVALID_STATE");

    public static readonly ReasonKmsinvalidarn KmsDisabled = new("KMS_DISABLED");

    public TResult Match<TResult>(Func<TResult> onKmsInvalidArn,
        Func<TResult> onKmsInvalidKeyUsage,
        Func<TResult> onKmsInvalidState,
        Func<TResult> onKmsDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KmsInvalidArn => onKmsInvalidArn(),
            _ when this == KmsInvalidKeyUsage => onKmsInvalidKeyUsage(),
            _ when this == KmsInvalidState => onKmsInvalidState(),
            _ when this == KmsDisabled => onKmsDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onKmsInvalidArn,
        Action onKmsInvalidKeyUsage,
        Action onKmsInvalidState,
        Action onKmsDisabled,
        Action<string> otherwise)
    {
        if (this == KmsInvalidArn) onKmsInvalidArn();
        else if (this == KmsInvalidKeyUsage) onKmsInvalidKeyUsage();
        else if (this == KmsInvalidState) onKmsInvalidState();
        else if (this == KmsDisabled) onKmsDisabled();
        else otherwise(Value);
    }
}
