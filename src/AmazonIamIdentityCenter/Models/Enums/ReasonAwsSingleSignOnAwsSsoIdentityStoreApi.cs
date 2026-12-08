using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// Indicates the reason for an access denial when returned by KMS while accessing a Customer Managed KMS key. For non-KMS access-denied errors, this field is not included.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonAwsSingleSignOnAwsSsoIdentityStoreApi>))]
public sealed class ReasonAwsSingleSignOnAwsSsoIdentityStoreApi : OpenStringEnum<ReasonAwsSingleSignOnAwsSsoIdentityStoreApi>
{
    private ReasonAwsSingleSignOnAwsSsoIdentityStoreApi(string value) : base(value)
    {
    }

    public static readonly ReasonAwsSingleSignOnAwsSsoIdentityStoreApi KmsAccessDenied = new("KMS_ACCESS_DENIED");

    public TResult Match<TResult>(Func<TResult> onKmsAccessDenied, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KmsAccessDenied => onKmsAccessDenied(),
            _ => otherwise(Value)
        };

    public void Match(Action onKmsAccessDenied, Action<string> otherwise)
    {
        if (this == KmsAccessDenied) onKmsAccessDenied();
        else otherwise(Value);
    }
}
