using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// Specifies which Amazon Web Services Regions to list IAM Identity Center instances from. Valid values: CURRENT_REGION - Lists only the instances in the Region that you call this API from. ALL_REGIONS - Lists the instances that the caller owns or that are shared with the caller across all Regions. If you don't specify a value, the default is CURRENT_REGION.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RegionScope>))]
public sealed class RegionScope : OpenStringEnum<RegionScope>
{
    private RegionScope(string value) : base(value)
    {
    }

    public static readonly RegionScope CurrentRegion = new("CURRENT_REGION");

    public static readonly RegionScope AllRegions = new("ALL_REGIONS");

    public TResult Match<TResult>(Func<TResult> onCurrentRegion,
        Func<TResult> onAllRegions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CurrentRegion => onCurrentRegion(),
            _ when this == AllRegions => onAllRegions(),
            _ => otherwise(Value)
        };

    public void Match(Action onCurrentRegion, Action onAllRegions, Action<string> otherwise)
    {
        if (this == CurrentRegion) onCurrentRegion();
        else if (this == AllRegions) onAllRegions();
        else otherwise(Value);
    }
}
