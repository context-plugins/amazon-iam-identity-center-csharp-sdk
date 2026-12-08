using AmazonIamIdentityCenter.Models;

namespace AmazonIamIdentityCenter.Requests.Operations;

/// <summary>
/// The inputs of the CreateTokenWithIam operation.
/// </summary>
public sealed record CreateTokenWithIamRequest
{
    public TokenAwsIamTRequest? Body { get; init; }
}
