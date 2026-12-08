using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record DeleteTrustedTokenIssuerRequest
{
    /// <summary>
    /// Specifies the ARN of the trusted token issuer configuration to delete.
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
