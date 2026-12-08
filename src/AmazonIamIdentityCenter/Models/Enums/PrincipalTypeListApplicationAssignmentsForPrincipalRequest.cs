using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// Specifies the type of the principal for which you want to retrieve its assignments.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PrincipalTypeListApplicationAssignmentsForPrincipalRequest>))]
public sealed class PrincipalTypeListApplicationAssignmentsForPrincipalRequest : OpenStringEnum<PrincipalTypeListApplicationAssignmentsForPrincipalRequest>
{
    private PrincipalTypeListApplicationAssignmentsForPrincipalRequest(string value) : base(value)
    {
    }

    public static readonly PrincipalTypeListApplicationAssignmentsForPrincipalRequest User = new("USER");

    public static readonly PrincipalTypeListApplicationAssignmentsForPrincipalRequest Group = new("GROUP");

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
