using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// A string that uniquely identifies a reason for the error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonVariantXztcaq>))]
public sealed class ReasonVariantXztcaq : OpenStringEnum<ReasonVariantXztcaq>
{
    private ReasonVariantXztcaq(string value) : base(value)
    {
    }

    public static readonly ReasonVariantXztcaq KmsAccessDeniedException = new("KMS_AccessDeniedException");

    public TResult Match<TResult>(Func<TResult> onKmsAccessDeniedException, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KmsAccessDeniedException => onKmsAccessDeniedException(),
            _ => otherwise(Value)
        };

    public void Match(Action onKmsAccessDeniedException, Action<string> otherwise)
    {
        if (this == KmsAccessDeniedException) onKmsAccessDeniedException();
        else otherwise(Value);
    }
}
