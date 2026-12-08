using System.Net.Http;
using AmazonIamIdentityCenter.Api;
using AmazonIamIdentityCenter.Core;
using AmazonIamIdentityCenter.Core.Configuration;
using AmazonIamIdentityCenter.Core.Logging;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Single Sign-On. 4 operation(s).
/// </summary>
public sealed class AmazonIamIdentityCenterClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonIamIdentityCenterClient(HttpClient httpClient, AmazonIamIdentityCenterClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonIamIdentityCenterClient/2019-06-10 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2019-06-10"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_IAM_IDENTITY_CENTER_LOG"),
            "AmazonIamIdentityCenterClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public ApplicationApi ApplicationApi => field ??= new ApplicationApi(_rawClient, _server, _auth);

    public ApplicationAccessScope ApplicationAccessScope =>
        field ??= new ApplicationAccessScope(_rawClient, _server, _auth);

    public ApplicationAssignmentApi ApplicationAssignmentApi =>
        field ??= new ApplicationAssignmentApi(_rawClient, _server, _auth);

    public ApplicationAuthenticationMethod ApplicationAuthenticationMethod =>
        field ??= new ApplicationAuthenticationMethod(_rawClient, _server, _auth);

    public ApplicationGrant ApplicationGrant => field ??= new ApplicationGrant(_rawClient, _server, _auth);

    public AwsSingleSignOnAdmin AwsSingleSignOnAdmin => field ??= new AwsSingleSignOnAdmin(_rawClient, _server, _auth);

    public AwsSsoIdentityStore AwsSsoIdentityStore => field ??= new AwsSsoIdentityStore(_rawClient, _server, _auth);

    public IdentityStoreApi IdentityStoreApi => field ??= new IdentityStoreApi(_rawClient, _server, _auth);

    public Instance Instance => field ??= new Instance(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Region Region => field ??= new Region(_rawClient, _server, _auth);

    public TrustedTokenIssuer TrustedTokenIssuer => field ??= new TrustedTokenIssuer(_rawClient, _server, _auth);
}
