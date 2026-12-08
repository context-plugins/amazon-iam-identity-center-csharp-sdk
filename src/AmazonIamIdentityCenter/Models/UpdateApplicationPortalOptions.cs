using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record UpdateApplicationPortalOptions
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SignInOptions")]
    public SignInOptions? SignInOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
