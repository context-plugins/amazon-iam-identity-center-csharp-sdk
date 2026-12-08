using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

/// <summary>
/// The permission set provisioning status for an Amazon Web Services account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProvisioningStatus>))]
public sealed class ProvisioningStatus : OpenStringEnum<ProvisioningStatus>
{
    private ProvisioningStatus(string value) : base(value)
    {
    }

    public static readonly ProvisioningStatus LatestPermissionSetProvisioned = new("LATEST_PERMISSION_SET_PROVISIONED");

    public static readonly ProvisioningStatus LatestPermissionSetNotProvisioned = new(
        "LATEST_PERMISSION_SET_NOT_PROVISIONED");

    public TResult Match<TResult>(Func<TResult> onLatestPermissionSetProvisioned,
        Func<TResult> onLatestPermissionSetNotProvisioned,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LatestPermissionSetProvisioned => onLatestPermissionSetProvisioned(),
            _ when this == LatestPermissionSetNotProvisioned => onLatestPermissionSetNotProvisioned(),
            _ => otherwise(Value)
        };

    public void Match(Action onLatestPermissionSetProvisioned,
        Action onLatestPermissionSetNotProvisioned,
        Action<string> otherwise)
    {
        if (this == LatestPermissionSetProvisioned) onLatestPermissionSetProvisioned();
        else if (this == LatestPermissionSetNotProvisioned) onLatestPermissionSetNotProvisioned();
        else otherwise(Value);
    }
}
