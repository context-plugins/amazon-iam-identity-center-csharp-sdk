using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Extensions;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record PutApplicationAccessScopeRequest
{
    /// <summary>
    /// Specifies the name of the access scope to be associated with the specified targets.
    /// </summary>
    [JsonPropertyName("Scope")]
    public required string Scope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies an array list of ARNs that represent the authorized targets for this access scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthorizedTargets")]
    public IReadOnlyList<string>? AuthorizedTargets { get; init; }

    /// <summary>
    /// Specifies the ARN of the application with the access scope with the targets to add or update.
    /// </summary>
    [JsonPropertyName("ApplicationArn")]
    public required string ApplicationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutApplicationAccessScopeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Scope.ValueEquals(other.Scope)
            && AuthorizedTargets.ValueEquals(other.AuthorizedTargets)
            && ApplicationArn.ValueEquals(other.ApplicationArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Scope);
        hash.AddValue(AuthorizedTargets);
        hash.AddValue(ApplicationArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
