using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record GetApplicationGrantResponse
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("Grant")]
    public required Grant Grant
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
