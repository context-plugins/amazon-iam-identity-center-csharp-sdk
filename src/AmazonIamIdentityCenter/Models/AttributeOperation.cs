using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Extensions;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record AttributeOperation
{
    /// <summary>
    /// A string representation of the path to a given attribute or sub-attribute. Supports JMESPath.
    /// </summary>
    [JsonPropertyName("AttributePath")]
    public required string AttributePath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value of the attribute. This is a Document type. This type is not supported by Java V1, Go V1, and older versions of the CLI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeValue")]
    public IReadOnlyDictionary<string, JsonElement>? AttributeValue
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttributeOperation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AttributePath.ValueEquals(other.AttributePath)
            && AttributeValue.ValueEquals(other.AttributeValue)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AttributePath);
        hash.AddValue(AttributeValue);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
