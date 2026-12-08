using AmazonIamIdentityCenter.Core.Models;
using AmazonIamIdentityCenter.Servers;

namespace AmazonIamIdentityCenter;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate DefaultAwsSingleSignOnAwsSsoIdentityStoreApi(string path) =>
        _options.DefaultAwsSingleSignOnAwsSsoIdentityStoreApi.Resolve(_environment, path);
    internal UrlTemplate Tertiary(string path) => _options.Tertiary.Resolve(_environment, path);
    internal UrlTemplate Quaternary(string path) => _options.Quaternary.Resolve(_environment, path);
}
