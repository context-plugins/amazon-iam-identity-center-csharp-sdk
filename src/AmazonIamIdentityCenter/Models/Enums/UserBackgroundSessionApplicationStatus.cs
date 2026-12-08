using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The status of user background sessions for the application.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UserBackgroundSessionApplicationStatus>))]
public sealed class UserBackgroundSessionApplicationStatus : OpenStringEnum<UserBackgroundSessionApplicationStatus>
{
    private UserBackgroundSessionApplicationStatus(string value) : base(value)
    {
    }

    public static readonly UserBackgroundSessionApplicationStatus Enabled = new("ENABLED");

    public static readonly UserBackgroundSessionApplicationStatus Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
