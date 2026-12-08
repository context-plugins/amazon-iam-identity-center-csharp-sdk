using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationApi;

/// <summary>
/// The inputs of the CreateApplication operation.
/// </summary>
public sealed record CreateApplicationOperationRequest
{
    public required XAmzTargetAwsSingleSignOnApplicationApi XAmzTarget { get; init; }
}
