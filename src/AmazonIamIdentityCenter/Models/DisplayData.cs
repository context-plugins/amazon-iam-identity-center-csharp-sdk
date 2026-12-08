using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record DisplayData
{
    /// <summary>
    /// The name of the application provider that appears in the portal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// A URL that points to an icon that represents the application provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IconUrl")]
    public string? IconUrl { get; init; }

    /// <summary>
    /// The description of the application provider that appears in the portal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
