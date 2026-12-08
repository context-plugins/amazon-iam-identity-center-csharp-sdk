using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Models;

public record DeleteApplicationAuthenticationMethodRequest
{
    /// <summary>
    /// Specifies the ARN of the application with the authentication method to delete.
    /// </summary>
    [JsonPropertyName("ApplicationArn")]
    public required string ApplicationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the authentication method type to delete from the application.
    /// </summary>
    [JsonPropertyName("AuthenticationMethodType")]
    public string AuthenticationMethodType { get; } = "IAM";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
