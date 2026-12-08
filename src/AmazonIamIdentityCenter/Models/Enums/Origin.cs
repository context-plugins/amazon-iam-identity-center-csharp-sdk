using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// This determines how IAM Identity Center navigates the user to the target application. It can be one of the following values: APPLICATION: IAM Identity Center redirects the customer to the configured ApplicationUrl. IDENTITY_CENTER: IAM Identity Center uses SAML identity-provider initiated authentication to sign the customer directly into a SAML-based application.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Origin>))]
public sealed class Origin : OpenStringEnum<Origin>
{
    private Origin(string value) : base(value)
    {
    }

    public static readonly Origin IdentityCenter = new("IDENTITY_CENTER");

    public static readonly Origin Application = new("APPLICATION");

    public TResult Match<TResult>(Func<TResult> onIdentityCenter,
        Func<TResult> onApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IdentityCenter => onIdentityCenter(),
            _ when this == Application => onApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onIdentityCenter, Action onApplication, Action<string> otherwise)
    {
        if (this == IdentityCenter) onIdentityCenter();
        else if (this == Application) onApplication();
        else otherwise(Value);
    }
}
