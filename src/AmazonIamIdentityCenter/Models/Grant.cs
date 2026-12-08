using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Extensions;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record Grant
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthorizationCode")]
    public AuthorizationCodeGrant? AuthorizationCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JwtBearer")]
    public JwtBearerGrant? JwtBearer { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RefreshToken")]
    public IReadOnlyDictionary<string, JsonElement>? RefreshToken
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TokenExchange")]
    public IReadOnlyDictionary<string, JsonElement>? TokenExchange
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Grant? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AuthorizationCode.ValueEquals(other.AuthorizationCode)
            && JwtBearer.ValueEquals(other.JwtBearer)
            && RefreshToken.ValueEquals(other.RefreshToken)
            && TokenExchange.ValueEquals(other.TokenExchange)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AuthorizationCode);
        hash.AddValue(JwtBearer);
        hash.AddValue(RefreshToken);
        hash.AddValue(TokenExchange);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
