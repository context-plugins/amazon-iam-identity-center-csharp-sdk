using AmazonIamIdentityCenter.Servers;

namespace AmazonIamIdentityCenter;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAwsSingleSignOnAwsSsoIdentityStoreApiOptions DefaultAwsSingleSignOnAwsSsoIdentityStoreApi { get; set; } = new();
    public TertiaryOptions Tertiary { get; set; } = new();
    public QuaternaryOptions Quaternary { get; set; } = new();
}
