using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIamIdentityCenter.Core.ErrorResponse;
using AmazonIamIdentityCenter.Core.Models;
using AmazonIamIdentityCenter.Models;

namespace AmazonIamIdentityCenter.Errors;

public sealed class CreateTokenWithIamError : ApiError
{
    private readonly Optional<InvalidClientException> _invalidClientExceptionValue;

    private readonly Optional<OidcAccessDeniedException> _oidcAccessDeniedExceptionValue;

    private readonly Optional<OidcInternalServerException> _oidcInternalServerExceptionValue;

    private CreateTokenWithIamError(Optional<InvalidClientException> invalidClientExceptionValue,
        Optional<OidcAccessDeniedException> oidcAccessDeniedExceptionValue,
        Optional<OidcInternalServerException> oidcInternalServerExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _invalidClientExceptionValue = invalidClientExceptionValue;
        _oidcAccessDeniedExceptionValue = oidcAccessDeniedExceptionValue;
        _oidcInternalServerExceptionValue = oidcInternalServerExceptionValue;
    }

    private static CreateTokenWithIamError AsInvalidClientException(InvalidClientException value) =>
        new(Optional<InvalidClientException>.Some(value), default, default, default);

    private static CreateTokenWithIamError AsOidcAccessDeniedException(OidcAccessDeniedException value) =>
        new(default, Optional<OidcAccessDeniedException>.Some(value), default, default);

    private static CreateTokenWithIamError AsOidcInternalServerException(OidcInternalServerException value) =>
        new(default, default, Optional<OidcInternalServerException>.Some(value), default);

    private static CreateTokenWithIamError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetInvalidClientException([NotNullWhen(true)] out InvalidClientException? value) =>
        _invalidClientExceptionValue.TryGetValue(out value);

    public bool TryGetOidcAccessDeniedException([NotNullWhen(true)] out OidcAccessDeniedException? value) =>
        _oidcAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetOidcInternalServerException([NotNullWhen(true)] out OidcInternalServerException? value) =>
        _oidcInternalServerExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InvalidClientException, TResult> onInvalidClientException,
        Func<OidcAccessDeniedException, TResult> onOidcAccessDeniedException,
        Func<OidcInternalServerException, TResult> onOidcInternalServerException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidClientException(out var invalidClientExceptionValue) => onInvalidClientException(
                invalidClientExceptionValue),
            _ when TryGetOidcAccessDeniedException(
                out var oidcAccessDeniedExceptionValue) => onOidcAccessDeniedException(oidcAccessDeniedExceptionValue),
            _ when TryGetOidcInternalServerException(
                out var oidcInternalServerExceptionValue) => onOidcInternalServerException(
                oidcInternalServerExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateTokenWithIamError)} holds no value.")
        };

    public void Match(Action<InvalidClientException> onInvalidClientException,
        Action<OidcAccessDeniedException> onOidcAccessDeniedException,
        Action<OidcInternalServerException> onOidcInternalServerException,
        Action<RawError> otherwise)
    {
        if (TryGetInvalidClientException(out var invalidClientExceptionValue)) onInvalidClientException(
            invalidClientExceptionValue);
        else if (TryGetOidcAccessDeniedException(out var oidcAccessDeniedExceptionValue)) onOidcAccessDeniedException(
            oidcAccessDeniedExceptionValue);
        else if (TryGetOidcInternalServerException(
            out var oidcInternalServerExceptionValue)) onOidcInternalServerException(oidcInternalServerExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateTokenWithIamError)} holds no value.");
    }

    private static Task<CreateTokenWithIamError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<OidcAccessDeniedException>().As(AsOidcAccessDeniedException),
            401 => response.Json<InvalidClientException>().As(AsInvalidClientException),
            500 => response.Json<OidcInternalServerException>().As(AsOidcInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateTokenWithIamError> Response { get; } = new(Create);
}
