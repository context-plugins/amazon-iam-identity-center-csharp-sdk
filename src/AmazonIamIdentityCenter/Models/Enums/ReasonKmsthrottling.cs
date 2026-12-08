using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// Indicates the reason for the throttling error when the service is unable to access a Customer Managed KMS key. For non-KMS permission errors, this field is not included.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonKmsthrottling>))]
public sealed class ReasonKmsthrottling : OpenStringEnum<ReasonKmsthrottling>
{
    private ReasonKmsthrottling(string value) : base(value)
    {
    }

    public static readonly ReasonKmsthrottling KmsThrottling = new("KMS_THROTTLING");

    public TResult Match<TResult>(Func<TResult> onKmsThrottling, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KmsThrottling => onKmsThrottling(),
            _ => otherwise(Value)
        };

    public void Match(Action onKmsThrottling, Action<string> otherwise)
    {
        if (this == KmsThrottling) onKmsThrottling();
        else otherwise(Value);
    }
}
