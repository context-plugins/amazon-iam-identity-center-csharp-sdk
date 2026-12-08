using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// Specifies whether the application is enabled or disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVariantEhrwnr>))]
public sealed class StatusVariantEhrwnr : OpenStringEnum<StatusVariantEhrwnr>
{
    private StatusVariantEhrwnr(string value) : base(value)
    {
    }

    public static readonly StatusVariantEhrwnr Enabled = new("ENABLED");

    public static readonly StatusVariantEhrwnr Disabled = new("DISABLED");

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
