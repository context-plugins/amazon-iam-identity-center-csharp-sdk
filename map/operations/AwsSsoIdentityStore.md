<!-- Generated file — do not edit; regenerated with the SDK. -->

# AwsSsoIdentityStore — operations

Accessor: `client.AwsSsoIdentityStore` · Source: `src/AmazonIamIdentityCenter/Api/AwsSsoIdentityStore.cs` · 19 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateGroup

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateGroup(CreateGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGroupOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/CreateGroupOperationRequest.cs` |
| `XAmzTargetCreateGroup` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetCreateGroup.cs` |
| `CreateGroupError` | `src/AmazonIamIdentityCenter/Errors/CreateGroupError.cs` |

### CreateGroupMembership

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateGroupMembership(CreateGroupMembershipOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateGroupMembershipError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGroupMembershipOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/CreateGroupMembershipOperationRequest.cs` |
| `XAmzTargetCreateGroupMembership` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetCreateGroupMembership.cs` |
| `CreateGroupMembershipError` | `src/AmazonIamIdentityCenter/Errors/CreateGroupMembershipError.cs` |

### CreateUser

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateUser(CreateUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateUserOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/CreateUserOperationRequest.cs` |
| `XAmzTargetCreateUser` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetCreateUser.cs` |
| `CreateUserError` | `src/AmazonIamIdentityCenter/Errors/CreateUserError.cs` |

### DeleteGroup

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGroup(DeleteGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGroupOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/DeleteGroupOperationRequest.cs` |
| `XAmzTargetDeleteGroup` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDeleteGroup.cs` |
| `DeleteGroupError` | `src/AmazonIamIdentityCenter/Errors/DeleteGroupError.cs` |

### DeleteGroupMembership

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGroupMembership(DeleteGroupMembershipOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteGroupMembershipError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGroupMembershipOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/DeleteGroupMembershipOperationRequest.cs` |
| `XAmzTargetDeleteGroupMembership` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDeleteGroupMembership.cs` |
| `DeleteGroupMembershipError` | `src/AmazonIamIdentityCenter/Errors/DeleteGroupMembershipError.cs` |

### DeleteUser

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteUser(DeleteUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUserOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/DeleteUserOperationRequest.cs` |
| `XAmzTargetDeleteUser` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDeleteUser.cs` |
| `DeleteUserError` | `src/AmazonIamIdentityCenter/Errors/DeleteUserError.cs` |

### DescribeGroup

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGroup(DescribeGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGroupOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/DescribeGroupOperationRequest.cs` |
| `XAmzTargetDescribeGroup` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDescribeGroup.cs` |
| `DescribeGroupError` | `src/AmazonIamIdentityCenter/Errors/DescribeGroupError.cs` |

### DescribeGroupMembership

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGroupMembership(DescribeGroupMembershipOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeGroupMembershipError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGroupMembershipOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/DescribeGroupMembershipOperationRequest.cs` |
| `XAmzTargetDescribeGroupMembership` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDescribeGroupMembership.cs` |
| `DescribeGroupMembershipError` | `src/AmazonIamIdentityCenter/Errors/DescribeGroupMembershipError.cs` |

### DescribeUser

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeUser(DescribeUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeUserOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/DescribeUserOperationRequest.cs` |
| `XAmzTargetDescribeUser` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDescribeUser.cs` |
| `DescribeUserError` | `src/AmazonIamIdentityCenter/Errors/DescribeUserError.cs` |

### GetGroupId

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetGroupId(GetGroupIdOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetGroupIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGroupIdOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/GetGroupIdOperationRequest.cs` |
| `XAmzTargetGetGroupId` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetGetGroupId.cs` |
| `GetGroupIdError` | `src/AmazonIamIdentityCenter/Errors/GetGroupIdError.cs` |

### GetGroupMembershipId

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetGroupMembershipId(GetGroupMembershipIdOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetGroupMembershipIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGroupMembershipIdOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/GetGroupMembershipIdOperationRequest.cs` |
| `XAmzTargetGetGroupMembershipId` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetGetGroupMembershipId.cs` |
| `GetGroupMembershipIdError` | `src/AmazonIamIdentityCenter/Errors/GetGroupMembershipIdError.cs` |

### GetUserId

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetUserId(GetUserIdOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetUserIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUserIdOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/GetUserIdOperationRequest.cs` |
| `XAmzTargetGetUserId` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetGetUserId.cs` |
| `GetUserIdError` | `src/AmazonIamIdentityCenter/Errors/GetUserIdError.cs` |

### IsMemberInGroups

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `IsMemberInGroups(IsMemberInGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<IsMemberInGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IsMemberInGroupsOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/IsMemberInGroupsOperationRequest.cs` |
| `XAmzTargetAwsSingleSignOnAwsSsoIdentityStoreApi` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetAwsSingleSignOnAwsSsoIdentityStoreApi.cs` |
| `IsMemberInGroupsError` | `src/AmazonIamIdentityCenter/Errors/IsMemberInGroupsError.cs` |

### ListGroupMemberships

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListGroupMemberships(ListGroupMembershipsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListGroupMembershipsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroupMembershipsOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/ListGroupMembershipsOperationRequest.cs` |
| `XAmzTargetListGroupMemberships` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListGroupMemberships.cs` |
| `ListGroupMembershipsError` | `src/AmazonIamIdentityCenter/Errors/ListGroupMembershipsError.cs` |

### ListGroupMembershipsForMember

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListGroupMembershipsForMember(ListGroupMembershipsForMemberOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListGroupMembershipsForMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroupMembershipsForMemberOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/ListGroupMembershipsForMemberOperationRequest.cs` |
| `XAmzTargetListGroupMembershipsForMember` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListGroupMembershipsForMember.cs` |
| `ListGroupMembershipsForMemberError` | `src/AmazonIamIdentityCenter/Errors/ListGroupMembershipsForMemberError.cs` |

### ListGroups

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListGroups(ListGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroupsOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/ListGroupsOperationRequest.cs` |
| `XAmzTargetListGroups` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListGroups.cs` |
| `ListGroupsError` | `src/AmazonIamIdentityCenter/Errors/ListGroupsError.cs` |

### ListUsers

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListUsers(ListUsersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListUsersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUsersOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/ListUsersOperationRequest.cs` |
| `XAmzTargetListUsers` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListUsers.cs` |
| `ListUsersError` | `src/AmazonIamIdentityCenter/Errors/ListUsersError.cs` |

### UpdateGroup

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGroup(UpdateGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGroupOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/UpdateGroupOperationRequest.cs` |
| `XAmzTargetUpdateGroup` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetUpdateGroup.cs` |
| `UpdateGroupError` | `src/AmazonIamIdentityCenter/Errors/UpdateGroupError.cs` |

### UpdateUser

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateUser(UpdateUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateUserOperationRequest` | `src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/UpdateUserOperationRequest.cs` |
| `XAmzTargetUpdateUser` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetUpdateUser.cs` |
| `UpdateUserError` | `src/AmazonIamIdentityCenter/Errors/UpdateUserError.cs` |

