using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetApplicationAssignmentConfiguration>))]
public sealed class XAmzTargetGetApplicationAssignmentConfiguration : OpenStringEnum<XAmzTargetGetApplicationAssignmentConfiguration>
{
    private XAmzTargetGetApplicationAssignmentConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetApplicationAssignmentConfiguration SwbExternalServiceGetApplicationAssignmentConfiguration = new(
        "SWBExternalService.GetApplicationAssignmentConfiguration");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceGetApplicationAssignmentConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceGetApplicationAssignmentConfiguration => onSwbExternalServiceGetApplicationAssignmentConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceGetApplicationAssignmentConfiguration, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceGetApplicationAssignmentConfiguration) onSwbExternalServiceGetApplicationAssignmentConfiguration();
        else otherwise(Value);
    }
}
