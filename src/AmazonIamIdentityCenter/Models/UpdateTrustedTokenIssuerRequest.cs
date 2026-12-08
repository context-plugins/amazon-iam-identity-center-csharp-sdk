using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record UpdateTrustedTokenIssuerRequest
{
    /// <summary>
    /// Specifies the ARN of the trusted token issuer configuration that you want to update.
    /// </summary>
    [JsonPropertyName("TrustedTokenIssuerArn")]
    public required string TrustedTokenIssuerArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the updated name to be applied to the trusted token issuer configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrustedTokenIssuerConfiguration")]
    public TrustedTokenIssuerUpdateConfiguration? TrustedTokenIssuerConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
