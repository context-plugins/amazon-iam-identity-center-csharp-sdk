using System.Net.Http.Headers;

namespace AmazonIamIdentityCenter.Core.Pagination.States;

internal interface IPageState<in TResponse, out TState>
{
    TState? Next(TResponse page, HttpResponseHeaders headers, int itemCount);
}
