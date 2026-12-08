namespace AmazonIamIdentityCenter.Requests.Operations;

/// <summary>
/// The inputs of the Logout operation.
/// </summary>
public sealed record LogoutRequest
{
    /// <summary>
    /// The token issued by the CreateToken API call. For more information, see CreateToken in the IAM Identity Center OIDC API Reference Guide.
    /// </summary>
    public required string XAmzSsoBearerToken { get; init; }
}
