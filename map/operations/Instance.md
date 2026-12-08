<!-- Generated file — do not edit; regenerated with the SDK. -->

# Instance — operations

Accessor: `client.Instance` · Source: `src/AmazonIamIdentityCenter/Api/Instance.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateInstance

- **Auth**: `options.Sigv4`
- **Signature**: `CreateInstance(CreateInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateInstanceOperationRequest` | `src/AmazonIamIdentityCenter/Requests/Instance/CreateInstanceOperationRequest.cs` |
| `XAmzTargetAwsSingleSignOnInstanceApi` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetAwsSingleSignOnInstanceApi.cs` |
| `CreateInstanceError` | `src/AmazonIamIdentityCenter/Errors/CreateInstanceError.cs` |

### DeleteInstance

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteInstance(DeleteInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteInstanceOperationRequest` | `src/AmazonIamIdentityCenter/Requests/Instance/DeleteInstanceOperationRequest.cs` |
| `XAmzTargetDeleteInstance` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDeleteInstance.cs` |
| `DeleteInstanceError` | `src/AmazonIamIdentityCenter/Errors/DeleteInstanceError.cs` |

### DescribeInstance

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInstance(DescribeInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeInstanceOperationRequest` | `src/AmazonIamIdentityCenter/Requests/Instance/DescribeInstanceOperationRequest.cs` |
| `XAmzTargetDescribeInstance` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDescribeInstance.cs` |
| `DescribeInstanceError` | `src/AmazonIamIdentityCenter/Errors/DescribeInstanceError.cs` |

### ListInstances2

- **Auth**: `options.Sigv4`
- **Signature**: `ListInstances2(ListInstances2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListInstances2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInstances2Request` | `src/AmazonIamIdentityCenter/Requests/Instance/ListInstances2Request.cs` |
| `XAmzTargetListInstances` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListInstances.cs` |
| `ListInstances2Error` | `src/AmazonIamIdentityCenter/Errors/ListInstances2Error.cs` |

### UpdateInstance

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateInstance(UpdateInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateInstanceOperationRequest` | `src/AmazonIamIdentityCenter/Requests/Instance/UpdateInstanceOperationRequest.cs` |
| `XAmzTargetUpdateInstance` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetUpdateInstance.cs` |
| `UpdateInstanceError` | `src/AmazonIamIdentityCenter/Errors/UpdateInstanceError.cs` |

