using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;
using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Models;

public record ApplicationAssignmentForPrincipal
{
    /// <summary>
    /// The ARN of the application to which the specified principal is assigned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationArn")]
    public string? ApplicationArn { get; init; }

    /// <summary>
    /// The unique identifier of the principal assigned to the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrincipalId")]
    public string? PrincipalId { get; init; }

    /// <summary>
    /// The type of the principal assigned to the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrincipalType")]
    public PrincipalType? PrincipalType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
