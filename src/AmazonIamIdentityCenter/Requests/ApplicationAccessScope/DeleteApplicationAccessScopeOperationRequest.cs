using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationAccessScope;

/// <summary>
/// The inputs of the DeleteApplicationAccessScope operation.
/// </summary>
public sealed record DeleteApplicationAccessScopeOperationRequest
{
    public required XAmzTargetDeleteApplicationAccessScope XAmzTarget { get; init; }
}
