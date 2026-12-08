using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record DescribePermissionSetProvisioningStatusRequest
{
    /// <summary>
    /// The ARN of the IAM Identity Center instance under which the operation will be executed. For more information about ARNs, see Amazon Resource Names (ARNs) and Amazon Web Services Service Namespaces in the Amazon Web Services General Reference.
    /// </summary>
    [JsonPropertyName("InstanceArn")]
    public required string InstanceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier that is provided by the ProvisionPermissionSet call to retrieve the current status of the provisioning workflow.
    /// </summary>
    [JsonPropertyName("ProvisionPermissionSetRequestId")]
    public required string ProvisionPermissionSetRequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
