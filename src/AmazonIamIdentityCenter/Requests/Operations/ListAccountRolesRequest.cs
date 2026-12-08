namespace AmazonIamIdentityCenter.Requests.Operations;

/// <summary>
/// The inputs of the ListAccountRoles operation.
/// </summary>
public sealed record ListAccountRolesRequest
{
    /// <summary>
    /// The identifier for the AWS account that is assigned to the user.
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The page token from the previous response output when you request subsequent pages.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The number of items that clients can request per page.
    /// </summary>
    public int? MaxResult { get; init; }

    /// <summary>
    /// The token issued by the CreateToken API call. For more information, see CreateToken in the IAM Identity Center OIDC API Reference Guide.
    /// </summary>
    public required string XAmzSsoBearerToken { get; init; }
}
