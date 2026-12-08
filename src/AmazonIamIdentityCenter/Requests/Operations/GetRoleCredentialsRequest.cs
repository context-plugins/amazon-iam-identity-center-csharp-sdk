namespace AmazonIamIdentityCenter.Requests.Operations;

/// <summary>
/// The inputs of the GetRoleCredentials operation.
/// </summary>
public sealed record GetRoleCredentialsRequest
{
    /// <summary>
    /// The friendly name of the role that is assigned to the user.
    /// </summary>
    public required string RoleName { get; init; }

    /// <summary>
    /// The identifier for the AWS account that is assigned to the user.
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The token issued by the CreateToken API call. For more information, see CreateToken in the IAM Identity Center OIDC API Reference Guide.
    /// </summary>
    public required string XAmzSsoBearerToken { get; init; }
}
