namespace AmazonIamIdentityCenter.Requests.Operations;

/// <summary>
/// The inputs of the ListAccounts operation.
/// </summary>
public sealed record ListAccountsRequest
{
    /// <summary>
    /// (Optional) When requesting subsequent pages, this is the page token from the previous response output.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// This is the number of items clients can request per page.
    /// </summary>
    public int? MaxResult { get; init; }

    /// <summary>
    /// The token issued by the CreateToken API call. For more information, see CreateToken in the IAM Identity Center OIDC API Reference Guide.
    /// </summary>
    public required string XAmzSsoBearerToken { get; init; }
}
