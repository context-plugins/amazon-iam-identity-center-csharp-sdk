<!-- Generated file — do not edit; regenerated with the SDK. -->

# ApplicationAccessScope — operations

Accessor: `client.ApplicationAccessScope` · Source: `src/AmazonIamIdentityCenter/Api/ApplicationAccessScope.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteApplicationAccessScope

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplicationAccessScope(DeleteApplicationAccessScopeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteApplicationAccessScopeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationAccessScopeOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationAccessScope/DeleteApplicationAccessScopeOperationRequest.cs` |
| `XAmzTargetDeleteApplicationAccessScope` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDeleteApplicationAccessScope.cs` |
| `DeleteApplicationAccessScopeError` | `src/AmazonIamIdentityCenter/Errors/DeleteApplicationAccessScopeError.cs` |

### GetApplicationAccessScope

- **Auth**: `options.Sigv4`
- **Signature**: `GetApplicationAccessScope(GetApplicationAccessScopeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetApplicationAccessScopeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApplicationAccessScopeOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationAccessScope/GetApplicationAccessScopeOperationRequest.cs` |
| `XAmzTargetGetApplicationAccessScope` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetGetApplicationAccessScope.cs` |
| `GetApplicationAccessScopeError` | `src/AmazonIamIdentityCenter/Errors/GetApplicationAccessScopeError.cs` |

### ListApplicationAccessScopes

- **Auth**: `options.Sigv4`
- **Signature**: `ListApplicationAccessScopes(ListApplicationAccessScopesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListApplicationAccessScopesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationAccessScopesOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationAccessScope/ListApplicationAccessScopesOperationRequest.cs` |
| `XAmzTargetListApplicationAccessScopes` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListApplicationAccessScopes.cs` |
| `ListApplicationAccessScopesError` | `src/AmazonIamIdentityCenter/Errors/ListApplicationAccessScopesError.cs` |

### PutApplicationAccessScope

- **Auth**: `options.Sigv4`
- **Signature**: `PutApplicationAccessScope(PutApplicationAccessScopeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutApplicationAccessScopeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutApplicationAccessScopeOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationAccessScope/PutApplicationAccessScopeOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTarget.cs` |
| `PutApplicationAccessScopeError` | `src/AmazonIamIdentityCenter/Errors/PutApplicationAccessScopeError.cs` |

