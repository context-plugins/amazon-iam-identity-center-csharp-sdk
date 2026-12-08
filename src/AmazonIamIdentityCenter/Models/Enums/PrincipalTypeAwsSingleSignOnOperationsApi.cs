using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The type of the principal.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PrincipalTypeAwsSingleSignOnOperationsApi>))]
public sealed class PrincipalTypeAwsSingleSignOnOperationsApi : OpenStringEnum<PrincipalTypeAwsSingleSignOnOperationsApi>
{
    private PrincipalTypeAwsSingleSignOnOperationsApi(string value) : base(value)
    {
    }

    public static readonly PrincipalTypeAwsSingleSignOnOperationsApi User = new("USER");

    public static readonly PrincipalTypeAwsSingleSignOnOperationsApi Group = new("GROUP");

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
