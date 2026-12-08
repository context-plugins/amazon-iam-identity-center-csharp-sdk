using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The type of KMS key used for encryption.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KeyType>))]
public sealed class KeyType : OpenStringEnum<KeyType>
{
    private KeyType(string value) : base(value)
    {
    }

    public static readonly KeyType AwsOwnedKmsKey = new("AWS_OWNED_KMS_KEY");

    public static readonly KeyType CustomerManagedKey = new("CUSTOMER_MANAGED_KEY");

    public TResult Match<TResult>(Func<TResult> onAwsOwnedKmsKey,
        Func<TResult> onCustomerManagedKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOwnedKmsKey => onAwsOwnedKmsKey(),
            _ when this == CustomerManagedKey => onCustomerManagedKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOwnedKmsKey, Action onCustomerManagedKey, Action<string> otherwise)
    {
        if (this == AwsOwnedKmsKey) onAwsOwnedKmsKey();
        else if (this == CustomerManagedKey) onCustomerManagedKey();
        else otherwise(Value);
    }
}
