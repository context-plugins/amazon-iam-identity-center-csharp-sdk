using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetApplicationAuthenticationMethod>))]
public sealed class XAmzTargetGetApplicationAuthenticationMethod : OpenStringEnum<XAmzTargetGetApplicationAuthenticationMethod>
{
    private XAmzTargetGetApplicationAuthenticationMethod(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetApplicationAuthenticationMethod SwbExternalServiceGetApplicationAuthenticationMethod = new(
        "SWBExternalService.GetApplicationAuthenticationMethod");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceGetApplicationAuthenticationMethod,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceGetApplicationAuthenticationMethod => onSwbExternalServiceGetApplicationAuthenticationMethod(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceGetApplicationAuthenticationMethod, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceGetApplicationAuthenticationMethod) onSwbExternalServiceGetApplicationAuthenticationMethod();
        else otherwise(Value);
    }
}
