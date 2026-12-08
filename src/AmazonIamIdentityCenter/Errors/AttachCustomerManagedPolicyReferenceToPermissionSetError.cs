using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIamIdentityCenter.Core.ErrorResponse;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Errors;

public sealed class AttachCustomerManagedPolicyReferenceToPermissionSetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private AttachCustomerManagedPolicyReferenceToPermissionSetError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static AttachCustomerManagedPolicyReferenceToPermissionSetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static AttachCustomerManagedPolicyReferenceToPermissionSetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(AttachCustomerManagedPolicyReferenceToPermissionSetError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(AttachCustomerManagedPolicyReferenceToPermissionSetError)} holds no value.");
    }

    private static Task<AttachCustomerManagedPolicyReferenceToPermissionSetError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 402 or 403 or 404 or 409 or 429 or 500 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AttachCustomerManagedPolicyReferenceToPermissionSetError> Response { get; } = new(
        Create);
}
