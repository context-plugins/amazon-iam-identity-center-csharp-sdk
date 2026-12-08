using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the UpdateInstanceAccessControlAttributeConfiguration operation.
/// </summary>
public sealed record UpdateInstanceAccessControlAttributeConfigurationOperationRequest
{
    public required XAmzTargetUpdateInstanceAccessControlAttributeConfiguration XAmzTarget { get; init; }
}
