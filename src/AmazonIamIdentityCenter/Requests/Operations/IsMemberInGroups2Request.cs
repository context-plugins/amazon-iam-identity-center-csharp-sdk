using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.Operations;

/// <summary>
/// The inputs of the IsMemberInGroups2 operation.
/// </summary>
public sealed record IsMemberInGroups2Request
{
    public required XAmzTargetIsMemberInGroups XAmzTarget { get; init; }
}
