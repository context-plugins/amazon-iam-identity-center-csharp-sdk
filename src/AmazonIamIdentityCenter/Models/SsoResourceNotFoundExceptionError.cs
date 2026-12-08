using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;
using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Models;

public record SsoResourceNotFoundExceptionError
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    /// <summary>
    /// The reason for the resource not found exception.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Reason")]
    public ReasonKmsNotFoundException? Reason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
