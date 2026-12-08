using System.Net.Http;

namespace AmazonIamIdentityCenter.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
