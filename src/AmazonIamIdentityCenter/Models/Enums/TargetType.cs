using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The entity type for which the assignment will be created.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetType>))]
public sealed class TargetType : OpenStringEnum<TargetType>
{
    private TargetType(string value) : base(value)
    {
    }

    public static readonly TargetType AwsAccount = new("AWS_ACCOUNT");

    public TResult Match<TResult>(Func<TResult> onAwsAccount, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsAccount => onAwsAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsAccount, Action<string> otherwise)
    {
        if (this == AwsAccount) onAwsAccount();
        else otherwise(Value);
    }
}
