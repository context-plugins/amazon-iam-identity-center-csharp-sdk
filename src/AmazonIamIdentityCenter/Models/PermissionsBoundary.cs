using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record PermissionsBoundary
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerManagedPolicyReference")]
    public CustomerManagedPolicyReference? CustomerManagedPolicyReference { get; init; }

    /// <summary>
    /// The Amazon Web Services managed policy ARN that you want to attach to a permission set as a permissions boundary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedPolicyArn")]
    public string? ManagedPolicyArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
