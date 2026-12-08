<!-- Generated file — do not edit; regenerated with the SDK. -->

# ApplicationApi — operations

Accessor: `client.ApplicationApi` · Source: `src/AmazonIamIdentityCenter/Api/ApplicationApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateApplication

- **Auth**: `options.Sigv4`
- **Signature**: `CreateApplication(CreateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApplicationOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationApi/CreateApplicationOperationRequest.cs` |
| `XAmzTargetAwsSingleSignOnApplicationApi` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetAwsSingleSignOnApplicationApi.cs` |
| `CreateApplicationError` | `src/AmazonIamIdentityCenter/Errors/CreateApplicationError.cs` |

### DeleteApplication

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplication(DeleteApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationApi/DeleteApplicationOperationRequest.cs` |
| `XAmzTargetDeleteApplication` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDeleteApplication.cs` |
| `DeleteApplicationError` | `src/AmazonIamIdentityCenter/Errors/DeleteApplicationError.cs` |

### DescribeApplication

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeApplication(DescribeApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeApplicationOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationApi/DescribeApplicationOperationRequest.cs` |
| `XAmzTargetDescribeApplication` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDescribeApplication.cs` |
| `DescribeApplicationError` | `src/AmazonIamIdentityCenter/Errors/DescribeApplicationError.cs` |

### ListApplications

- **Auth**: `options.Sigv4`
- **Signature**: `ListApplications(ListApplicationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListApplicationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationsOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationApi/ListApplicationsOperationRequest.cs` |
| `XAmzTargetListApplications` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListApplications.cs` |
| `ListApplicationsError` | `src/AmazonIamIdentityCenter/Errors/ListApplicationsError.cs` |

### UpdateApplication

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApplication(UpdateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApplicationOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationApi/UpdateApplicationOperationRequest.cs` |
| `XAmzTargetUpdateApplication` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetUpdateApplication.cs` |
| `UpdateApplicationError` | `src/AmazonIamIdentityCenter/Errors/UpdateApplicationError.cs` |

