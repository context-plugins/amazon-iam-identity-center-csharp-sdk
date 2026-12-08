using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSsoIdentityStore;

/// <summary>
/// The inputs of the ListUsers operation.
/// </summary>
public sealed record ListUsersOperationRequest
{
    public required XAmzTargetListUsers XAmzTarget { get; init; }
}
