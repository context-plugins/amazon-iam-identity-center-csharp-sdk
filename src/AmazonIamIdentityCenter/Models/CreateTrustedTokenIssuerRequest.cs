using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Extensions;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record CreateTrustedTokenIssuerRequest
{
    /// <summary>
    /// Specifies the ARN of the instance of IAM Identity Center to contain the new trusted token issuer configuration.
    /// </summary>
    [JsonPropertyName("InstanceArn")]
    public required string InstanceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the name of the new trusted token issuer configuration.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the type of the new trusted token issuer.
    /// </summary>
    [JsonPropertyName("TrustedTokenIssuerType")]
    public string TrustedTokenIssuerType { get; } = "OIDC_JWT";

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("TrustedTokenIssuerConfiguration")]
    public required TrustedTokenIssuerConfiguration TrustedTokenIssuerConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies a unique, case-sensitive ID that you provide to ensure the idempotency of the request. This lets you safely retry the request without accidentally performing the same operation a second time. Passing the same value to a later call to an operation requires that you also pass the same value for all other parameters. We recommend that you use a UUID type of value.. If you don't provide this value, then Amazon Web Services generates a random one for you. If you retry the operation with the same ClientToken, but with different parameters, the retry fails with an IdempotentParameterMismatc
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// Specifies tags to be attached to the new trusted token issuer configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateTrustedTokenIssuerRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceArn.ValueEquals(other.InstanceArn)
            && Name.ValueEquals(other.Name)
            && TrustedTokenIssuerType.ValueEquals(other.TrustedTokenIssuerType)
            && TrustedTokenIssuerConfiguration.ValueEquals(other.TrustedTokenIssuerConfiguration)
            && ClientToken.ValueEquals(other.ClientToken)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceArn);
        hash.AddValue(Name);
        hash.AddValue(TrustedTokenIssuerType);
        hash.AddValue(TrustedTokenIssuerConfiguration);
        hash.AddValue(ClientToken);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
