using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;
using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Models;

public record AuthenticationMethodItem
{
    /// <summary>
    /// The type of authentication that is used by this method.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthenticationMethodType")]
    public AuthenticationMethodType? AuthenticationMethodType { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthenticationMethod")]
    public AuthenticationMethod? AuthenticationMethod { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
