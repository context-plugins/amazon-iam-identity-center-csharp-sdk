using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;
using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Models;

public record DeleteApplicationAssignmentRequest
{
    /// <summary>
    /// Specifies the ARN of the application.
    /// </summary>
    [JsonPropertyName("ApplicationArn")]
    public required string ApplicationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An identifier for an object in IAM Identity Center, such as a user or group. PrincipalIds are GUIDs (For example, f81d4fae-7dec-11d0-a765-00a0c91e6bf6). For more information about PrincipalIds in IAM Identity Center, see the IAM Identity Center Identity Store API Reference.
    /// </summary>
    [JsonPropertyName("PrincipalId")]
    public required string PrincipalId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The entity type for which the assignment will be deleted.
    /// </summary>
    [JsonPropertyName("PrincipalType")]
    public required PrincipalTypeDeleteApplicationAssignmentRequest PrincipalType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
