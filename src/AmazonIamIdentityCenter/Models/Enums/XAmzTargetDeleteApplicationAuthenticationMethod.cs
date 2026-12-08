using System;
using System.Text.Json.Serialization;
using AmazonIamIdentityCenter.Core.Enum;

namespace AmazonIamIdentityCenter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteApplicationAuthenticationMethod>))]
public sealed class XAmzTargetDeleteApplicationAuthenticationMethod : OpenStringEnum<XAmzTargetDeleteApplicationAuthenticationMethod>
{
    private XAmzTargetDeleteApplicationAuthenticationMethod(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteApplicationAuthenticationMethod SwbExternalServiceDeleteApplicationAuthenticationMethod = new(
        "SWBExternalService.DeleteApplicationAuthenticationMethod");

    public TResult Match<TResult>(Func<TResult> onSwbExternalServiceDeleteApplicationAuthenticationMethod,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                SwbExternalServiceDeleteApplicationAuthenticationMethod => onSwbExternalServiceDeleteApplicationAuthenticationMethod(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwbExternalServiceDeleteApplicationAuthenticationMethod, Action<string> otherwise)
    {
        if (this ==
            SwbExternalServiceDeleteApplicationAuthenticationMethod) onSwbExternalServiceDeleteApplicationAuthenticationMethod();
        else otherwise(Value);
    }
}
