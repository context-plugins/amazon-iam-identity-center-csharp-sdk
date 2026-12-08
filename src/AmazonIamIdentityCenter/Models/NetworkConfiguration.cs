using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Extensions;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record NetworkConfiguration
{
    /// <summary>
    /// Specifies whether the identity store can be accessed only through a virtual private cloud (VPC) endpoint. When set to true, requests must originate from a VPC endpoint. This value must be set to either true or false when you provide NetworkConfiguration in a request.
    /// </summary>
    [JsonPropertyName("VpceAccessRequired")]
    public required bool VpceAccessRequired { get; init; }

    /// <summary>
    /// A list of virtual private cloud (VPC) ARNs that are allowed to access the identity store API operations. A request is denied unless it originates from a VPC in this list, or from an IP address in ApiAllowSourceIps if you specified one. If you don't specify a value, access isn't restricted to specific VPCs, but the VPC endpoint requirement set by VpceAccessRequired still applies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiRestrictSourceVpcs")]
    public IReadOnlyList<string>? ApiRestrictSourceVpcs { get; init; }

    /// <summary>
    /// A list of IP address CIDR ranges that are allowed to access the identity store API operations. A request from an IP address in this list bypasses the identity store's other API network controls: it's permitted even if it doesn't come through a VPC endpoint required by VpceAccessRequired, and even if it doesn't originate from a VPC in ApiRestrictSourceVpcs. If you don't specify a value, no such IP address exception applies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiAllowSourceIps")]
    public IReadOnlyList<string>? ApiAllowSourceIps { get; init; }

    /// <summary>
    /// A list of IP address CIDR ranges that are allowed to access the identity store through the System for Cross-domain Identity Management (SCIM) protocol. Requests from IP addresses outside these ranges are denied. If you don't specify a value, SCIM requests remain subject to the identity store's other network controls, such as the VPC endpoint requirement set by VpceAccessRequired. For example, to allow SCIM traffic from the public internet while still requiring the identity store API operations to be accessed through a VPC endpoint, set VpceAccessRequired to true and set this value to 0.0.0.0/0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScimAllowSourceIps")]
    public IReadOnlyList<string>? ScimAllowSourceIps { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpceAccessRequired.ValueEquals(other.VpceAccessRequired)
            && ApiRestrictSourceVpcs.ValueEquals(other.ApiRestrictSourceVpcs)
            && ApiAllowSourceIps.ValueEquals(other.ApiAllowSourceIps)
            && ScimAllowSourceIps.ValueEquals(other.ScimAllowSourceIps)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpceAccessRequired);
        hash.AddValue(ApiRestrictSourceVpcs);
        hash.AddValue(ApiAllowSourceIps);
        hash.AddValue(ScimAllowSourceIps);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
