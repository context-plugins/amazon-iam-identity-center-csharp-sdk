<!-- Generated file — do not edit; regenerated with the SDK. -->

# IdentityStoreApi — operations

Accessor: `client.IdentityStoreApi` · Source: `src/AmazonIamIdentityCenter/Api/IdentityStoreApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeIdentityStore

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeIdentityStore(DescribeIdentityStoreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeIdentityStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeIdentityStoreOperationRequest` | `src/AmazonIamIdentityCenter/Requests/IdentityStoreApi/DescribeIdentityStoreOperationRequest.cs` |
| `XAmzTargetAwsSingleSignOnIdentityStoreApi` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetAwsSingleSignOnIdentityStoreApi.cs` |
| `DescribeIdentityStoreError` | `src/AmazonIamIdentityCenter/Errors/DescribeIdentityStoreError.cs` |

### ListIdentityStores

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListIdentityStores(ListIdentityStoresOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListIdentityStoresError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIdentityStoresOperationRequest` | `src/AmazonIamIdentityCenter/Requests/IdentityStoreApi/ListIdentityStoresOperationRequest.cs` |
| `XAmzTargetListIdentityStores` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListIdentityStores.cs` |
| `ListIdentityStoresError` | `src/AmazonIamIdentityCenter/Errors/ListIdentityStoresError.cs` |

### UpdateIdentityStore

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateIdentityStore(UpdateIdentityStoreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateIdentityStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateIdentityStoreOperationRequest` | `src/AmazonIamIdentityCenter/Requests/IdentityStoreApi/UpdateIdentityStoreOperationRequest.cs` |
| `XAmzTargetUpdateIdentityStore` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetUpdateIdentityStore.cs` |
| `UpdateIdentityStoreError` | `src/AmazonIamIdentityCenter/Errors/UpdateIdentityStoreError.cs` |

