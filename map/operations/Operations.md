<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonIamIdentityCenter/Api/Operations.cs` · 17 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateToken

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateToken(CreateTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateTokenResponse`
- **Error**: `ApiException<CreateTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetOidcAccessDeniedException([NotNullWhen(true)] out OidcAccessDeniedException? value)` [400] · `TryGetInvalidClientException([NotNullWhen(true)] out InvalidClientException? value)` [401] · `TryGetOidcInternalServerException([NotNullWhen(true)] out OidcInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTokenRequest` | `src/AmazonIamIdentityCenter/Requests/Operations/CreateTokenRequest.cs` |
| `TokenRequest` | `src/AmazonIamIdentityCenter/Models/TokenRequest.cs` |
| `CreateTokenResponse` | `src/AmazonIamIdentityCenter/Models/CreateTokenResponse.cs` |
| `CreateTokenError` | `src/AmazonIamIdentityCenter/Errors/CreateTokenError.cs` |
| `OidcAccessDeniedException` | `src/AmazonIamIdentityCenter/Models/OidcAccessDeniedException.cs` |
| `InvalidClientException` | `src/AmazonIamIdentityCenter/Models/InvalidClientException.cs` |
| `OidcInternalServerException` | `src/AmazonIamIdentityCenter/Models/OidcInternalServerException.cs` |

