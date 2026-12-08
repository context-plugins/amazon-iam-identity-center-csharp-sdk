using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record PutApplicationAuthenticationMethodRequest
{
    /// <summary>
    /// Specifies the ARN of the application with the authentication method to add or update.
    /// </summary>
    [JsonPropertyName("ApplicationArn")]
    public required string ApplicationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the type of the authentication method that you want to add or update.
    /// </summary>
    [JsonPropertyName("AuthenticationMethodType")]
    public string AuthenticationMethodType { get; } = "IAM";

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("AuthenticationMethod")]
    public required AuthenticationMethod AuthenticationMethod
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
