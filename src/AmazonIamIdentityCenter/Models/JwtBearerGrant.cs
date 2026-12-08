using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Extensions;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record JwtBearerGrant
{
    /// <summary>
    /// A list of allowed token issuers trusted by the Identity Center instances for this application. AuthorizedTokenIssuers is required when the grant type is JwtBearerGrant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthorizedTokenIssuers")]
    public IReadOnlyList<AuthorizedTokenIssuer>? AuthorizedTokenIssuers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JwtBearerGrant? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AuthorizedTokenIssuers.ValueEquals(other.AuthorizedTokenIssuers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AuthorizedTokenIssuers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
