<!-- Generated file — do not edit; regenerated with the SDK. -->

# ApplicationAuthenticationMethod — operations

Accessor: `client.ApplicationAuthenticationMethod` · Source: `src/AmazonIamIdentityCenter/Api/ApplicationAuthenticationMethod.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteApplicationAuthenticationMethod

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplicationAuthenticationMethod(DeleteApplicationAuthenticationMethodOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteApplicationAuthenticationMethodError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationAuthenticationMethodOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationAuthenticationMethod/DeleteApplicationAuthenticationMethodOperationRequest.cs` |
| `XAmzTargetDeleteApplicationAuthenticationMethod` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDeleteApplicationAuthenticationMethod.cs` |
| `DeleteApplicationAuthenticationMethodError` | `src/AmazonIamIdentityCenter/Errors/DeleteApplicationAuthenticationMethodError.cs` |

### GetApplicationAuthenticationMethod

- **Auth**: `options.Sigv4`
- **Signature**: `GetApplicationAuthenticationMethod(GetApplicationAuthenticationMethodOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetApplicationAuthenticationMethodError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApplicationAuthenticationMethodOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationAuthenticationMethod/GetApplicationAuthenticationMethodOperationRequest.cs` |
| `XAmzTargetGetApplicationAuthenticationMethod` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetGetApplicationAuthenticationMethod.cs` |
| `GetApplicationAuthenticationMethodError` | `src/AmazonIamIdentityCenter/Errors/GetApplicationAuthenticationMethodError.cs` |

### ListApplicationAuthenticationMethods

- **Auth**: `options.Sigv4`
- **Signature**: `ListApplicationAuthenticationMethods(ListApplicationAuthenticationMethodsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListApplicationAuthenticationMethodsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationAuthenticationMethodsOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationAuthenticationMethod/ListApplicationAuthenticationMethodsOperationRequest.cs` |
| `XAmzTargetListApplicationAuthenticationMethods` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListApplicationAuthenticationMethods.cs` |
| `ListApplicationAuthenticationMethodsError` | `src/AmazonIamIdentityCenter/Errors/ListApplicationAuthenticationMethodsError.cs` |

### PutApplicationAuthenticationMethod

- **Auth**: `options.Sigv4`
- **Signature**: `PutApplicationAuthenticationMethod(PutApplicationAuthenticationMethodOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutApplicationAuthenticationMethodError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutApplicationAuthenticationMethodOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationAuthenticationMethod/PutApplicationAuthenticationMethodOperationRequest.cs` |
| `XAmzTargetAwsSingleSignOnApplicationAuthenticationMethodApi` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetAwsSingleSignOnApplicationAuthenticationMethodApi.cs` |
| `PutApplicationAuthenticationMethodError` | `src/AmazonIamIdentityCenter/Errors/PutApplicationAuthenticationMethodError.cs` |

