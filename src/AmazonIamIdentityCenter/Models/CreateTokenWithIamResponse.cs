using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Extensions;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record CreateTokenWithIamResponse
{
    /// <summary>
    /// A bearer token to access Amazon Web Services accounts and applications assigned to a user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessToken")]
    public string? AccessToken { get; init; }

    /// <summary>
    /// Used to notify the requester that the returned token is an access token. The supported token type is Bearer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenType")]
    public string? TokenType { get; init; }

    /// <summary>
    /// Indicates the time in seconds when an access token will expire.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiresIn")]
    public int? ExpiresIn { get; init; }

    /// <summary>
    /// A token that, if present, can be used to refresh a previously issued access token that might have expired. For more information about the features and limitations of the current IAM Identity Center OIDC implementation, see Considerations for Using this Guide in the IAM Identity Center OIDC API Reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("refreshToken")]
    public string? RefreshToken { get; init; }

    /// <summary>
    /// A JSON Web Token (JWT) that identifies the user associated with the issued access token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idToken")]
    public string? IdToken { get; init; }

    /// <summary>
    /// Indicates the type of tokens that are issued by IAM Identity Center. The following values are supported: * Access Token - urn:ietf:params:oauth:token-type:access_token * Refresh Token - urn:ietf:params:oauth:token-type:refresh_token
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuedTokenType")]
    public string? IssuedTokenType { get; init; }

    /// <summary>
    /// The list of scopes for which authorization is granted. The access token that is issued is limited to the scopes that are granted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scope")]
    public IReadOnlyList<string>? Scope { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsAdditionalDetails")]
    public AwsAdditionalDetails? AwsAdditionalDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateTokenWithIamResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccessToken.ValueEquals(other.AccessToken)
            && TokenType.ValueEquals(other.TokenType)
            && ExpiresIn.ValueEquals(other.ExpiresIn)
            && RefreshToken.ValueEquals(other.RefreshToken)
            && IdToken.ValueEquals(other.IdToken)
            && IssuedTokenType.ValueEquals(other.IssuedTokenType)
            && Scope.ValueEquals(other.Scope)
            && AwsAdditionalDetails.ValueEquals(other.AwsAdditionalDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccessToken);
        hash.AddValue(TokenType);
        hash.AddValue(ExpiresIn);
        hash.AddValue(RefreshToken);
        hash.AddValue(IdToken);
        hash.AddValue(IssuedTokenType);
        hash.AddValue(Scope);
        hash.AddValue(AwsAdditionalDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
