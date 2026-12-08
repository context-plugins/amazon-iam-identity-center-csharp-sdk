using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The status of the Region after the Add operation. The status is ADDING when the asynchronous workflow is in progress and changes to ACTIVE when complete.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsSingleSignOnRegionApi>))]
public sealed class StatusAwsSingleSignOnRegionApi : OpenStringEnum<StatusAwsSingleSignOnRegionApi>
{
    private StatusAwsSingleSignOnRegionApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsSingleSignOnRegionApi Active = new("ACTIVE");

    public static readonly StatusAwsSingleSignOnRegionApi Adding = new("ADDING");

    public static readonly StatusAwsSingleSignOnRegionApi Removing = new("REMOVING");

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
