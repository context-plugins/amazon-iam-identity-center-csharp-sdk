using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationAccessScope;

/// <summary>
/// The inputs of the ListApplicationAccessScopes operation.
/// </summary>
public sealed record ListApplicationAccessScopesOperationRequest
{
    public required XAmzTargetListApplicationAccessScopes XAmzTarget { get; init; }
}
