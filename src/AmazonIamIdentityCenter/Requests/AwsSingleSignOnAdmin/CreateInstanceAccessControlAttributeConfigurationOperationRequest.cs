using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the CreateInstanceAccessControlAttributeConfiguration operation.
/// </summary>
public sealed record CreateInstanceAccessControlAttributeConfigurationOperationRequest
{
    public required XAmzTargetCreateInstanceAccessControlAttributeConfiguration XAmzTarget { get; init; }
}
