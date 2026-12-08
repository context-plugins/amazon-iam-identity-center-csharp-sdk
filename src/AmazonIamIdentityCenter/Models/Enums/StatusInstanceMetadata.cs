using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The current status of this Identity Center instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusInstanceMetadata>))]
public sealed class StatusInstanceMetadata : OpenStringEnum<StatusInstanceMetadata>
{
    private StatusInstanceMetadata(string value) : base(value)
    {
    }

    public static readonly StatusInstanceMetadata CreateInProgress = new("CREATE_IN_PROGRESS");

    public static readonly StatusInstanceMetadata CreateFailed = new("CREATE_FAILED");

    public static readonly StatusInstanceMetadata DeleteInProgress = new("DELETE_IN_PROGRESS");

    public static readonly StatusInstanceMetadata Active = new("ACTIVE");

    public TResult Match<TResult>(Func<TResult> onCreateInProgress,
        Func<TResult> onCreateFailed,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onActive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == Active => onActive(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateInProgress,
        Action onCreateFailed,
        Action onDeleteInProgress,
        Action onActive,
        Action<string> otherwise)
    {
        if (this == CreateInProgress) onCreateInProgress();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == Active) onActive();
        else otherwise(Value);
    }
}
