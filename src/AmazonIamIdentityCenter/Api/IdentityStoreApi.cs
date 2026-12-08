using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonIamIdentityCenter.Core;
using AmazonIamIdentityCenter.Core.Exceptions;
using AmazonIamIdentityCenter.Core.Models;
using AmazonIamIdentityCenter.Core.Request;
using AmazonIamIdentityCenter.Core.Response;
using AmazonIamIdentityCenter.Errors;
using AmazonIamIdentityCenter.Requests.IdentityStoreApi;

namespace AmazonIamIdentityCenter.Api;

public sealed class IdentityStoreApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal IdentityStoreApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Identity Store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeIdentityStoreError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves details about the specified identity store, including its Amazon Resource Name (ARN) and network configuration.
    /// </remarks>
    public Task DescribeIdentityStore(DescribeIdentityStoreOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsSingleSignOnAwsSsoIdentityStoreApi("/#DescribeIdentityStore"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DescribeIdentityStoreError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Identity Stores
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListIdentityStoresError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the identity stores that you have access to. This operation returns only the identity store ID and Amazon Resource Name (ARN) of each identity store. To obtain additional information about an identity store, call DescribeIdentityStore. This operation returns results in paginated form. Use the NextToken parameter to retrieve additional pages of results.
    /// </remarks>
    public Task ListIdentityStores(ListIdentityStoresOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsSingleSignOnAwsSsoIdentityStoreApi("/#ListIdentityStores"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            ListIdentityStoresError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Identity Store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateIdentityStoreError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the configuration of the specified identity store, including its network configuration.
    /// </remarks>
    public Task UpdateIdentityStore(UpdateIdentityStoreOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsSingleSignOnAwsSsoIdentityStoreApi("/#UpdateIdentityStore"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            UpdateIdentityStoreError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
