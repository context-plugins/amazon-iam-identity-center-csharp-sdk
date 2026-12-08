using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record CreateGroupResponse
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
    /// The identifier of the newly created group in the identity store.
    /// </summary>
    [JsonPropertyName("GroupId")]
    public required string GroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the newly created group in the identity store. For example, arn:aws:identitystore:::group/a1b2c3d4-5678-90ab-cdef-EXAMPLE22222.
    /// </summary>
    [JsonPropertyName("GroupArn")]
    public required string GroupArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The revision of the newly created group in the identity store.
    /// </summary>
    [JsonPropertyName("Revision")]
    public required string Revision
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
