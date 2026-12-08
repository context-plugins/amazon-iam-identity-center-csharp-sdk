using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Extensions;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record ClientRegisterRequest
{
    /// <summary>
    /// The friendly name of the client.
    /// </summary>
    [JsonPropertyName("clientName")]
    public required string ClientName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of client. The service supports only public as a client type. Anything other than public will be rejected by the service.
    /// </summary>
    [JsonPropertyName("clientType")]
    public required string ClientType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of scopes that are defined by the client. Upon authorization, this list is used to restrict permissions when granting an access token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scopes")]
    public IReadOnlyList<string>? Scopes { get; init; }

    /// <summary>
    /// The list of redirect URI that are defined by the client. At completion of authorization, this list is used to restrict what locations the user agent can be redirected back to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redirectUris")]
    public IReadOnlyList<string>? RedirectUris { get; init; }

    /// <summary>
    /// The list of OAuth 2.0 grant types that are defined by the client. This list is used to restrict the token granting flows available to the client. Supports the following OAuth 2.0 grant types: Authorization Code, Device Code, and Refresh Token. * Authorization Code - authorization_code * Device Code - urn:ietf:params:oauth:grant-type:device_code * Refresh Token - refresh_token
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("grantTypes")]
    public IReadOnlyList<string>? GrantTypes { get; init; }

    /// <summary>
    /// The IAM Identity Center Issuer URL associated with an instance of IAM Identity Center. This value is needed for user access to resources through the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuerUrl")]
    public string? IssuerUrl { get; init; }

    /// <summary>
    /// This IAM Identity Center application ARN is used to define administrator-managed configuration for public client access to resources. At authorization, the scopes, grants, and redirect URI available to this client will be restricted by this application resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entitledApplicationArn")]
    public string? EntitledApplicationArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClientRegisterRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientName.ValueEquals(other.ClientName)
            && ClientType.ValueEquals(other.ClientType)
            && Scopes.ValueEquals(other.Scopes)
            && RedirectUris.ValueEquals(other.RedirectUris)
            && GrantTypes.ValueEquals(other.GrantTypes)
            && IssuerUrl.ValueEquals(other.IssuerUrl)
            && EntitledApplicationArn.ValueEquals(other.EntitledApplicationArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientName);
        hash.AddValue(ClientType);
        hash.AddValue(Scopes);
        hash.AddValue(RedirectUris);
        hash.AddValue(GrantTypes);
        hash.AddValue(IssuerUrl);
        hash.AddValue(EntitledApplicationArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
