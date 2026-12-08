using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.Instance;

/// <summary>
/// The inputs of the CreateInstance operation.
/// </summary>
public sealed record CreateInstanceOperationRequest
{
    public required XAmzTargetAwsSingleSignOnInstanceApi XAmzTarget { get; init; }
}
