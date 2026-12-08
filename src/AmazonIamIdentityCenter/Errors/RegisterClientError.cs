using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIamIdentityCenter.Core.ErrorResponse;
using AmazonIamIdentityCenter.Core.Models;
using AmazonIamIdentityCenter.Models;

namespace AmazonIamIdentityCenter.Errors;

public sealed class RegisterClientError : ApiError
{
    private readonly Optional<InvalidClientMetadataException> _invalidClientMetadataExceptionValue;

    private readonly Optional<OidcInternalServerException> _oidcInternalServerExceptionValue;

    private RegisterClientError(Optional<InvalidClientMetadataException> invalidClientMetadataExceptionValue,
        Optional<OidcInternalServerException> oidcInternalServerExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _invalidClientMetadataExceptionValue = invalidClientMetadataExceptionValue;
        _oidcInternalServerExceptionValue = oidcInternalServerExceptionValue;
    }

    private static RegisterClientError AsInvalidClientMetadataException(InvalidClientMetadataException value) =>
        new(Optional<InvalidClientMetadataException>.Some(value), default, default);

    private static RegisterClientError AsOidcInternalServerException(OidcInternalServerException value) =>
        new(default, Optional<OidcInternalServerException>.Some(value), default);

    private static RegisterClientError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetInvalidClientMetadataException([NotNullWhen(true)] out InvalidClientMetadataException? value) =>
        _invalidClientMetadataExceptionValue.TryGetValue(out value);

    public bool TryGetOidcInternalServerException([NotNullWhen(true)] out OidcInternalServerException? value) =>
        _oidcInternalServerExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InvalidClientMetadataException, TResult> onInvalidClientMetadataException,
        Func<OidcInternalServerException, TResult> onOidcInternalServerException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidClientMetadataException(
                out var invalidClientMetadataExceptionValue) => onInvalidClientMetadataException(
                invalidClientMetadataExceptionValue),
            _ when TryGetOidcInternalServerException(
                out var oidcInternalServerExceptionValue) => onOidcInternalServerException(
                oidcInternalServerExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RegisterClientError)} holds no value.")
        };

    public void Match(Action<InvalidClientMetadataException> onInvalidClientMetadataException,
        Action<OidcInternalServerException> onOidcInternalServerException,
        Action<RawError> otherwise)
    {
        if (TryGetInvalidClientMetadataException(
            out var invalidClientMetadataExceptionValue)) onInvalidClientMetadataException(
            invalidClientMetadataExceptionValue);
        else if (TryGetOidcInternalServerException(
            out var oidcInternalServerExceptionValue)) onOidcInternalServerException(oidcInternalServerExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RegisterClientError)} holds no value.");
    }

    private static Task<RegisterClientError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidClientMetadataException>().As(AsInvalidClientMetadataException),
            500 => response.Json<OidcInternalServerException>().As(AsOidcInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RegisterClientError> Response { get; } = new(Create);
}
