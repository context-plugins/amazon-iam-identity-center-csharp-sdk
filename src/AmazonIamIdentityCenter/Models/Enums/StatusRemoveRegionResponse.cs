using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The status of the Region after the remove operation. The status is REMOVING when the asynchronous workflow is in progress. The Region record is deleted when the workflow completes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusRemoveRegionResponse>))]
public sealed class StatusRemoveRegionResponse : OpenStringEnum<StatusRemoveRegionResponse>
{
    private StatusRemoveRegionResponse(string value) : base(value)
    {
    }

    public static readonly StatusRemoveRegionResponse Active = new("ACTIVE");

    public static readonly StatusRemoveRegionResponse Adding = new("ADDING");

    public static readonly StatusRemoveRegionResponse Removing = new("REMOVING");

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
