using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListApplicationAuthenticationMethods>))]
public sealed class XAmzTargetListApplicationAuthenticationMethods : OpenStringEnum<XAmzTargetListApplicationAuthenticationMethods>
{
    private XAmzTargetListApplicationAuthenticationMethods(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListApplicationAuthenticationMethods SwbExternalServiceListApplicationAuthenticationMethods = new(
        "SWBExternalService.ListApplicationAuthenticationMethods");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceListApplicationAuthenticationMethods,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceListApplicationAuthenticationMethods => onSwbExternalServiceListApplicationAuthenticationMethods(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceListApplicationAuthenticationMethods, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceListApplicationAuthenticationMethods) onSwbExternalServiceListApplicationAuthenticationMethods();
        else otherwise(Value);
    }
}
