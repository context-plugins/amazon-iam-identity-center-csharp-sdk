using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// Specifies the type of grant.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GrantTypeGetApplicationGrantRequest>))]
public sealed class GrantTypeGetApplicationGrantRequest : OpenStringEnum<GrantTypeGetApplicationGrantRequest>
{
    private GrantTypeGetApplicationGrantRequest(string value) : base(value)
    {
    }

    public static readonly GrantTypeGetApplicationGrantRequest AuthorizationCode = new("authorization_code");

    public static readonly GrantTypeGetApplicationGrantRequest RefreshToken = new("refresh_token");

    public static readonly GrantTypeGetApplicationGrantRequest UrnIetfParamsOauthGrantTypeJwtBearer = new(
        "urn:ietf:params:oauth:grant-type:jwt-bearer");

    public static readonly GrantTypeGetApplicationGrantRequest UrnIetfParamsOauthGrantTypeTokenExchange = new(
        "urn:ietf:params:oauth:grant-type:token-exchange");

    public TResult Match<TResult>(Func<TResult> onAuthorizationCode,
        Func<TResult> onRefreshToken,
        Func<TResult> onUrnIetfParamsOauthGrantTypeJwtBearer,
        Func<TResult> onUrnIetfParamsOauthGrantTypeTokenExchange,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AuthorizationCode => onAuthorizationCode(),
            _ when this == RefreshToken => onRefreshToken(),
            _ when this == UrnIetfParamsOauthGrantTypeJwtBearer => onUrnIetfParamsOauthGrantTypeJwtBearer(),
            _ when this == UrnIetfParamsOauthGrantTypeTokenExchange => onUrnIetfParamsOauthGrantTypeTokenExchange(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuthorizationCode,
        Action onRefreshToken,
        Action onUrnIetfParamsOauthGrantTypeJwtBearer,
        Action onUrnIetfParamsOauthGrantTypeTokenExchange,
        Action<string> otherwise)
    {
        if (this == AuthorizationCode) onAuthorizationCode();
        else if (this == RefreshToken) onRefreshToken();
        else if (this == UrnIetfParamsOauthGrantTypeJwtBearer) onUrnIetfParamsOauthGrantTypeJwtBearer();
        else if (this == UrnIetfParamsOauthGrantTypeTokenExchange) onUrnIetfParamsOauthGrantTypeTokenExchange();
        else otherwise(Value);
    }
}
