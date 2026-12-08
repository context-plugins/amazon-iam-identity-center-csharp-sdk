using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record GetApplicationAuthenticationMethodRequest
{
    /// <summary>
    /// Specifies the ARN of the application.
    /// </summary>
    [JsonPropertyName("ApplicationArn")]
    public required string ApplicationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the type of authentication method for which you want details.
    /// </summary>
    [JsonPropertyName("AuthenticationMethodType")]
    public string AuthenticationMethodType { get; } = "IAM";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
