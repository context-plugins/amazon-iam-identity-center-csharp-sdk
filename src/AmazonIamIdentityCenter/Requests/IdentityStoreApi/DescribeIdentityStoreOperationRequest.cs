using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.IdentityStoreApi;

/// <summary>
/// The inputs of the DescribeIdentityStore operation.
/// </summary>
public sealed record DescribeIdentityStoreOperationRequest
{
    public required XAmzTargetAwsSingleSignOnIdentityStoreApi XAmzTarget { get; init; }
}
