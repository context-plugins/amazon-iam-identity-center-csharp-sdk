using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record TrustedTokenIssuerUpdateConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OidcJwtConfiguration")]
    public OidcJwtUpdateConfiguration? OidcJwtConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
