<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrustedTokenIssuer — operations

Accessor: `client.TrustedTokenIssuer` · Source: `src/AmazonIamIdentityCenter/Api/TrustedTokenIssuer.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTrustedTokenIssuer

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTrustedTokenIssuer(CreateTrustedTokenIssuerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateTrustedTokenIssuerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTrustedTokenIssuerOperationRequest` | `src/AmazonIamIdentityCenter/Requests/TrustedTokenIssuer/CreateTrustedTokenIssuerOperationRequest.cs` |
| `XAmzTargetAwsSingleSignOnTrustedTokenIssuerApi` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetAwsSingleSignOnTrustedTokenIssuerApi.cs` |
| `CreateTrustedTokenIssuerError` | `src/AmazonIamIdentityCenter/Errors/CreateTrustedTokenIssuerError.cs` |

### DeleteTrustedTokenIssuer

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTrustedTokenIssuer(DeleteTrustedTokenIssuerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteTrustedTokenIssuerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTrustedTokenIssuerOperationRequest` | `src/AmazonIamIdentityCenter/Requests/TrustedTokenIssuer/DeleteTrustedTokenIssuerOperationRequest.cs` |
| `XAmzTargetDeleteTrustedTokenIssuer` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDeleteTrustedTokenIssuer.cs` |
| `DeleteTrustedTokenIssuerError` | `src/AmazonIamIdentityCenter/Errors/DeleteTrustedTokenIssuerError.cs` |

### DescribeTrustedTokenIssuer

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTrustedTokenIssuer(DescribeTrustedTokenIssuerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeTrustedTokenIssuerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTrustedTokenIssuerOperationRequest` | `src/AmazonIamIdentityCenter/Requests/TrustedTokenIssuer/DescribeTrustedTokenIssuerOperationRequest.cs` |
| `XAmzTargetDescribeTrustedTokenIssuer` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDescribeTrustedTokenIssuer.cs` |
| `DescribeTrustedTokenIssuerError` | `src/AmazonIamIdentityCenter/Errors/DescribeTrustedTokenIssuerError.cs` |

### ListTrustedTokenIssuers

- **Auth**: `options.Sigv4`
- **Signature**: `ListTrustedTokenIssuers(ListTrustedTokenIssuersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTrustedTokenIssuersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTrustedTokenIssuersOperationRequest` | `src/AmazonIamIdentityCenter/Requests/TrustedTokenIssuer/ListTrustedTokenIssuersOperationRequest.cs` |
| `XAmzTargetListTrustedTokenIssuers` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListTrustedTokenIssuers.cs` |
| `ListTrustedTokenIssuersError` | `src/AmazonIamIdentityCenter/Errors/ListTrustedTokenIssuersError.cs` |

### UpdateTrustedTokenIssuer

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTrustedTokenIssuer(UpdateTrustedTokenIssuerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateTrustedTokenIssuerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTrustedTokenIssuerOperationRequest` | `src/AmazonIamIdentityCenter/Requests/TrustedTokenIssuer/UpdateTrustedTokenIssuerOperationRequest.cs` |
| `XAmzTargetUpdateTrustedTokenIssuer` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetUpdateTrustedTokenIssuer.cs` |
| `UpdateTrustedTokenIssuerError` | `src/AmazonIamIdentityCenter/Errors/UpdateTrustedTokenIssuerError.cs` |

