using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Extensions;
using AmazonIamIdentityCenter.Core.Models;
using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Models;

public record DescribeUserResponse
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
    /// The identifier for a user in the identity store.
    /// </summary>
    [JsonPropertyName("UserId")]
    public required string UserId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user in the identity store. For example, arn:aws:identitystore:::user/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111.
    /// </summary>
    [JsonPropertyName("UserArn")]
    public required string UserArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current revision of the user in the identity store. This value changes each time the user is modified.
    /// </summary>
    [JsonPropertyName("Revision")]
    public required string Revision
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique string used to identify the user. The length limit is 128 characters. This value can consist of letters, accented characters, symbols, numbers, and punctuation. This value is specified at the time the user is created and stored as an attribute of the user object in the identity store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserName")]
    public string? UserName { get; init; }

    /// <summary>
    /// A list of ExternalId objects that contains the identifiers issued to this resource by an external identity provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExternalIds")]
    public IReadOnlyList<ExternalId>? ExternalIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public Name? Name { get; init; }

    /// <summary>
    /// The display name of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// An alternative descriptive name for the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NickName")]
    public string? NickName { get; init; }

    /// <summary>
    /// A URL link for the user's profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProfileUrl")]
    public string? ProfileUrl { get; init; }

    /// <summary>
    /// The email address of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Emails")]
    public IReadOnlyList<Email>? Emails { get; init; }

    /// <summary>
    /// The physical address of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Addresses")]
    public IReadOnlyList<Address>? Addresses { get; init; }

    /// <summary>
    /// A list of PhoneNumber objects associated with a user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneNumbers")]
    public IReadOnlyList<PhoneNumber>? PhoneNumbers { get; init; }

    /// <summary>
    /// A string indicating the type of user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserType")]
    public string? UserType { get; init; }

    /// <summary>
    /// A string containing the title of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Title")]
    public string? Title { get; init; }

    /// <summary>
    /// The preferred language of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredLanguage")]
    public string? PreferredLanguage { get; init; }

    /// <summary>
    /// A string containing the geographical region or location of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Locale")]
    public string? Locale { get; init; }

    /// <summary>
    /// The time zone for a user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timezone")]
    public string? Timezone { get; init; }

    /// <summary>
    /// The current status of the user account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserStatus")]
    public UserStatus? UserStatus { get; init; }

    /// <summary>
    /// A list of photos associated with the user. Returns up to 3 photos with their associated metadata including type, display name, and primary designation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Photos")]
    public IReadOnlyList<Photo>? Photos { get; init; }

    /// <summary>
    /// The user's personal website or blog URL. Returns the stored website information for the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Website")]
    public string? Website { get; init; }

    /// <summary>
    /// The user's birthdate in YYYY-MM-DD format. This field returns the stored birthdate information for the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Birthdate")]
    public string? Birthdate { get; init; }

    /// <summary>
    /// The roles of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Roles")]
    public IReadOnlyList<Role>? Roles { get; init; }

    /// <summary>
    /// The date and time the user was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The identifier of the user or system that created the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// The date and time the user was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The identifier of the user or system that last updated the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedBy")]
    public string? UpdatedBy { get; init; }

    /// <summary>
    /// A map of explicitly requested attribute extensions associated with the user. Not populated if the user has no requested extensions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Extensions")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? Extensions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeUserResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IdentityStoreId.ValueEquals(other.IdentityStoreId)
            && UserId.ValueEquals(other.UserId)
            && UserArn.ValueEquals(other.UserArn)
            && Revision.ValueEquals(other.Revision)
            && UserName.ValueEquals(other.UserName)
            && ExternalIds.ValueEquals(other.ExternalIds)
            && Name.ValueEquals(other.Name)
            && DisplayName.ValueEquals(other.DisplayName)
            && NickName.ValueEquals(other.NickName)
            && ProfileUrl.ValueEquals(other.ProfileUrl)
            && Emails.ValueEquals(other.Emails)
            && Addresses.ValueEquals(other.Addresses)
            && PhoneNumbers.ValueEquals(other.PhoneNumbers)
            && UserType.ValueEquals(other.UserType)
            && Title.ValueEquals(other.Title)
            && PreferredLanguage.ValueEquals(other.PreferredLanguage)
            && Locale.ValueEquals(other.Locale)
            && Timezone.ValueEquals(other.Timezone)
            && UserStatus.ValueEquals(other.UserStatus)
            && Photos.ValueEquals(other.Photos)
            && Website.ValueEquals(other.Website)
            && Birthdate.ValueEquals(other.Birthdate)
            && Roles.ValueEquals(other.Roles)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && Extensions.ValueEquals(other.Extensions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IdentityStoreId);
        hash.AddValue(UserId);
        hash.AddValue(UserArn);
        hash.AddValue(Revision);
        hash.AddValue(UserName);
        hash.AddValue(ExternalIds);
        hash.AddValue(Name);
        hash.AddValue(DisplayName);
        hash.AddValue(NickName);
        hash.AddValue(ProfileUrl);
        hash.AddValue(Emails);
        hash.AddValue(Addresses);
        hash.AddValue(PhoneNumbers);
        hash.AddValue(UserType);
        hash.AddValue(Title);
        hash.AddValue(PreferredLanguage);
        hash.AddValue(Locale);
        hash.AddValue(Timezone);
        hash.AddValue(UserStatus);
        hash.AddValue(Photos);
        hash.AddValue(Website);
        hash.AddValue(Birthdate);
        hash.AddValue(Roles);
        hash.AddValue(CreatedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(UpdatedAt);
        hash.AddValue(UpdatedBy);
        hash.AddValue(Extensions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
