using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSsoIdentityStore;

/// <summary>
/// The inputs of the CreateUser operation.
/// </summary>
public sealed record CreateUserOperationRequest
{
    public required XAmzTargetCreateUser XAmzTarget { get; init; }
}
