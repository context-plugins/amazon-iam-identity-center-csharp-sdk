using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;
using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Models;

public record TrustedTokenIssuerMetadata
{
    /// <summary>
    /// The ARN of the trusted token issuer configuration in the instance of IAM Identity Center.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrustedTokenIssuerArn")]
    public string? TrustedTokenIssuerArn { get; init; }

    /// <summary>
    /// The name of the trusted token issuer configuration in the instance of IAM Identity Center.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The type of trusted token issuer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrustedTokenIssuerType")]
    public TrustedTokenIssuerTypeTrustedTokenIssuerMetadata? TrustedTokenIssuerType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
