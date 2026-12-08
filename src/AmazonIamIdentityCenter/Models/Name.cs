using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record Name
{
    /// <summary>
    /// A string containing a formatted version of the name for display.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Formatted")]
    public string? Formatted { get; init; }

    /// <summary>
    /// The family name of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FamilyName")]
    public string? FamilyName { get; init; }

    /// <summary>
    /// The given name of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GivenName")]
    public string? GivenName { get; init; }

    /// <summary>
    /// The middle name of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MiddleName")]
    public string? MiddleName { get; init; }

    /// <summary>
    /// The honorific prefix of the user. For example, "Dr."
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HonorificPrefix")]
    public string? HonorificPrefix { get; init; }

    /// <summary>
    /// The honorific suffix of the user. For example, "M.D."
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HonorificSuffix")]
    public string? HonorificSuffix { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
