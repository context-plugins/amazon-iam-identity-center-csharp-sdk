using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIamIdentityCenter.Core.ErrorResponse;
using AmazonIamIdentityCenter.Core.Models;
using AmazonIamIdentityCenter.Models;

namespace AmazonIamIdentityCenter.Errors;

public sealed class StartDeviceAuthorizationError : ApiError
{
    private readonly Optional<InvalidClientException> _invalidClientExceptionValue;

    private readonly Optional<OidcInternalServerException> _oidcInternalServerExceptionValue;

    private readonly Optional<OidcInvalidRequestException> _oidcInvalidRequestExceptionValue;

    private StartDeviceAuthorizationError(Optional<InvalidClientException> invalidClientExceptionValue,
        Optional<OidcInternalServerException> oidcInternalServerExceptionValue,
        Optional<OidcInvalidRequestException> oidcInvalidRequestExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _invalidClientExceptionValue = invalidClientExceptionValue;
        _oidcInternalServerExceptionValue = oidcInternalServerExceptionValue;
        _oidcInvalidRequestExceptionValue = oidcInvalidRequestExceptionValue;
    }

    private static StartDeviceAuthorizationError AsInvalidClientException(InvalidClientException value) =>
        new(Optional<InvalidClientException>.Some(value), default, default, default);

    private static StartDeviceAuthorizationError AsOidcInternalServerException(OidcInternalServerException value) =>
        new(default, Optional<OidcInternalServerException>.Some(value), default, default);

    private static StartDeviceAuthorizationError AsOidcInvalidRequestException(OidcInvalidRequestException value) =>
        new(default, default, Optional<OidcInvalidRequestException>.Some(value), default);

    private static StartDeviceAuthorizationError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetInvalidClientException([NotNullWhen(true)] out InvalidClientException? value) =>
        _invalidClientExceptionValue.TryGetValue(out value);

    public bool TryGetOidcInternalServerException([NotNullWhen(true)] out OidcInternalServerException? value) =>
        _oidcInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetOidcInvalidRequestException([NotNullWhen(true)] out OidcInvalidRequestException? value) =>
        _oidcInvalidRequestExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InvalidClientException, TResult> onInvalidClientException,
        Func<OidcInternalServerException, TResult> onOidcInternalServerException,
        Func<OidcInvalidRequestException, TResult> onOidcInvalidRequestException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidClientException(out var invalidClientExceptionValue) => onInvalidClientException(
                invalidClientExceptionValue),
            _ when TryGetOidcInternalServerException(
                out var oidcInternalServerExceptionValue) => onOidcInternalServerException(
                oidcInternalServerExceptionValue),
            _ when TryGetOidcInvalidRequestException(
                out var oidcInvalidRequestExceptionValue) => onOidcInvalidRequestException(
                oidcInvalidRequestExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(StartDeviceAuthorizationError)} holds no value.")
        };

    public void Match(Action<InvalidClientException> onInvalidClientException,
        Action<OidcInternalServerException> onOidcInternalServerException,
        Action<OidcInvalidRequestException> onOidcInvalidRequestException,
        Action<RawError> otherwise)
    {
        if (TryGetInvalidClientException(out var invalidClientExceptionValue)) onInvalidClientException(
            invalidClientExceptionValue);
        else if (TryGetOidcInternalServerException(
            out var oidcInternalServerExceptionValue)) onOidcInternalServerException(oidcInternalServerExceptionValue);
        else if (TryGetOidcInvalidRequestException(
            out var oidcInvalidRequestExceptionValue)) onOidcInvalidRequestException(oidcInvalidRequestExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(StartDeviceAuthorizationError)} holds no value.");
    }

    private static Task<StartDeviceAuthorizationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<OidcInvalidRequestException>().As(AsOidcInvalidRequestException),
            401 => response.Json<InvalidClientException>().As(AsInvalidClientException),
            500 => response.Json<OidcInternalServerException>().As(AsOidcInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<StartDeviceAuthorizationError> Response { get; } = new(Create);
}
