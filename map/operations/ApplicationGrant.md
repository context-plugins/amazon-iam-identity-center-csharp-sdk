<!-- Generated file — do not edit; regenerated with the SDK. -->

# ApplicationGrant — operations

Accessor: `client.ApplicationGrant` · Source: `src/AmazonIamIdentityCenter/Api/ApplicationGrant.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteApplicationGrant

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplicationGrant(DeleteApplicationGrantOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteApplicationGrantError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationGrantOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationGrant/DeleteApplicationGrantOperationRequest.cs` |
| `XAmzTargetDeleteApplicationGrant` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDeleteApplicationGrant.cs` |
| `DeleteApplicationGrantError` | `src/AmazonIamIdentityCenter/Errors/DeleteApplicationGrantError.cs` |

### GetApplicationGrant

- **Auth**: `options.Sigv4`
- **Signature**: `GetApplicationGrant(GetApplicationGrantOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetApplicationGrantError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApplicationGrantOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationGrant/GetApplicationGrantOperationRequest.cs` |
| `XAmzTargetGetApplicationGrant` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetGetApplicationGrant.cs` |
| `GetApplicationGrantError` | `src/AmazonIamIdentityCenter/Errors/GetApplicationGrantError.cs` |

### ListApplicationGrants

- **Auth**: `options.Sigv4`
- **Signature**: `ListApplicationGrants(ListApplicationGrantsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListApplicationGrantsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationGrantsOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationGrant/ListApplicationGrantsOperationRequest.cs` |
| `XAmzTargetListApplicationGrants` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListApplicationGrants.cs` |
| `ListApplicationGrantsError` | `src/AmazonIamIdentityCenter/Errors/ListApplicationGrantsError.cs` |

### PutApplicationGrant

- **Auth**: `options.Sigv4`
- **Signature**: `PutApplicationGrant(PutApplicationGrantOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutApplicationGrantError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutApplicationGrantOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationGrant/PutApplicationGrantOperationRequest.cs` |
| `XAmzTargetAwsSingleSignOnApplicationGrantApi` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetAwsSingleSignOnApplicationGrantApi.cs` |
| `PutApplicationGrantError` | `src/AmazonIamIdentityCenter/Errors/PutApplicationGrantError.cs` |

