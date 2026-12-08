using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record OidcJwtConfiguration
{
    /// <summary>
    /// The URL that IAM Identity Center uses for OpenID Discovery. OpenID Discovery is used to obtain the information required to verify the tokens that the trusted token issuer generates.
    /// </summary>
    [JsonPropertyName("IssuerUrl")]
    public required string IssuerUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The path of the source attribute in the JWT from the trusted token issuer. The attribute mapped by this JMESPath expression is compared against the attribute mapped by IdentityStoreAttributePath when a trusted token issuer token is exchanged for an IAM Identity Center token.
    /// </summary>
    [JsonPropertyName("ClaimAttributePath")]
    public required string ClaimAttributePath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The path of the destination attribute in a JWT from IAM Identity Center. The attribute mapped by this JMESPath expression is compared against the attribute mapped by ClaimAttributePath when a trusted token issuer token is exchanged for an IAM Identity Center token.
    /// </summary>
    [JsonPropertyName("IdentityStoreAttributePath")]
    public required string IdentityStoreAttributePath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The method that the trusted token issuer can use to retrieve the JSON Web Key Set used to verify a JWT.
    /// </summary>
    [JsonPropertyName("JwksRetrievalOption")]
    public string JwksRetrievalOption { get; } = "OPEN_ID_DISCOVERY";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
