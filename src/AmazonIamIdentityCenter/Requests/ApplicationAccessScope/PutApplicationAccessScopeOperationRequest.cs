using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationAccessScope;

/// <summary>
/// The inputs of the PutApplicationAccessScope operation.
/// </summary>
public sealed record PutApplicationAccessScopeOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
