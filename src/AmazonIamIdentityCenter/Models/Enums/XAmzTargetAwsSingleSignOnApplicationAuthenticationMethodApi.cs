using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsSingleSignOnApplicationAuthenticationMethodApi>))]
public sealed class XAmzTargetAwsSingleSignOnApplicationAuthenticationMethodApi : OpenStringEnum<XAmzTargetAwsSingleSignOnApplicationAuthenticationMethodApi>
{
    private XAmzTargetAwsSingleSignOnApplicationAuthenticationMethodApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsSingleSignOnApplicationAuthenticationMethodApi SwbExternalServicePutApplicationAuthenticationMethod = new(
        "SWBExternalService.PutApplicationAuthenticationMethod");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServicePutApplicationAuthenticationMethod,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServicePutApplicationAuthenticationMethod => onSwbExternalServicePutApplicationAuthenticationMethod(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServicePutApplicationAuthenticationMethod, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServicePutApplicationAuthenticationMethod) onSwbExternalServicePutApplicationAuthenticationMethod();
        else otherwise(Value);
    }
}
