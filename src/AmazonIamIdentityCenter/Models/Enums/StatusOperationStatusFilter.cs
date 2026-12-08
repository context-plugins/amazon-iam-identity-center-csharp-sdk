using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// Filters the list operations result based on the status attribute.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusOperationStatusFilter>))]
public sealed class StatusOperationStatusFilter : OpenStringEnum<StatusOperationStatusFilter>
{
    private StatusOperationStatusFilter(string value) : base(value)
    {
    }

    public static readonly StatusOperationStatusFilter InProgress = new("IN_PROGRESS");

    public static readonly StatusOperationStatusFilter Failed = new("FAILED");

    public static readonly StatusOperationStatusFilter Succeeded = new("SUCCEEDED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<TResult> onSucceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ when this == Succeeded => onSucceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onFailed, Action onSucceeded, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else if (this == Succeeded) onSucceeded();
        else otherwise(Value);
    }
}
