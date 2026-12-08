using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Extensions;
using AmazonIamIdentityCenter.Core.Models;
using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Models;

public record DescribeInstanceResponse
{
    /// <summary>
    /// The ARN of the instance of IAM Identity Center under which the operation will run. For more information about ARNs, see Amazon Resource Names (ARNs) and Amazon Web Services Service Namespaces in the Amazon Web Services General Reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceArn")]
    public string? InstanceArn { get; init; }

    /// <summary>
    /// The identifier of the identity store that is connected to the instance of IAM Identity Center.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityStoreId")]
    public string? IdentityStoreId { get; init; }

    /// <summary>
    /// The ARN of the identity store that is connected to the instance of IAM Identity Center.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityStoreArn")]
    public string? IdentityStoreArn { get; init; }

    /// <summary>
    /// The identifier of the Amazon Web Services account for which the instance was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerAccountId")]
    public string? OwnerAccountId { get; init; }

    /// <summary>
    /// Specifies the instance name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The date the instance was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedDate")]
    public DateTimeOffset? CreatedDate { get; init; }

    /// <summary>
    /// The status of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAwsSingleSignOnInstanceApi? Status { get; init; }

    /// <summary>
    /// Provides additional context about the current status of the IAM Identity Center instance. This field is particularly useful when an instance is in a non-ACTIVE state, such as CREATE_FAILED. When an instance fails to create or update, this field contains information about the cause, which may include issues with KMS key configuration, permission problems with the specified KMS key, or service-related errors.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The primary Region where the IAM Identity Center instance was originally enabled. The primary Region cannot be removed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimaryRegion")]
    public string? PrimaryRegion { get; init; }

    /// <summary>
    /// The list of Regions enabled in the IAM Identity Center instance, including Regions with ACTIVE, ADDING, or REMOVING status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Regions")]
    public IReadOnlyList<RegionMetadata>? Regions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionConfigurationDetails")]
    public EncryptionConfigurationDetails? EncryptionConfigurationDetails { get; init; }

    /// <summary>
    /// Indicates whether permission sets are enabled for this Identity Center instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PermissionSetsEnabled")]
    public bool? PermissionSetsEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeInstanceResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceArn.ValueEquals(other.InstanceArn)
            && IdentityStoreId.ValueEquals(other.IdentityStoreId)
            && IdentityStoreArn.ValueEquals(other.IdentityStoreArn)
            && OwnerAccountId.ValueEquals(other.OwnerAccountId)
            && Name.ValueEquals(other.Name)
            && CreatedDate.ValueEquals(other.CreatedDate)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && PrimaryRegion.ValueEquals(other.PrimaryRegion)
            && Regions.ValueEquals(other.Regions)
            && EncryptionConfigurationDetails.ValueEquals(other.EncryptionConfigurationDetails)
            && PermissionSetsEnabled.ValueEquals(other.PermissionSetsEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceArn);
        hash.AddValue(IdentityStoreId);
        hash.AddValue(IdentityStoreArn);
        hash.AddValue(OwnerAccountId);
        hash.AddValue(Name);
        hash.AddValue(CreatedDate);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(PrimaryRegion);
        hash.AddValue(Regions);
        hash.AddValue(EncryptionConfigurationDetails);
        hash.AddValue(PermissionSetsEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
