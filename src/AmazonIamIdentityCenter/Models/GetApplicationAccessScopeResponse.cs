using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Extensions;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record GetApplicationAccessScopeResponse
{
    /// <summary>
    /// The name of the access scope that can be used with the authorized targets.
    /// </summary>
    [JsonPropertyName("Scope")]
    public required string Scope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of authorized targets associated with this access scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthorizedTargets")]
    public IReadOnlyList<string>? AuthorizedTargets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetApplicationAccessScopeResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Scope.ValueEquals(other.Scope)
            && AuthorizedTargets.ValueEquals(other.AuthorizedTargets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Scope);
        hash.AddValue(AuthorizedTargets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
