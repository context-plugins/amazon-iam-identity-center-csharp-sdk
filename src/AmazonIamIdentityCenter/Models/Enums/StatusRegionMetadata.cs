using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The current status of the Region. Valid values are ACTIVE (Region is operational), ADDING (Region extension workflow is in progress), or REMOVING (Region removal workflow is in progress).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusRegionMetadata>))]
public sealed class StatusRegionMetadata : OpenStringEnum<StatusRegionMetadata>
{
    private StatusRegionMetadata(string value) : base(value)
    {
    }

    public static readonly StatusRegionMetadata Active = new("ACTIVE");

    public static readonly StatusRegionMetadata Adding = new("ADDING");

    public static readonly StatusRegionMetadata Removing = new("REMOVING");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onAdding,
        Func<TResult> onRemoving,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Adding => onAdding(),
            _ when this == Removing => onRemoving(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onAdding, Action onRemoving, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Adding) onAdding();
        else if (this == Removing) onRemoving();
        else otherwise(Value);
    }
}
