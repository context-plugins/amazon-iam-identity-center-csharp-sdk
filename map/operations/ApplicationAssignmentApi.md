<!-- Generated file — do not edit; regenerated with the SDK. -->

# ApplicationAssignmentApi — operations

Accessor: `client.ApplicationAssignmentApi` · Source: `src/AmazonIamIdentityCenter/Api/ApplicationAssignmentApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateApplicationAssignment

- **Auth**: `options.Sigv4`
- **Signature**: `CreateApplicationAssignment(CreateApplicationAssignmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateApplicationAssignmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApplicationAssignmentOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationAssignmentApi/CreateApplicationAssignmentOperationRequest.cs` |
| `XAmzTargetAwsSingleSignOnApplicationAssignmentApi` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetAwsSingleSignOnApplicationAssignmentApi.cs` |
| `CreateApplicationAssignmentError` | `src/AmazonIamIdentityCenter/Errors/CreateApplicationAssignmentError.cs` |

### DeleteApplicationAssignment

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplicationAssignment(DeleteApplicationAssignmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteApplicationAssignmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationAssignmentOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationAssignmentApi/DeleteApplicationAssignmentOperationRequest.cs` |
| `XAmzTargetDeleteApplicationAssignment` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDeleteApplicationAssignment.cs` |
| `DeleteApplicationAssignmentError` | `src/AmazonIamIdentityCenter/Errors/DeleteApplicationAssignmentError.cs` |

### DescribeApplicationAssignment

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeApplicationAssignment(DescribeApplicationAssignmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeApplicationAssignmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeApplicationAssignmentOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationAssignmentApi/DescribeApplicationAssignmentOperationRequest.cs` |
| `XAmzTargetDescribeApplicationAssignment` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDescribeApplicationAssignment.cs` |
| `DescribeApplicationAssignmentError` | `src/AmazonIamIdentityCenter/Errors/DescribeApplicationAssignmentError.cs` |

### ListApplicationAssignments

- **Auth**: `options.Sigv4`
- **Signature**: `ListApplicationAssignments(ListApplicationAssignmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListApplicationAssignmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationAssignmentsOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationAssignmentApi/ListApplicationAssignmentsOperationRequest.cs` |
| `XAmzTargetListApplicationAssignments` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListApplicationAssignments.cs` |
| `ListApplicationAssignmentsError` | `src/AmazonIamIdentityCenter/Errors/ListApplicationAssignmentsError.cs` |

### ListApplicationAssignmentsForPrincipal

- **Auth**: `options.Sigv4`
- **Signature**: `ListApplicationAssignmentsForPrincipal(ListApplicationAssignmentsForPrincipalOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListApplicationAssignmentsForPrincipalError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationAssignmentsForPrincipalOperationRequest` | `src/AmazonIamIdentityCenter/Requests/ApplicationAssignmentApi/ListApplicationAssignmentsForPrincipalOperationRequest.cs` |
| `XAmzTargetListApplicationAssignmentsForPrincipal` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListApplicationAssignmentsForPrincipal.cs` |
| `ListApplicationAssignmentsForPrincipalError` | `src/AmazonIamIdentityCenter/Errors/ListApplicationAssignmentsForPrincipalError.cs` |

