using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record DescribeTrustedTokenIssuerRequest
{
    /// <summary>
    /// Specifies the ARN of the trusted token issuer configuration that you want details about.
    /// </summary>
    [JsonPropertyName("TrustedTokenIssuerArn")]
    public required string TrustedTokenIssuerArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
