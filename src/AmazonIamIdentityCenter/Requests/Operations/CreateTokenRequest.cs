using AmazonIamIdentityCenter.Models;

namespace AmazonIamIdentityCenter.Requests.Operations;

/// <summary>
/// The inputs of the CreateToken operation.
/// </summary>
public sealed record CreateTokenRequest
{
    public TokenRequest? Body { get; init; }
}
