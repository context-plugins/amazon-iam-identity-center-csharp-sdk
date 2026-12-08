using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Extensions;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record IamAuthenticationMethod
{
    /// <summary>
    /// An IAM policy document in JSON.
    /// </summary>
    [JsonPropertyName("ActorPolicy")]
    public required IReadOnlyDictionary<string, JsonElement> ActorPolicy
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IamAuthenticationMethod? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActorPolicy.ValueEquals(other.ActorPolicy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActorPolicy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
