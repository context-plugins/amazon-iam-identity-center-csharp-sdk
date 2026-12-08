using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The type of authentication that is used by this method.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthenticationMethodType>))]
public sealed class AuthenticationMethodType : OpenStringEnum<AuthenticationMethodType>
{
    private AuthenticationMethodType(string value) : base(value)
    {
    }

    public static readonly AuthenticationMethodType Iam = new("IAM");

    public TResult Match<TResult>(Func<TResult> onIam, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Iam => onIam(),
            _ => otherwise(Value)
        };

    public void Match(Action onIam, Action<string> otherwise)
    {
        if (this == Iam) onIam();
        else otherwise(Value);
    }
}
