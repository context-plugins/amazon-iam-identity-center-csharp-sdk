<!-- Generated file — do not edit; regenerated with the SDK. -->

# AwsSingleSignOnAdmin — operations

Accessor: `client.AwsSingleSignOnAdmin` · Source: `src/AmazonIamIdentityCenter/Api/AwsSingleSignOnAdmin.cs` · 37 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachCustomerManagedPolicyReferenceToPermissionSet

- **Auth**: `options.Sigv4`
- **Signature**: `AttachCustomerManagedPolicyReferenceToPermissionSet(AttachCustomerManagedPolicyReferenceToPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AttachCustomerManagedPolicyReferenceToPermissionSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachCustomerManagedPolicyReferenceToPermissionSetOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/AttachCustomerManagedPolicyReferenceToPermissionSetOperationRequest.cs` |
| `XAmzTargetAwsSingleSignOnAwsSingleSignOnAdminApi` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetAwsSingleSignOnAwsSingleSignOnAdminApi.cs` |
| `AttachCustomerManagedPolicyReferenceToPermissionSetError` | `src/AmazonIamIdentityCenter/Errors/AttachCustomerManagedPolicyReferenceToPermissionSetError.cs` |

### AttachManagedPolicyToPermissionSet

- **Auth**: `options.Sigv4`
- **Signature**: `AttachManagedPolicyToPermissionSet(AttachManagedPolicyToPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AttachManagedPolicyToPermissionSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachManagedPolicyToPermissionSetOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/AttachManagedPolicyToPermissionSetOperationRequest.cs` |
| `XAmzTargetAttachManagedPolicyToPermissionSet` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetAttachManagedPolicyToPermissionSet.cs` |
| `AttachManagedPolicyToPermissionSetError` | `src/AmazonIamIdentityCenter/Errors/AttachManagedPolicyToPermissionSetError.cs` |

### CreateAccountAssignment

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAccountAssignment(CreateAccountAssignmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateAccountAssignmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAccountAssignmentOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/CreateAccountAssignmentOperationRequest.cs` |
| `XAmzTargetCreateAccountAssignment` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetCreateAccountAssignment.cs` |
| `CreateAccountAssignmentError` | `src/AmazonIamIdentityCenter/Errors/CreateAccountAssignmentError.cs` |

### CreateInstanceAccessControlAttributeConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateInstanceAccessControlAttributeConfiguration(CreateInstanceAccessControlAttributeConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateInstanceAccessControlAttributeConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateInstanceAccessControlAttributeConfigurationOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/CreateInstanceAccessControlAttributeConfigurationOperationRequest.cs` |
| `XAmzTargetCreateInstanceAccessControlAttributeConfiguration` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetCreateInstanceAccessControlAttributeConfiguration.cs` |
| `CreateInstanceAccessControlAttributeConfigurationError` | `src/AmazonIamIdentityCenter/Errors/CreateInstanceAccessControlAttributeConfigurationError.cs` |

### CreatePermissionSet

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePermissionSet(CreatePermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreatePermissionSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePermissionSetOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/CreatePermissionSetOperationRequest.cs` |
| `XAmzTargetCreatePermissionSet` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetCreatePermissionSet.cs` |
| `CreatePermissionSetError` | `src/AmazonIamIdentityCenter/Errors/CreatePermissionSetError.cs` |

### DeleteAccountAssignment

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAccountAssignment(DeleteAccountAssignmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteAccountAssignmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccountAssignmentOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DeleteAccountAssignmentOperationRequest.cs` |
| `XAmzTargetDeleteAccountAssignment` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDeleteAccountAssignment.cs` |
| `DeleteAccountAssignmentError` | `src/AmazonIamIdentityCenter/Errors/DeleteAccountAssignmentError.cs` |

### DeleteInlinePolicyFromPermissionSet

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteInlinePolicyFromPermissionSet(DeleteInlinePolicyFromPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteInlinePolicyFromPermissionSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteInlinePolicyFromPermissionSetOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DeleteInlinePolicyFromPermissionSetOperationRequest.cs` |
| `XAmzTargetDeleteInlinePolicyFromPermissionSet` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDeleteInlinePolicyFromPermissionSet.cs` |
| `DeleteInlinePolicyFromPermissionSetError` | `src/AmazonIamIdentityCenter/Errors/DeleteInlinePolicyFromPermissionSetError.cs` |

### DeleteInstanceAccessControlAttributeConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteInstanceAccessControlAttributeConfiguration(DeleteInstanceAccessControlAttributeConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteInstanceAccessControlAttributeConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteInstanceAccessControlAttributeConfigurationOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DeleteInstanceAccessControlAttributeConfigurationOperationRequest.cs` |
| `XAmzTargetDeleteInstanceAccessControlAttributeConfiguration` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDeleteInstanceAccessControlAttributeConfiguration.cs` |
| `DeleteInstanceAccessControlAttributeConfigurationError` | `src/AmazonIamIdentityCenter/Errors/DeleteInstanceAccessControlAttributeConfigurationError.cs` |

### DeletePermissionSet

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePermissionSet(DeletePermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeletePermissionSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePermissionSetOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DeletePermissionSetOperationRequest.cs` |
| `XAmzTargetDeletePermissionSet` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDeletePermissionSet.cs` |
| `DeletePermissionSetError` | `src/AmazonIamIdentityCenter/Errors/DeletePermissionSetError.cs` |

### DeletePermissionsBoundaryFromPermissionSet

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePermissionsBoundaryFromPermissionSet(DeletePermissionsBoundaryFromPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeletePermissionsBoundaryFromPermissionSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePermissionsBoundaryFromPermissionSetOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DeletePermissionsBoundaryFromPermissionSetOperationRequest.cs` |
| `XAmzTargetDeletePermissionsBoundaryFromPermissionSet` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDeletePermissionsBoundaryFromPermissionSet.cs` |
| `DeletePermissionsBoundaryFromPermissionSetError` | `src/AmazonIamIdentityCenter/Errors/DeletePermissionsBoundaryFromPermissionSetError.cs` |

### DescribeAccountAssignmentCreationStatus

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAccountAssignmentCreationStatus(DescribeAccountAssignmentCreationStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeAccountAssignmentCreationStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAccountAssignmentCreationStatusOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DescribeAccountAssignmentCreationStatusOperationRequest.cs` |
| `XAmzTargetDescribeAccountAssignmentCreationStatus` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDescribeAccountAssignmentCreationStatus.cs` |
| `DescribeAccountAssignmentCreationStatusError` | `src/AmazonIamIdentityCenter/Errors/DescribeAccountAssignmentCreationStatusError.cs` |

### DescribeAccountAssignmentDeletionStatus

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAccountAssignmentDeletionStatus(DescribeAccountAssignmentDeletionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeAccountAssignmentDeletionStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAccountAssignmentDeletionStatusOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DescribeAccountAssignmentDeletionStatusOperationRequest.cs` |
| `XAmzTargetDescribeAccountAssignmentDeletionStatus` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDescribeAccountAssignmentDeletionStatus.cs` |
| `DescribeAccountAssignmentDeletionStatusError` | `src/AmazonIamIdentityCenter/Errors/DescribeAccountAssignmentDeletionStatusError.cs` |

### DescribeInstanceAccessControlAttributeConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInstanceAccessControlAttributeConfiguration(DescribeInstanceAccessControlAttributeConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeInstanceAccessControlAttributeConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeInstanceAccessControlAttributeConfigurationOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DescribeInstanceAccessControlAttributeConfigurationOperationRequest.cs` |
| `XAmzTargetDescribeInstanceAccessControlAttributeConfiguration` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDescribeInstanceAccessControlAttributeConfiguration.cs` |
| `DescribeInstanceAccessControlAttributeConfigurationError` | `src/AmazonIamIdentityCenter/Errors/DescribeInstanceAccessControlAttributeConfigurationError.cs` |

### DescribePermissionSet

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePermissionSet(DescribePermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribePermissionSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePermissionSetOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DescribePermissionSetOperationRequest.cs` |
| `XAmzTargetDescribePermissionSet` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDescribePermissionSet.cs` |
| `DescribePermissionSetError` | `src/AmazonIamIdentityCenter/Errors/DescribePermissionSetError.cs` |

### DescribePermissionSetProvisioningStatus

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePermissionSetProvisioningStatus(DescribePermissionSetProvisioningStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribePermissionSetProvisioningStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePermissionSetProvisioningStatusOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DescribePermissionSetProvisioningStatusOperationRequest.cs` |
| `XAmzTargetDescribePermissionSetProvisioningStatus` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDescribePermissionSetProvisioningStatus.cs` |
| `DescribePermissionSetProvisioningStatusError` | `src/AmazonIamIdentityCenter/Errors/DescribePermissionSetProvisioningStatusError.cs` |

### DetachCustomerManagedPolicyReferenceFromPermissionSet

- **Auth**: `options.Sigv4`
- **Signature**: `DetachCustomerManagedPolicyReferenceFromPermissionSet(DetachCustomerManagedPolicyReferenceFromPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DetachCustomerManagedPolicyReferenceFromPermissionSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachCustomerManagedPolicyReferenceFromPermissionSetOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DetachCustomerManagedPolicyReferenceFromPermissionSetOperationRequest.cs` |
| `XAmzTargetDetachCustomerManagedPolicyReferenceFromPermissionSet` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDetachCustomerManagedPolicyReferenceFromPermissionSet.cs` |
| `DetachCustomerManagedPolicyReferenceFromPermissionSetError` | `src/AmazonIamIdentityCenter/Errors/DetachCustomerManagedPolicyReferenceFromPermissionSetError.cs` |

### DetachManagedPolicyFromPermissionSet

- **Auth**: `options.Sigv4`
- **Signature**: `DetachManagedPolicyFromPermissionSet(DetachManagedPolicyFromPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DetachManagedPolicyFromPermissionSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachManagedPolicyFromPermissionSetOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DetachManagedPolicyFromPermissionSetOperationRequest.cs` |
| `XAmzTargetDetachManagedPolicyFromPermissionSet` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDetachManagedPolicyFromPermissionSet.cs` |
| `DetachManagedPolicyFromPermissionSetError` | `src/AmazonIamIdentityCenter/Errors/DetachManagedPolicyFromPermissionSetError.cs` |

### GetInlinePolicyForPermissionSet

- **Auth**: `options.Sigv4`
- **Signature**: `GetInlinePolicyForPermissionSet(GetInlinePolicyForPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetInlinePolicyForPermissionSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInlinePolicyForPermissionSetOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/GetInlinePolicyForPermissionSetOperationRequest.cs` |
| `XAmzTargetGetInlinePolicyForPermissionSet` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetGetInlinePolicyForPermissionSet.cs` |
| `GetInlinePolicyForPermissionSetError` | `src/AmazonIamIdentityCenter/Errors/GetInlinePolicyForPermissionSetError.cs` |

### GetPermissionsBoundaryForPermissionSet

- **Auth**: `options.Sigv4`
- **Signature**: `GetPermissionsBoundaryForPermissionSet(GetPermissionsBoundaryForPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetPermissionsBoundaryForPermissionSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPermissionsBoundaryForPermissionSetOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/GetPermissionsBoundaryForPermissionSetOperationRequest.cs` |
| `XAmzTargetGetPermissionsBoundaryForPermissionSet` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetGetPermissionsBoundaryForPermissionSet.cs` |
| `GetPermissionsBoundaryForPermissionSetError` | `src/AmazonIamIdentityCenter/Errors/GetPermissionsBoundaryForPermissionSetError.cs` |

### ListAccountAssignmentCreationStatus

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccountAssignmentCreationStatus(ListAccountAssignmentCreationStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAccountAssignmentCreationStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccountAssignmentCreationStatusOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListAccountAssignmentCreationStatusOperationRequest.cs` |
| `XAmzTargetListAccountAssignmentCreationStatus` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListAccountAssignmentCreationStatus.cs` |
| `ListAccountAssignmentCreationStatusError` | `src/AmazonIamIdentityCenter/Errors/ListAccountAssignmentCreationStatusError.cs` |

### ListAccountAssignmentDeletionStatus

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccountAssignmentDeletionStatus(ListAccountAssignmentDeletionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAccountAssignmentDeletionStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccountAssignmentDeletionStatusOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListAccountAssignmentDeletionStatusOperationRequest.cs` |
| `XAmzTargetListAccountAssignmentDeletionStatus` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListAccountAssignmentDeletionStatus.cs` |
| `ListAccountAssignmentDeletionStatusError` | `src/AmazonIamIdentityCenter/Errors/ListAccountAssignmentDeletionStatusError.cs` |

### ListAccountAssignments

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccountAssignments(ListAccountAssignmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAccountAssignmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccountAssignmentsOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListAccountAssignmentsOperationRequest.cs` |
| `XAmzTargetListAccountAssignments` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListAccountAssignments.cs` |
| `ListAccountAssignmentsError` | `src/AmazonIamIdentityCenter/Errors/ListAccountAssignmentsError.cs` |

### ListAccountsForProvisionedPermissionSet

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccountsForProvisionedPermissionSet(ListAccountsForProvisionedPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAccountsForProvisionedPermissionSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccountsForProvisionedPermissionSetOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListAccountsForProvisionedPermissionSetOperationRequest.cs` |
| `XAmzTargetListAccountsForProvisionedPermissionSet` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListAccountsForProvisionedPermissionSet.cs` |
| `ListAccountsForProvisionedPermissionSetError` | `src/AmazonIamIdentityCenter/Errors/ListAccountsForProvisionedPermissionSetError.cs` |

### ListCustomerManagedPolicyReferencesInPermissionSet

- **Auth**: `options.Sigv4`
- **Signature**: `ListCustomerManagedPolicyReferencesInPermissionSet(ListCustomerManagedPolicyReferencesInPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListCustomerManagedPolicyReferencesInPermissionSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCustomerManagedPolicyReferencesInPermissionSetOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListCustomerManagedPolicyReferencesInPermissionSetOperationRequest.cs` |
| `XAmzTargetListCustomerManagedPolicyReferencesInPermissionSet` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListCustomerManagedPolicyReferencesInPermissionSet.cs` |
| `ListCustomerManagedPolicyReferencesInPermissionSetError` | `src/AmazonIamIdentityCenter/Errors/ListCustomerManagedPolicyReferencesInPermissionSetError.cs` |

### ListInstances

- **Auth**: `options.Sigv4`
- **Signature**: `ListInstances(ListInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInstancesOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListInstancesOperationRequest.cs` |
| `XAmzTargetListInstances` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListInstances.cs` |
| `ListInstancesError` | `src/AmazonIamIdentityCenter/Errors/ListInstancesError.cs` |

### ListManagedPoliciesInPermissionSet

- **Auth**: `options.Sigv4`
- **Signature**: `ListManagedPoliciesInPermissionSet(ListManagedPoliciesInPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListManagedPoliciesInPermissionSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListManagedPoliciesInPermissionSetOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListManagedPoliciesInPermissionSetOperationRequest.cs` |
| `XAmzTargetListManagedPoliciesInPermissionSet` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListManagedPoliciesInPermissionSet.cs` |
| `ListManagedPoliciesInPermissionSetError` | `src/AmazonIamIdentityCenter/Errors/ListManagedPoliciesInPermissionSetError.cs` |

### ListPermissionSetProvisioningStatus

- **Auth**: `options.Sigv4`
- **Signature**: `ListPermissionSetProvisioningStatus(ListPermissionSetProvisioningStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListPermissionSetProvisioningStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPermissionSetProvisioningStatusOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListPermissionSetProvisioningStatusOperationRequest.cs` |
| `XAmzTargetListPermissionSetProvisioningStatus` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListPermissionSetProvisioningStatus.cs` |
| `ListPermissionSetProvisioningStatusError` | `src/AmazonIamIdentityCenter/Errors/ListPermissionSetProvisioningStatusError.cs` |

### ListPermissionSets

- **Auth**: `options.Sigv4`
- **Signature**: `ListPermissionSets(ListPermissionSetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListPermissionSetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPermissionSetsOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListPermissionSetsOperationRequest.cs` |
| `XAmzTargetListPermissionSets` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListPermissionSets.cs` |
| `ListPermissionSetsError` | `src/AmazonIamIdentityCenter/Errors/ListPermissionSetsError.cs` |

### ListPermissionSetsProvisionedToAccount

- **Auth**: `options.Sigv4`
- **Signature**: `ListPermissionSetsProvisionedToAccount(ListPermissionSetsProvisionedToAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListPermissionSetsProvisionedToAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPermissionSetsProvisionedToAccountOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListPermissionSetsProvisionedToAccountOperationRequest.cs` |
| `XAmzTargetListPermissionSetsProvisionedToAccount` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListPermissionSetsProvisionedToAccount.cs` |
| `ListPermissionSetsProvisionedToAccountError` | `src/AmazonIamIdentityCenter/Errors/ListPermissionSetsProvisionedToAccountError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListTagsForResourceOperationRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonIamIdentityCenter/Errors/ListTagsForResourceError.cs` |

### ProvisionPermissionSet

- **Auth**: `options.Sigv4`
- **Signature**: `ProvisionPermissionSet(ProvisionPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ProvisionPermissionSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ProvisionPermissionSetOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ProvisionPermissionSetOperationRequest.cs` |
| `XAmzTargetProvisionPermissionSet` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetProvisionPermissionSet.cs` |
| `ProvisionPermissionSetError` | `src/AmazonIamIdentityCenter/Errors/ProvisionPermissionSetError.cs` |

### PutInlinePolicyToPermissionSet

- **Auth**: `options.Sigv4`
- **Signature**: `PutInlinePolicyToPermissionSet(PutInlinePolicyToPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutInlinePolicyToPermissionSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutInlinePolicyToPermissionSetOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/PutInlinePolicyToPermissionSetOperationRequest.cs` |
| `XAmzTargetPutInlinePolicyToPermissionSet` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetPutInlinePolicyToPermissionSet.cs` |
| `PutInlinePolicyToPermissionSetError` | `src/AmazonIamIdentityCenter/Errors/PutInlinePolicyToPermissionSetError.cs` |

### PutPermissionsBoundaryToPermissionSet

- **Auth**: `options.Sigv4`
- **Signature**: `PutPermissionsBoundaryToPermissionSet(PutPermissionsBoundaryToPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutPermissionsBoundaryToPermissionSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutPermissionsBoundaryToPermissionSetOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/PutPermissionsBoundaryToPermissionSetOperationRequest.cs` |
| `XAmzTargetPutPermissionsBoundaryToPermissionSet` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetPutPermissionsBoundaryToPermissionSet.cs` |
| `PutPermissionsBoundaryToPermissionSetError` | `src/AmazonIamIdentityCenter/Errors/PutPermissionsBoundaryToPermissionSetError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonIamIdentityCenter/Errors/TagResourceError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonIamIdentityCenter/Errors/UntagResourceError.cs` |

### UpdateInstanceAccessControlAttributeConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateInstanceAccessControlAttributeConfiguration(UpdateInstanceAccessControlAttributeConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateInstanceAccessControlAttributeConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateInstanceAccessControlAttributeConfigurationOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/UpdateInstanceAccessControlAttributeConfigurationOperationRequest.cs` |
| `XAmzTargetUpdateInstanceAccessControlAttributeConfiguration` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetUpdateInstanceAccessControlAttributeConfiguration.cs` |
| `UpdateInstanceAccessControlAttributeConfigurationError` | `src/AmazonIamIdentityCenter/Errors/UpdateInstanceAccessControlAttributeConfigurationError.cs` |

### UpdatePermissionSet

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePermissionSet(UpdatePermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdatePermissionSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePermissionSetOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/UpdatePermissionSetOperationRequest.cs` |
| `XAmzTargetUpdatePermissionSet` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetUpdatePermissionSet.cs` |
| `UpdatePermissionSetError` | `src/AmazonIamIdentityCenter/Errors/UpdatePermissionSetError.cs` |

