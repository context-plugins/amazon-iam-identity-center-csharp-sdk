using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationApi;

/// <summary>
/// The inputs of the ListApplications operation.
/// </summary>
public sealed record ListApplicationsOperationRequest
{
    public required XAmzTargetListApplications XAmzTarget { get; init; }
}
