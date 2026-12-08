using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationAccessScope;

/// <summary>
/// The inputs of the GetApplicationAccessScope operation.
/// </summary>
public sealed record GetApplicationAccessScopeOperationRequest
{
    public required XAmzTargetGetApplicationAccessScope XAmzTarget { get; init; }
}
