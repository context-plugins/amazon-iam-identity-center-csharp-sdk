using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record StartDeviceAuthorizationResponse
{
    /// <summary>
    /// The short-lived code that is used by the device when polling for a session token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deviceCode")]
    public string? DeviceCode { get; init; }

    /// <summary>
    /// A one-time user verification code. This is needed to authorize an in-use device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userCode")]
    public string? UserCode { get; init; }

    /// <summary>
    /// The URI of the verification page that takes the userCode to authorize the device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verificationUri")]
    public string? VerificationUri { get; init; }

    /// <summary>
    /// An alternate URL that the client can use to automatically launch a browser. This process skips the manual step in which the user visits the verification page and enters their code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verificationUriComplete")]
    public string? VerificationUriComplete { get; init; }

    /// <summary>
    /// Indicates the number of seconds in which the verification code will become invalid.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiresIn")]
    public int? ExpiresIn { get; init; }

    /// <summary>
    /// Indicates the number of seconds the client must wait between attempts when polling for a session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("interval")]
    public int? Interval { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
