using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// Specifies the type of grant to update.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GrantTypePutApplicationGrantRequest>))]
public sealed class GrantTypePutApplicationGrantRequest : OpenStringEnum<GrantTypePutApplicationGrantRequest>
{
    private GrantTypePutApplicationGrantRequest(string value) : base(value)
    {
    }

    public static readonly GrantTypePutApplicationGrantRequest AuthorizationCode = new("authorization_code");

    public static readonly GrantTypePutApplicationGrantRequest RefreshToken = new("refresh_token");

    public static readonly GrantTypePutApplicationGrantRequest UrnIetfParamsOauthGrantTypeJwtBearer = new(
        "urn:ietf:params:oauth:grant-type:jwt-bearer");

    public static readonly GrantTypePutApplicationGrantRequest UrnIetfParamsOauthGrantTypeTokenExchange = new(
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
