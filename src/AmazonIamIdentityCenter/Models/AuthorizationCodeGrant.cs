using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Extensions;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record AuthorizationCodeGrant
{
    /// <summary>
    /// A list of URIs that are valid locations to redirect a user's browser after the user is authorized. RedirectUris is required when the grant type is authorization_code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedirectUris")]
    public IReadOnlyList<string>? RedirectUris { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuthorizationCodeGrant? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RedirectUris.ValueEquals(other.RedirectUris)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RedirectUris);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
