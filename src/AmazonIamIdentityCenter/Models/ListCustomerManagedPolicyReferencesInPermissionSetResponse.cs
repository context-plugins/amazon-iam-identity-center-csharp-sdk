using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Extensions;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record ListCustomerManagedPolicyReferencesInPermissionSetResponse
{
    /// <summary>
    /// Specifies the names and paths of the customer managed policies that you have attached to your permission set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerManagedPolicyReferences")]
    public IReadOnlyList<CustomerManagedPolicyReference>? CustomerManagedPolicyReferences { get; init; }

    /// <summary>
    /// The pagination token for the list API. Initially the value is null. Use the output of previous API calls to make subsequent calls.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListCustomerManagedPolicyReferencesInPermissionSetResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CustomerManagedPolicyReferences.ValueEquals(other.CustomerManagedPolicyReferences)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CustomerManagedPolicyReferences);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