### CreateTokenWithIam

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateTokenWithIam(CreateTokenWithIamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateTokenWithIamResponse`
- **Error**: `ApiException<CreateTokenWithIamError>` — **Case A (typed)**
- **Error accessors**: `TryGetOidcAccessDeniedException([NotNullWhen(true)] out OidcAccessDeniedException? value)` [400] · `TryGetInvalidClientException([NotNullWhen(true)] out InvalidClientException? value)` [401] · `TryGetOidcInternalServerException([NotNullWhen(true)] out OidcInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTokenWithIamRequest` | `src/AmazonIamIdentityCenter/Requests/Operations/CreateTokenWithIamRequest.cs` |
| `TokenAwsIamTRequest` | `src/AmazonIamIdentityCenter/Models/TokenAwsIamTRequest.cs` |
| `CreateTokenWithIamResponse` | `src/AmazonIamIdentityCenter/Models/CreateTokenWithIamResponse.cs` |
| `CreateTokenWithIamError` | `src/AmazonIamIdentityCenter/Errors/CreateTokenWithIamError.cs` |
| `OidcAccessDeniedException` | `src/AmazonIamIdentityCenter/Models/OidcAccessDeniedException.cs` |
| `InvalidClientException` | `src/AmazonIamIdentityCenter/Models/InvalidClientException.cs` |
| `OidcInternalServerException` | `src/AmazonIamIdentityCenter/Models/OidcInternalServerException.cs` |

### DescribeApplicationProvider

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeApplicationProvider(DescribeApplicationProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeApplicationProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeApplicationProviderOperationRequest` | `src/AmazonIamIdentityCenter/Requests/Operations/DescribeApplicationProviderOperationRequest.cs` |
| `XAmzTargetDescribeApplicationProvider` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDescribeApplicationProvider.cs` |
| `DescribeApplicationProviderError` | `src/AmazonIamIdentityCenter/Errors/DescribeApplicationProviderError.cs` |

### GetApplicationAssignmentConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetApplicationAssignmentConfiguration(GetApplicationAssignmentConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetApplicationAssignmentConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApplicationAssignmentConfigurationOperationRequest` | `src/AmazonIamIdentityCenter/Requests/Operations/GetApplicationAssignmentConfigurationOperationRequest.cs` |
| `XAmzTargetGetApplicationAssignmentConfiguration` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetGetApplicationAssignmentConfiguration.cs` |
| `GetApplicationAssignmentConfigurationError` | `src/AmazonIamIdentityCenter/Errors/GetApplicationAssignmentConfigurationError.cs` |

### GetApplicationSessionConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetApplicationSessionConfiguration(GetApplicationSessionConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetApplicationSessionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApplicationSessionConfigurationOperationRequest` | `src/AmazonIamIdentityCenter/Requests/Operations/GetApplicationSessionConfigurationOperationRequest.cs` |
| `XAmzTargetGetApplicationSessionConfiguration` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetGetApplicationSessionConfiguration.cs` |
| `GetApplicationSessionConfigurationError` | `src/AmazonIamIdentityCenter/Errors/GetApplicationSessionConfigurationError.cs` |

### GetRoleCredentials

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetRoleCredentials(GetRoleCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoleName`, `AccountId`, `XAmzSsoBearerToken`
- **Query params (wire ← C#)**: `role_name` ← `RoleName`, `account_id` ← `AccountId`
- **Returns**: `GetRoleCredentialsResponse`
- **Error**: `ApiException<GetRoleCredentialsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRoleCredentialsRequest` | `src/AmazonIamIdentityCenter/Requests/Operations/GetRoleCredentialsRequest.cs` |
| `GetRoleCredentialsResponse` | `src/AmazonIamIdentityCenter/Models/GetRoleCredentialsResponse.cs` |
| `GetRoleCredentialsError` | `src/AmazonIamIdentityCenter/Errors/GetRoleCredentialsError.cs` |
| `InvalidRequestException` | `src/AmazonIamIdentityCenter/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIamIdentityCenter/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamIdentityCenter/Models/ResourceNotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonIamIdentityCenter/Models/TooManyRequestsException.cs` |

### IsMemberInGroups2

- **Server group**: `DefaultAwsSingleSignOnAwsSsoIdentityStoreApi`
- **Auth**: `options.Sigv4`
- **Signature**: `IsMemberInGroups2(IsMemberInGroups2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<IsMemberInGroups2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IsMemberInGroups2Request` | `src/AmazonIamIdentityCenter/Requests/Operations/IsMemberInGroups2Request.cs` |
| `XAmzTargetIsMemberInGroups` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetIsMemberInGroups.cs` |
| `IsMemberInGroups2Error` | `src/AmazonIamIdentityCenter/Errors/IsMemberInGroups2Error.cs` |

### ListAccountAssignmentsForPrincipal

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccountAssignmentsForPrincipal(ListAccountAssignmentsForPrincipalOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAccountAssignmentsForPrincipalError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccountAssignmentsForPrincipalOperationRequest` | `src/AmazonIamIdentityCenter/Requests/Operations/ListAccountAssignmentsForPrincipalOperationRequest.cs` |
| `XAmzTargetListAccountAssignmentsForPrincipal` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListAccountAssignmentsForPrincipal.cs` |
| `ListAccountAssignmentsForPrincipalError` | `src/AmazonIamIdentityCenter/Errors/ListAccountAssignmentsForPrincipalError.cs` |

### ListAccountRoles

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAccountRoles(ListAccountRolesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `XAmzSsoBearerToken`
- **Query params (wire ← C#)**: `account_id` ← `AccountId`, `next_token` ← `NextToken`, `max_result` ← `MaxResult`
- **Returns**: `ListAccountRolesResponse`
- **Error**: `ApiException<ListAccountRolesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccountRolesRequest` | `src/AmazonIamIdentityCenter/Requests/Operations/ListAccountRolesRequest.cs` |
| `ListAccountRolesResponse` | `src/AmazonIamIdentityCenter/Models/ListAccountRolesResponse.cs` |
| `ListAccountRolesError` | `src/AmazonIamIdentityCenter/Errors/ListAccountRolesError.cs` |
| `InvalidRequestException` | `src/AmazonIamIdentityCenter/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIamIdentityCenter/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamIdentityCenter/Models/ResourceNotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonIamIdentityCenter/Models/TooManyRequestsException.cs` |

### ListAccounts

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAccounts(ListAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzSsoBearerToken`
- **Query params (wire ← C#)**: `next_token` ← `NextToken`, `max_result` ← `MaxResult`
- **Returns**: `ListAccountsResponse`
- **Error**: `ApiException<ListAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccountsRequest` | `src/AmazonIamIdentityCenter/Requests/Operations/ListAccountsRequest.cs` |
| `ListAccountsResponse` | `src/AmazonIamIdentityCenter/Models/ListAccountsResponse.cs` |
| `ListAccountsError` | `src/AmazonIamIdentityCenter/Errors/ListAccountsError.cs` |
| `InvalidRequestException` | `src/AmazonIamIdentityCenter/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIamIdentityCenter/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamIdentityCenter/Models/ResourceNotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonIamIdentityCenter/Models/TooManyRequestsException.cs` |

### ListApplicationProviders

- **Auth**: `options.Sigv4`
- **Signature**: `ListApplicationProviders(ListApplicationProvidersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListApplicationProvidersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationProvidersOperationRequest` | `src/AmazonIamIdentityCenter/Requests/Operations/ListApplicationProvidersOperationRequest.cs` |
| `XAmzTargetListApplicationProviders` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListApplicationProviders.cs` |
| `ListApplicationProvidersError` | `src/AmazonIamIdentityCenter/Errors/ListApplicationProvidersError.cs` |

### Logout

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `Logout(LogoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzSsoBearerToken`
- **Returns**: `string`
- **Error**: `ApiException<LogoutError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `LogoutRequest` | `src/AmazonIamIdentityCenter/Requests/Operations/LogoutRequest.cs` |
| `LogoutError` | `src/AmazonIamIdentityCenter/Errors/LogoutError.cs` |
| `InvalidRequestException` | `src/AmazonIamIdentityCenter/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIamIdentityCenter/Models/UnauthorizedException.cs` |
| `TooManyRequestsException` | `src/AmazonIamIdentityCenter/Models/TooManyRequestsException.cs` |

### ProvisionPermissionSet2

- **Auth**: `options.Sigv4`
- **Signature**: `ProvisionPermissionSet2(ProvisionPermissionSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ProvisionPermissionSet2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ProvisionPermissionSet2Request` | `src/AmazonIamIdentityCenter/Requests/Operations/ProvisionPermissionSet2Request.cs` |
| `XAmzTargetProvisionPermissionSet` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetProvisionPermissionSet.cs` |
| `ProvisionPermissionSet2Error` | `src/AmazonIamIdentityCenter/Errors/ProvisionPermissionSet2Error.cs` |

### PutApplicationAssignmentConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `PutApplicationAssignmentConfiguration(PutApplicationAssignmentConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutApplicationAssignmentConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutApplicationAssignmentConfigurationOperationRequest` | `src/AmazonIamIdentityCenter/Requests/Operations/PutApplicationAssignmentConfigurationOperationRequest.cs` |
| `XAmzTargetPutApplicationAssignmentConfiguration` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetPutApplicationAssignmentConfiguration.cs` |
| `PutApplicationAssignmentConfigurationError` | `src/AmazonIamIdentityCenter/Errors/PutApplicationAssignmentConfigurationError.cs` |

### PutApplicationSessionConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `PutApplicationSessionConfiguration(PutApplicationSessionConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutApplicationSessionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutApplicationSessionConfigurationOperationRequest` | `src/AmazonIamIdentityCenter/Requests/Operations/PutApplicationSessionConfigurationOperationRequest.cs` |
| `XAmzTargetPutApplicationSessionConfiguration` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetPutApplicationSessionConfiguration.cs` |
| `PutApplicationSessionConfigurationError` | `src/AmazonIamIdentityCenter/Errors/PutApplicationSessionConfigurationError.cs` |

### RegisterClient

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `RegisterClient(RegisterClientRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RegisterClientResponse`
- **Error**: `ApiException<RegisterClientError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidClientMetadataException([NotNullWhen(true)] out InvalidClientMetadataException? value)` [400] · `TryGetOidcInternalServerException([NotNullWhen(true)] out OidcInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterClientRequest` | `src/AmazonIamIdentityCenter/Requests/Operations/RegisterClientRequest.cs` |
| `ClientRegisterRequest` | `src/AmazonIamIdentityCenter/Models/ClientRegisterRequest.cs` |
| `RegisterClientResponse` | `src/AmazonIamIdentityCenter/Models/RegisterClientResponse.cs` |
| `RegisterClientError` | `src/AmazonIamIdentityCenter/Errors/RegisterClientError.cs` |
| `InvalidClientMetadataException` | `src/AmazonIamIdentityCenter/Models/InvalidClientMetadataException.cs` |
| `OidcInternalServerException` | `src/AmazonIamIdentityCenter/Models/OidcInternalServerException.cs` |

### StartDeviceAuthorization

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `StartDeviceAuthorization(StartDeviceAuthorizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartDeviceAuthorizationResponse`
- **Error**: `ApiException<StartDeviceAuthorizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetOidcInvalidRequestException([NotNullWhen(true)] out OidcInvalidRequestException? value)` [400] · `TryGetInvalidClientException([NotNullWhen(true)] out InvalidClientException? value)` [401] · `TryGetOidcInternalServerException([NotNullWhen(true)] out OidcInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartDeviceAuthorizationRequest` | `src/AmazonIamIdentityCenter/Requests/Operations/StartDeviceAuthorizationRequest.cs` |
| `DeviceAuthorizationRequest` | `src/AmazonIamIdentityCenter/Models/DeviceAuthorizationRequest.cs` |
| `StartDeviceAuthorizationResponse` | `src/AmazonIamIdentityCenter/Models/StartDeviceAuthorizationResponse.cs` |
| `StartDeviceAuthorizationError` | `src/AmazonIamIdentityCenter/Errors/StartDeviceAuthorizationError.cs` |
| `OidcInvalidRequestException` | `src/AmazonIamIdentityCenter/Models/OidcInvalidRequestException.cs` |
| `InvalidClientException` | `src/AmazonIamIdentityCenter/Models/InvalidClientException.cs` |
| `OidcInternalServerException` | `src/AmazonIamIdentityCenter/Models/OidcInternalServerException.cs` |

