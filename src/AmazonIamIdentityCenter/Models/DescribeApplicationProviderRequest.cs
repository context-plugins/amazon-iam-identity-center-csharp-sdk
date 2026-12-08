using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record DescribeApplicationProviderRequest
{
    /// <summary>
    /// Specifies the ARN of the application provider for which you want details.
    /// </summary>
    [JsonPropertyName("ApplicationProviderArn")]
    public required string ApplicationProviderArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
