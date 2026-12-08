using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.IdentityStoreApi;

/// <summary>
/// The inputs of the ListIdentityStores operation.
/// </summary>
public sealed record ListIdentityStoresOperationRequest
{
    public required XAmzTargetListIdentityStores XAmzTarget { get; init; }
}
