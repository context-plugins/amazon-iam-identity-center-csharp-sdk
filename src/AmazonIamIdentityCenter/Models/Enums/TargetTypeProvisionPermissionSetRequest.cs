using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The entity type for which the assignment will be created.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetTypeProvisionPermissionSetRequest>))]
public sealed class TargetTypeProvisionPermissionSetRequest : OpenStringEnum<TargetTypeProvisionPermissionSetRequest>
{
    private TargetTypeProvisionPermissionSetRequest(string value) : base(value)
    {
    }

    public static readonly TargetTypeProvisionPermissionSetRequest AwsAccount = new("AWS_ACCOUNT");

    public static readonly TargetTypeProvisionPermissionSetRequest AllProvisionedAccounts = new(
        "ALL_PROVISIONED_ACCOUNTS");

    public TResult Match<TResult>(Func<TResult> onAwsAccount,
        Func<TResult> onAllProvisionedAccounts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsAccount => onAwsAccount(),
            _ when this == AllProvisionedAccounts => onAllProvisionedAccounts(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsAccount, Action onAllProvisionedAccounts, Action<string> otherwise)
    {
        if (this == AwsAccount) onAwsAccount();
        else if (this == AllProvisionedAccounts) onAllProvisionedAccounts();
        else otherwise(Value);
    }
}
