using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;
using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Models;

public record DescribeTrustedTokenIssuerResponse
{
    /// <summary>
    /// The ARN of the trusted token issuer configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrustedTokenIssuerArn")]
    public string? TrustedTokenIssuerArn { get; init; }

    /// <summary>
    /// The name of the trusted token issuer configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The type of the trusted token issuer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrustedTokenIssuerType")]
    public TrustedTokenIssuerType? TrustedTokenIssuerType { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrustedTokenIssuerConfiguration")]
    public TrustedTokenIssuerConfiguration? TrustedTokenIssuerConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
