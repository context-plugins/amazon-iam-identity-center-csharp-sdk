using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the ListInstances operation.
/// </summary>
public sealed record ListInstancesOperationRequest
{
    public required XAmzTargetListInstances XAmzTarget { get; init; }
}
