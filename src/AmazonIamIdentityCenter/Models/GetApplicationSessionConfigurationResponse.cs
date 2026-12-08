using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;
using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Models;

public record GetApplicationSessionConfigurationResponse
{
    /// <summary>
    /// The status of user background sessions for the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserBackgroundSessionApplicationStatus")]
    public UserBackgroundSessionApplicationStatus? UserBackgroundSessionApplicationStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
