using AmazonIamIdentityCenter.Models;

namespace AmazonIamIdentityCenter.Requests.Operations;

/// <summary>
/// The inputs of the RegisterClient operation.
/// </summary>
public sealed record RegisterClientRequest
{
    public ClientRegisterRequest? Body { get; init; }
}
