using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListApplications>))]
public sealed class XAmzTargetListApplications : OpenStringEnum<XAmzTargetListApplications>
{
    private XAmzTargetListApplications(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListApplications SwbExternalServiceListApplications = new(
        "SWBExternalService.ListApplications");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListApplications,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwbExternalServiceListApplications => onSwbExternalServiceListApplications(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListApplications, Action<string> otherwise)
    {
        if (this == SwbExternalServiceListApplications) onSwbExternalServiceListApplications();
        else otherwise(Value);
    }
}
