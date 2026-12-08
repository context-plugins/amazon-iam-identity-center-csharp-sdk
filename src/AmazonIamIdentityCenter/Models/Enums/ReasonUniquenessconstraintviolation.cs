using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// Indicates the reason for a conflict error when the service is unable to access a Customer Managed KMS key. For non-KMS permission errors, this field is not included.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonUniquenessconstraintviolation>))]
public sealed class ReasonUniquenessconstraintviolation : OpenStringEnum<ReasonUniquenessconstraintviolation>
{
    private ReasonUniquenessconstraintviolation(string value) : base(value)
    {
    }

    public static readonly ReasonUniquenessconstraintviolation UniquenessConstraintViolation = new(
        "UNIQUENESS_CONSTRAINT_VIOLATION");

    public static readonly ReasonUniquenessconstraintviolation ConcurrentModification = new("CONCURRENT_MODIFICATION");

    public TResult Match<TResult>(Func<TResult> onUniquenessConstraintViolation,
        Func<TResult> onConcurrentModification,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UniquenessConstraintViolation => onUniquenessConstraintViolation(),
            _ when this == ConcurrentModification => onConcurrentModification(),
            _ => otherwise(Value)
        };

    public void Match(Action onUniquenessConstraintViolation, Action onConcurrentModification, Action<string> otherwise)
    {
        if (this == UniquenessConstraintViolation) onUniquenessConstraintViolation();
        else if (this == ConcurrentModification) onConcurrentModification();
        else otherwise(Value);
    }
}
