using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record DetachCustomerManagedPolicyReferenceFromPermissionSetRequest
{
    /// <summary>
    /// The ARN of the IAM Identity Center instance under which the operation will be executed.
    /// </summary>
    [JsonPropertyName("InstanceArn")]
    public required string InstanceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the PermissionSet.
    /// </summary>
    [JsonPropertyName("PermissionSetArn")]
    public required string PermissionSetArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("CustomerManagedPolicyReference")]
    public required CustomerManagedPolicyReference CustomerManagedPolicyReference
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
