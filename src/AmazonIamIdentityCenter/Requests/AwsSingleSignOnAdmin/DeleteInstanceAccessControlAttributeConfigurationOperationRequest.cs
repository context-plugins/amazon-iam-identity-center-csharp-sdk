using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the DeleteInstanceAccessControlAttributeConfiguration operation.
/// </summary>
public sealed record DeleteInstanceAccessControlAttributeConfigurationOperationRequest
{
    public required XAmzTargetDeleteInstanceAccessControlAttributeConfiguration XAmzTarget { get; init; }
}
