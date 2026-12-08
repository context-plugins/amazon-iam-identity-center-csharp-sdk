using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSsoIdentityStore;

/// <summary>
/// The inputs of the GetGroupId operation.
/// </summary>
public sealed record GetGroupIdOperationRequest
{
    public required XAmzTargetGetGroupId XAmzTarget { get; init; }
}
