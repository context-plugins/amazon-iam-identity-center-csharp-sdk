using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// An enum object indicating the type of resource in the identity store service. Valid values include USER, GROUP, and IDENTITY_STORE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceType>))]
public sealed class ResourceType : OpenStringEnum<ResourceType>
{
    private ResourceType(string value) : base(value)
    {
    }

    public static readonly ResourceType Group = new("GROUP");

    public static readonly ResourceType User = new("USER");

    public static readonly ResourceType IdentityStore = new("IDENTITY_STORE");

    public static readonly ResourceType GroupMembership = new("GROUP_MEMBERSHIP");

    public static readonly ResourceType ResourcePolicy = new("RESOURCE_POLICY");

    public TResult Match<TResult>(Func<TResult> onGroup,
        Func<TResult> onUser,
        Func<TResult> onIdentityStore,
        Func<TResult> onGroupMembership,
        Func<TResult> onResourcePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Group => onGroup(),
            _ when this == User => onUser(),
            _ when this == IdentityStore => onIdentityStore(),
            _ when this == GroupMembership => onGroupMembership(),
            _ when this == ResourcePolicy => onResourcePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onGroup,
        Action onUser,
        Action onIdentityStore,
        Action onGroupMembership,
        Action onResourcePolicy,
        Action<string> otherwise)
    {
        if (this == Group) onGroup();
        else if (this == User) onUser();
        else if (this == IdentityStore) onIdentityStore();
        else if (this == GroupMembership) onGroupMembership();
        else if (this == ResourcePolicy) onResourcePolicy();
        else otherwise(Value);
    }
}
