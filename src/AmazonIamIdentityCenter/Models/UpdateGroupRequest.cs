using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Extensions;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record UpdateGroupRequest
{
    /// <summary>
    /// The globally unique identifier for the identity store. You can specify the identity store by ID or by Amazon Resource Name (ARN). For example, identity store ID d-1234567890 or identity store ARN arn:aws:identitystore::111122223333:identitystore/d-1234567890.
    /// </summary>
    [JsonPropertyName("IdentityStoreId")]
    public required string IdentityStoreId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier for a group in the identity store. You can specify the group by ID or by Amazon Resource Name (ARN). For example, group ID a1b2c3d4-5678-90ab-cdef-EXAMPLE22222 or group ARN arn:aws:identitystore:::group/a1b2c3d4-5678-90ab-cdef-EXAMPLE22222.
    /// </summary>
    [JsonPropertyName("GroupId")]
    public required string GroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of AttributeOperation objects to apply to the requested group. These operations might add, replace, or remove an attribute. For more information on the attributes that can be added, replaced, or removed, see Group.
    /// </summary>
    [JsonPropertyName("Operations")]
    public required IReadOnlyList<AttributeOperation> Operations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The expected current revision of the group. When you provide this value, the update is applied only if it matches the current revision of the group in the identity store, which prevents you from overwriting concurrent changes. If the value doesn't match, the operation fails with a ConflictException. If you don't provide this value, the update is applied unconditionally.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Revision")]
    public string? Revision { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IdentityStoreId.ValueEquals(other.IdentityStoreId)
            && GroupId.ValueEquals(other.GroupId)
            && Operations.ValueEquals(other.Operations)
            && Revision.ValueEquals(other.Revision)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IdentityStoreId);
        hash.AddValue(GroupId);
        hash.AddValue(Operations);
        hash.AddValue(Revision);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
