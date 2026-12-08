using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Extensions;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record InstanceAccessControlAttributeConfiguration
{
    /// <summary>
    /// Lists the attributes that are configured for ABAC in the specified IAM Identity Center instance.
    /// </summary>
    [JsonPropertyName("AccessControlAttributes")]
    public required IReadOnlyList<AccessControlAttribute> AccessControlAttributes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceAccessControlAttributeConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccessControlAttributes.ValueEquals(other.AccessControlAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccessControlAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
