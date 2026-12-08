using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The reason for the access denied exception.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Reason>))]
public sealed class Reason : OpenStringEnum<Reason>
{
    private Reason(string value) : base(value)
    {
    }

    public static readonly Reason KmsAccessDeniedException = new("KMS_AccessDeniedException");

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
