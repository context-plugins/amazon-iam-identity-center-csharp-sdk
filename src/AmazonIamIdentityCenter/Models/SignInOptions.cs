using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Models;
using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Models;

public record SignInOptions
{
    /// <summary>
    /// This determines how IAM Identity Center navigates the user to the target application. It can be one of the following values: APPLICATION: IAM Identity Center redirects the customer to the configured ApplicationUrl. IDENTITY_CENTER: IAM Identity Center uses SAML identity-provider initiated authentication to sign the customer directly into a SAML-based application.
    /// </summary>
    [JsonPropertyName("Origin")]
    public required Origin Origin
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL that accepts authentication requests for an application. This is a required parameter if the Origin parameter is APPLICATION.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationUrl")]
    public string? ApplicationUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
