using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutApplicationAssignmentConfiguration>))]
public sealed class XAmzTargetPutApplicationAssignmentConfiguration : OpenStringEnum<XAmzTargetPutApplicationAssignmentConfiguration>
{
    private XAmzTargetPutApplicationAssignmentConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutApplicationAssignmentConfiguration SwbExternalServicePutApplicationAssignmentConfiguration = new(
        "SWBExternalService.PutApplicationAssignmentConfiguration");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServicePutApplicationAssignmentConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServicePutApplicationAssignmentConfiguration => onSwbExternalServicePutApplicationAssignmentConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServicePutApplicationAssignmentConfiguration, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServicePutApplicationAssignmentConfiguration) onSwbExternalServicePutApplicationAssignmentConfiguration();
        else otherwise(Value);
    }
}
