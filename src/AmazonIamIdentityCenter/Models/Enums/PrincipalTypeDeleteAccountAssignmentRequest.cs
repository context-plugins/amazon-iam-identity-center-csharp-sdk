using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The entity type for which the assignment will be deleted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PrincipalTypeDeleteAccountAssignmentRequest>))]
public sealed class PrincipalTypeDeleteAccountAssignmentRequest : OpenStringEnum<PrincipalTypeDeleteAccountAssignmentRequest>
{
    private PrincipalTypeDeleteAccountAssignmentRequest(string value) : base(value)
    {
    }

    public static readonly PrincipalTypeDeleteAccountAssignmentRequest User = new("USER");

    public static readonly PrincipalTypeDeleteAccountAssignmentRequest Group = new("GROUP");

    public TResult Match<TResult>(Func<TResult> onUser, Func<TResult> onGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Group => onGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onGroup, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Group) onGroup();
        else otherwise(Value);
    }
}
