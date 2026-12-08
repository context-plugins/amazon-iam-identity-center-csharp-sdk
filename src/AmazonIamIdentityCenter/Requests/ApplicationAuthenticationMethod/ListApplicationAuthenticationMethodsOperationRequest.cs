using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationAuthenticationMethod;

/// <summary>
/// The inputs of the ListApplicationAuthenticationMethods operation.
/// </summary>
public sealed record ListApplicationAuthenticationMethodsOperationRequest
{
    public required XAmzTargetListApplicationAuthenticationMethods XAmzTarget { get; init; }
}
