using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record RegisterClientResponse
{
    /// <summary>
    /// The unique identifier string for each client. This client uses this identifier to get authenticated by the service in subsequent calls.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// A secret string generated for the client. The client will use this string to get authenticated by the service in subsequent calls.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientSecret")]
    public string? ClientSecret { get; init; }

    /// <summary>
    /// Indicates the time at which the clientId and clientSecret were issued.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientIdIssuedAt")]
    public int? ClientIdIssuedAt { get; init; }

    /// <summary>
    /// Indicates the time at which the clientId and clientSecret will become invalid.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientSecretExpiresAt")]
    public int? ClientSecretExpiresAt { get; init; }

    /// <summary>
    /// An endpoint that the client can use to request authorization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizationEndpoint")]
    public string? AuthorizationEndpoint { get; init; }

    /// <summary>
    /// An endpoint that the client can use to create tokens.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenEndpoint")]
    public string? TokenEndpoint { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
