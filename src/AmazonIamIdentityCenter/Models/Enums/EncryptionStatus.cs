using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The current status of encryption configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionStatus>))]
public sealed class EncryptionStatus : OpenStringEnum<EncryptionStatus>
{
    private EncryptionStatus(string value) : base(value)
    {
    }

    public static readonly EncryptionStatus Updating = new("UPDATING");

    public static readonly EncryptionStatus Enabled = new("ENABLED");

    public static readonly EncryptionStatus UpdateFailed = new("UPDATE_FAILED");

    public TResult Match<TResult>(Func<TResult> onUpdating,
        Func<TResult> onEnabled,
        Func<TResult> onUpdateFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Updating => onUpdating(),
            _ when this == Enabled => onEnabled(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onUpdating, Action onEnabled, Action onUpdateFailed, Action<string> otherwise)
    {
        if (this == Updating) onUpdating();
        else if (this == Enabled) onEnabled();
        else if (this == UpdateFailed) onUpdateFailed();
        else otherwise(Value);
    }
}
