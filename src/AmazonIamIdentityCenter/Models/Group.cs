using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Extensions;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record Group
{
    /// <summary>
    /// The globally unique identifier for the identity store.
    /// </summary>
    [JsonPropertyName("IdentityStoreId")]
    public required string IdentityStoreId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier for a group in the identity store.
    /// </summary>
    [JsonPropertyName("GroupId")]
    public required string GroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the group in the identity store. For example, arn:aws:identitystore:::group/a1b2c3d4-5678-90ab-cdef-EXAMPLE22222.
    /// </summary>
    [JsonPropertyName("GroupArn")]
    public required string GroupArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current revision of the group in the identity store. This value changes each time the group is modified. You can provide it as the Revision parameter of an UpdateGroup or DeleteGroup request to make the operation conditional on the group not having changed. Treat this value as an opaque token: don't parse it or rely on its format or ordering.
    /// </summary>
    [JsonPropertyName("Revision")]
    public required string Revision
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The display name value for the group. The length limit is 1,024 characters. This value can consist of letters, accented characters, symbols, numbers, punctuation, tab, new line, carriage return, space, and nonbreaking space in this attribute. This value is specified at the time the group is created and stored as an attribute of the group object in the identity store. Prefix search supports a maximum of 1,000 characters for the string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// A list of ExternalId objects that contains the identifiers issued to this resource by an external identity provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExternalIds")]
    public IReadOnlyList<ExternalId>? ExternalIds { get; init; }

    /// <summary>
    /// A string containing a description of the specified group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The date and time the group was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The date and time the group was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The identifier of the user or system that created the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// The identifier of the user or system that last updated the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedBy")]
    public string? UpdatedBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Group? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IdentityStoreId.ValueEquals(other.IdentityStoreId)
            && GroupId.ValueEquals(other.GroupId)
            && GroupArn.ValueEquals(other.GroupArn)
            && Revision.ValueEquals(other.Revision)
            && DisplayName.ValueEquals(other.DisplayName)
            && ExternalIds.ValueEquals(other.ExternalIds)
            && Description.ValueEquals(other.Description)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IdentityStoreId);
        hash.AddValue(GroupId);
        hash.AddValue(GroupArn);
        hash.AddValue(Revision);
        hash.AddValue(DisplayName);
        hash.AddValue(ExternalIds);
        hash.AddValue(Description);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(UpdatedBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
