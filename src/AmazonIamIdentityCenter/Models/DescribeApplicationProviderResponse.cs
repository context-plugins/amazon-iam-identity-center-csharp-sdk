using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;
using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Models;

public record DescribeApplicationProviderResponse
{
    /// <summary>
    /// The ARN of the application provider.
    /// </summary>
    [JsonPropertyName("ApplicationProviderArn")]
    public required string ApplicationProviderArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The protocol used to federate to the application provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FederationProtocol")]
    public FederationProtocolDescribeApplicationProviderResponse? FederationProtocol { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayData")]
    public DisplayData? DisplayData { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceServerConfig")]
    public ResourceServerConfig? ResourceServerConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
