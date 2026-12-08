using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The status of the attribute configuration process.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDescribeInstanceAccessControlAttributeConfigurationResponse>))]
public sealed class StatusDescribeInstanceAccessControlAttributeConfigurationResponse : OpenStringEnum<StatusDescribeInstanceAccessControlAttributeConfigurationResponse>
{
    private StatusDescribeInstanceAccessControlAttributeConfigurationResponse(string value) : base(value)
    {
    }

    public static readonly StatusDescribeInstanceAccessControlAttributeConfigurationResponse Enabled = new("ENABLED");

    public static readonly StatusDescribeInstanceAccessControlAttributeConfigurationResponse CreationInProgress = new(
        "CREATION_IN_PROGRESS");

    public static readonly StatusDescribeInstanceAccessControlAttributeConfigurationResponse CreationFailed = new(
        "CREATION_FAILED");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onCreationInProgress,
        Func<TResult> onCreationFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == CreationInProgress => onCreationInProgress(),
            _ when this == CreationFailed => onCreationFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onCreationInProgress, Action onCreationFailed, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == CreationInProgress) onCreationInProgress();
        else if (this == CreationFailed) onCreationFailed();
        else otherwise(Value);
    }
}
