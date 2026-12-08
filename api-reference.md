# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonIamIdentityCenterClient](src/AmazonIamIdentityCenter/AmazonIamIdentityCenterClient.cs)

## ApplicationApi

> Source: [ApplicationApi](src/AmazonIamIdentityCenter/Api/ApplicationApi.cs)

<details>
<summary><code>Task CreateApplication(CreateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an OAuth 2.0 customer managed application in IAM Identity Center for the given application provider. This API does not support creating SAML 2.0 customer managed applications or Amazon Web Services managed applications. To learn how to create an Amazon Web Services managed application, see the application user guide. You can create a SAML 2.0 customer managed application in the Amazon Web Services Management Console only. See Setting up customer managed SAML 2.0 applications. For more information on these application types, see Amazon Web Services managed applications.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationApi.CreateApplication(new CreateApplicationOperationRequest
    {
        XAmzTarget = XAmzTargetAwsSingleSignOnApplicationApi.SwbExternalServiceCreateApplication,
    });
}
catch (ApiException<CreateApplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateApplicationOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationApi/CreateApplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[CreateApplicationError](src/AmazonIamIdentityCenter/Errors/CreateApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteApplication(DeleteApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the association with the application. The connected service resource still exists.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationApi.DeleteApplication(new DeleteApplicationOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteApplication.SwbExternalServiceDeleteApplication,
    });
}
catch (ApiException<DeleteApplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationApi/DeleteApplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationError](src/AmazonIamIdentityCenter/Errors/DeleteApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeApplication(DescribeApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the details of an application associated with an instance of IAM Identity Center.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationApi.DescribeApplication(new DescribeApplicationOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeApplication.SwbExternalServiceDescribeApplication,
    });
}
catch (ApiException<DescribeApplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeApplicationOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationApi/DescribeApplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DescribeApplicationError](src/AmazonIamIdentityCenter/Errors/DescribeApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListApplications(ListApplicationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all applications associated with the instance of IAM Identity Center. When listing applications for an organization instance in the management account, member accounts must use the applicationAccount parameter to filter the list to only applications created from that account. When listing applications for an account instance in the same member account, a filter is not required.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationApi.ListApplications(new ListApplicationsOperationRequest
    {
        XAmzTarget = XAmzTargetListApplications.SwbExternalServiceListApplications,
    });
}
catch (ApiException<ListApplicationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationsOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationApi/ListApplicationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListApplicationsError](src/AmazonIamIdentityCenter/Errors/ListApplicationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateApplication(UpdateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates application properties.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationApi.UpdateApplication(new UpdateApplicationOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateApplication.SwbExternalServiceUpdateApplication,
    });
}
catch (ApiException<UpdateApplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateApplicationOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationApi/UpdateApplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[UpdateApplicationError](src/AmazonIamIdentityCenter/Errors/UpdateApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ApplicationAccessScope

> Source: [ApplicationAccessScope](src/AmazonIamIdentityCenter/Api/ApplicationAccessScope.cs)

<details>
<summary><code>Task DeleteApplicationAccessScope(DeleteApplicationAccessScopeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an IAM Identity Center access scope from an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationAccessScope.DeleteApplicationAccessScope(new DeleteApplicationAccessScopeOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteApplicationAccessScope.SwbExternalServiceDeleteApplicationAccessScope,
    });
}
catch (ApiException<DeleteApplicationAccessScopeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationAccessScopeOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationAccessScope/DeleteApplicationAccessScopeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationAccessScopeError](src/AmazonIamIdentityCenter/Errors/DeleteApplicationAccessScopeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetApplicationAccessScope(GetApplicationAccessScopeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the authorized targets for an IAM Identity Center access scope for an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationAccessScope.GetApplicationAccessScope(new GetApplicationAccessScopeOperationRequest
    {
        XAmzTarget = XAmzTargetGetApplicationAccessScope.SwbExternalServiceGetApplicationAccessScope,
    });
}
catch (ApiException<GetApplicationAccessScopeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApplicationAccessScopeOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationAccessScope/GetApplicationAccessScopeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[GetApplicationAccessScopeError](src/AmazonIamIdentityCenter/Errors/GetApplicationAccessScopeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListApplicationAccessScopes(ListApplicationAccessScopesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the access scopes and authorized targets associated with an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationAccessScope.ListApplicationAccessScopes(new ListApplicationAccessScopesOperationRequest
    {
        XAmzTarget = XAmzTargetListApplicationAccessScopes.SwbExternalServiceListApplicationAccessScopes,
    });
}
catch (ApiException<ListApplicationAccessScopesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationAccessScopesOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationAccessScope/ListApplicationAccessScopesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListApplicationAccessScopesError](src/AmazonIamIdentityCenter/Errors/ListApplicationAccessScopesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutApplicationAccessScope(PutApplicationAccessScopeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds or updates the list of authorized targets for an IAM Identity Center access scope for an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationAccessScope.PutApplicationAccessScope(new PutApplicationAccessScopeOperationRequest
    {
        XAmzTarget = XAmzTarget.SwbExternalServicePutApplicationAccessScope,
    });
}
catch (ApiException<PutApplicationAccessScopeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutApplicationAccessScopeOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationAccessScope/PutApplicationAccessScopeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[PutApplicationAccessScopeError](src/AmazonIamIdentityCenter/Errors/PutApplicationAccessScopeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ApplicationAssignmentApi

> Source: [ApplicationAssignmentApi](src/AmazonIamIdentityCenter/Api/ApplicationAssignmentApi.cs)

<details>
<summary><code>Task CreateApplicationAssignment(CreateApplicationAssignmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Grant application access to a user or group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationAssignmentApi.CreateApplicationAssignment(new CreateApplicationAssignmentOperationRequest
    {
        XAmzTarget = XAmzTargetAwsSingleSignOnApplicationAssignmentApi.SwbExternalServiceCreateApplicationAssignment,
    });
}
catch (ApiException<CreateApplicationAssignmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateApplicationAssignmentOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationAssignmentApi/CreateApplicationAssignmentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[CreateApplicationAssignmentError](src/AmazonIamIdentityCenter/Errors/CreateApplicationAssignmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteApplicationAssignment(DeleteApplicationAssignmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revoke application access to an application by deleting application assignments for a user or group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationAssignmentApi.DeleteApplicationAssignment(new DeleteApplicationAssignmentOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteApplicationAssignment.SwbExternalServiceDeleteApplicationAssignment,
    });
}
catch (ApiException<DeleteApplicationAssignmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationAssignmentOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationAssignmentApi/DeleteApplicationAssignmentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationAssignmentError](src/AmazonIamIdentityCenter/Errors/DeleteApplicationAssignmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeApplicationAssignment(DescribeApplicationAssignmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a direct assignment of a user or group to an application. If the user doesn’t have a direct assignment to the application, the user may still have access to the application through a group. Therefore, don’t use this API to test access to an application for a user. Instead use ListApplicationAssignmentsForPrincipal.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationAssignmentApi.DescribeApplicationAssignment(
        new DescribeApplicationAssignmentOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeApplicationAssignment.SwbExternalServiceDescribeApplicationAssignment,
        });
}
catch (ApiException<DescribeApplicationAssignmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeApplicationAssignmentOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationAssignmentApi/DescribeApplicationAssignmentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DescribeApplicationAssignmentError](src/AmazonIamIdentityCenter/Errors/DescribeApplicationAssignmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListApplicationAssignments(ListApplicationAssignmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists Amazon Web Services account users that are assigned to an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationAssignmentApi.ListApplicationAssignments(new ListApplicationAssignmentsOperationRequest
    {
        XAmzTarget = XAmzTargetListApplicationAssignments.SwbExternalServiceListApplicationAssignments,
    });
}
catch (ApiException<ListApplicationAssignmentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationAssignmentsOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationAssignmentApi/ListApplicationAssignmentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListApplicationAssignmentsError](src/AmazonIamIdentityCenter/Errors/ListApplicationAssignmentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListApplicationAssignmentsForPrincipal(ListApplicationAssignmentsForPrincipalOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the applications to which a specified principal is assigned. You must provide a filter when calling this action from a member account against your organization instance of IAM Identity Center. A filter is not required when called from the management account against an organization instance of IAM Identity Center, or from a member account against an account instance of IAM Identity Center in the same account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationAssignmentApi.ListApplicationAssignmentsForPrincipal(
        new ListApplicationAssignmentsForPrincipalOperationRequest
        {
            XAmzTarget = XAmzTargetListApplicationAssignmentsForPrincipal.SwbExternalServiceListApplicationAssignmentsForPrincipal,
        });
}
catch (ApiException<ListApplicationAssignmentsForPrincipalError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationAssignmentsForPrincipalOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationAssignmentApi/ListApplicationAssignmentsForPrincipalOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListApplicationAssignmentsForPrincipalError](src/AmazonIamIdentityCenter/Errors/ListApplicationAssignmentsForPrincipalError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ApplicationAuthenticationMethod

> Source: [ApplicationAuthenticationMethod](src/AmazonIamIdentityCenter/Api/ApplicationAuthenticationMethod.cs)

<details>
<summary><code>Task DeleteApplicationAuthenticationMethod(DeleteApplicationAuthenticationMethodOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an authentication method from an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationAuthenticationMethod.DeleteApplicationAuthenticationMethod(
        new DeleteApplicationAuthenticationMethodOperationRequest
        {
            XAmzTarget = XAmzTargetDeleteApplicationAuthenticationMethod.SwbExternalServiceDeleteApplicationAuthenticationMethod,
        });
}
catch (ApiException<DeleteApplicationAuthenticationMethodError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationAuthenticationMethodOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationAuthenticationMethod/DeleteApplicationAuthenticationMethodOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationAuthenticationMethodError](src/AmazonIamIdentityCenter/Errors/DeleteApplicationAuthenticationMethodError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetApplicationAuthenticationMethod(GetApplicationAuthenticationMethodOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about an authentication method used by an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationAuthenticationMethod.GetApplicationAuthenticationMethod(
        new GetApplicationAuthenticationMethodOperationRequest
        {
            XAmzTarget = XAmzTargetGetApplicationAuthenticationMethod.SwbExternalServiceGetApplicationAuthenticationMethod,
        });
}
catch (ApiException<GetApplicationAuthenticationMethodError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApplicationAuthenticationMethodOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationAuthenticationMethod/GetApplicationAuthenticationMethodOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[GetApplicationAuthenticationMethodError](src/AmazonIamIdentityCenter/Errors/GetApplicationAuthenticationMethodError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListApplicationAuthenticationMethods(ListApplicationAuthenticationMethodsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of the authentication methods supported by the specified application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationAuthenticationMethod.ListApplicationAuthenticationMethods(
        new ListApplicationAuthenticationMethodsOperationRequest
        {
            XAmzTarget = XAmzTargetListApplicationAuthenticationMethods.SwbExternalServiceListApplicationAuthenticationMethods,
        });
}
catch (ApiException<ListApplicationAuthenticationMethodsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationAuthenticationMethodsOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationAuthenticationMethod/ListApplicationAuthenticationMethodsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListApplicationAuthenticationMethodsError](src/AmazonIamIdentityCenter/Errors/ListApplicationAuthenticationMethodsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutApplicationAuthenticationMethod(PutApplicationAuthenticationMethodOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds or updates an authentication method for an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationAuthenticationMethod.PutApplicationAuthenticationMethod(
        new PutApplicationAuthenticationMethodOperationRequest
        {
            XAmzTarget = XAmzTargetAwsSingleSignOnApplicationAuthenticationMethodApi.SwbExternalServicePutApplicationAuthenticationMethod,
        });
}
catch (ApiException<PutApplicationAuthenticationMethodError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutApplicationAuthenticationMethodOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationAuthenticationMethod/PutApplicationAuthenticationMethodOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[PutApplicationAuthenticationMethodError](src/AmazonIamIdentityCenter/Errors/PutApplicationAuthenticationMethodError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ApplicationGrant

> Source: [ApplicationGrant](src/AmazonIamIdentityCenter/Api/ApplicationGrant.cs)

<details>
<summary><code>Task DeleteApplicationGrant(DeleteApplicationGrantOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a grant from an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationGrant.DeleteApplicationGrant(new DeleteApplicationGrantOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteApplicationGrant.SwbExternalServiceDeleteApplicationGrant,
    });
}
catch (ApiException<DeleteApplicationGrantError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationGrantOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationGrant/DeleteApplicationGrantOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationGrantError](src/AmazonIamIdentityCenter/Errors/DeleteApplicationGrantError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetApplicationGrant(GetApplicationGrantOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about an application grant.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationGrant.GetApplicationGrant(new GetApplicationGrantOperationRequest
    {
        XAmzTarget = XAmzTargetGetApplicationGrant.SwbExternalServiceGetApplicationGrant,
    });
}
catch (ApiException<GetApplicationGrantError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApplicationGrantOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationGrant/GetApplicationGrantOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[GetApplicationGrantError](src/AmazonIamIdentityCenter/Errors/GetApplicationGrantError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListApplicationGrants(ListApplicationGrantsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the grants associated with an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationGrant.ListApplicationGrants(new ListApplicationGrantsOperationRequest
    {
        XAmzTarget = XAmzTargetListApplicationGrants.SwbExternalServiceListApplicationGrants,
    });
}
catch (ApiException<ListApplicationGrantsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationGrantsOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationGrant/ListApplicationGrantsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListApplicationGrantsError](src/AmazonIamIdentityCenter/Errors/ListApplicationGrantsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutApplicationGrant(PutApplicationGrantOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a configuration for an application to use grants. Conceptually grants are authorization to request actions related to tokens. This configuration will be used when parties are requesting and receiving tokens during the trusted identity propagation process. For more information on the IAM Identity Center supported grant workflows, see SAML 2.0 and OAuth 2.0. A grant is created between your applications and Identity Center instance which enables an application to use specified mechanisms to obtain tokens. These tokens are used by your applications to gain access to Amazon Web Services resources on behalf of users. The following elements are within these exchanges: Requester - The application requesting access to Amazon Web Services resources. Subject - Typically the user that is requesting access to Amazon Web Services resources. Grant - Conceptually, a grant is authorization to access Amazon Web Services resources. These grants authorize token generation for authenticating access to the requester and for the request to make requests on behalf of the subjects. There are four types of grants: AuthorizationCode - Allows an application to request authorization through a series of

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplicationGrant.PutApplicationGrant(new PutApplicationGrantOperationRequest
    {
        XAmzTarget = XAmzTargetAwsSingleSignOnApplicationGrantApi.SwbExternalServicePutApplicationGrant,
    });
}
catch (ApiException<PutApplicationGrantError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutApplicationGrantOperationRequest](src/AmazonIamIdentityCenter/Requests/ApplicationGrant/PutApplicationGrantOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[PutApplicationGrantError](src/AmazonIamIdentityCenter/Errors/PutApplicationGrantError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AwsSingleSignOnAdmin

> Source: [AwsSingleSignOnAdmin](src/AmazonIamIdentityCenter/Api/AwsSingleSignOnAdmin.cs)

<details>
<summary><code>Task AttachCustomerManagedPolicyReferenceToPermissionSet(AttachCustomerManagedPolicyReferenceToPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches the specified customer managed policy to the specified PermissionSet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.AttachCustomerManagedPolicyReferenceToPermissionSet(
        new AttachCustomerManagedPolicyReferenceToPermissionSetOperationRequest
        {
            XAmzTarget = XAmzTargetAwsSingleSignOnAwsSingleSignOnAdminApi.SwbExternalServiceAttachCustomerManagedPolicyReferenceToPermissionSet,
        });
}
catch (ApiException<AttachCustomerManagedPolicyReferenceToPermissionSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachCustomerManagedPolicyReferenceToPermissionSetOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/AttachCustomerManagedPolicyReferenceToPermissionSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[AttachCustomerManagedPolicyReferenceToPermissionSetError](src/AmazonIamIdentityCenter/Errors/AttachCustomerManagedPolicyReferenceToPermissionSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AttachManagedPolicyToPermissionSet(AttachManagedPolicyToPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches an Amazon Web Services managed policy ARN to a permission set. If the permission set is already referenced by one or more account assignments, you will need to call ProvisionPermissionSet after this operation. Calling ProvisionPermissionSet applies the corresponding IAM policy updates to all assigned accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.AttachManagedPolicyToPermissionSet(
        new AttachManagedPolicyToPermissionSetOperationRequest
        {
            XAmzTarget = XAmzTargetAttachManagedPolicyToPermissionSet.SwbExternalServiceAttachManagedPolicyToPermissionSet,
        });
}
catch (ApiException<AttachManagedPolicyToPermissionSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachManagedPolicyToPermissionSetOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/AttachManagedPolicyToPermissionSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[AttachManagedPolicyToPermissionSetError](src/AmazonIamIdentityCenter/Errors/AttachManagedPolicyToPermissionSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateAccountAssignment(CreateAccountAssignmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns access to a principal for a specified Amazon Web Services account using a specified permission set. The term principal here refers to a user or group that is defined in IAM Identity Center. As part of a successful CreateAccountAssignment call, the specified permission set will automatically be provisioned to the account in the form of an IAM policy. That policy is attached to the IAM role created in IAM Identity Center. If the permission set is subsequently updated, the corresponding IAM policies attached to roles in your accounts will not be updated automatically. In this case, you must call ProvisionPermissionSet to make these updates. After a successful response, call DescribeAccountAssignmentCreationStatus to describe the status of an assignment creation request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.CreateAccountAssignment(new CreateAccountAssignmentOperationRequest
    {
        XAmzTarget = XAmzTargetCreateAccountAssignment.SwbExternalServiceCreateAccountAssignment,
    });
}
catch (ApiException<CreateAccountAssignmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAccountAssignmentOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/CreateAccountAssignmentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[CreateAccountAssignmentError](src/AmazonIamIdentityCenter/Errors/CreateAccountAssignmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateInstanceAccessControlAttributeConfiguration(CreateInstanceAccessControlAttributeConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables the attributes-based access control (ABAC) feature for the specified IAM Identity Center instance. You can also specify new attributes to add to your ABAC configuration during the enabling process. For more information about ABAC, see Attribute-Based Access Control in the IAM Identity Center User Guide. After a successful response, call DescribeInstanceAccessControlAttributeConfiguration to validate that InstanceAccessControlAttributeConfiguration was created.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.CreateInstanceAccessControlAttributeConfiguration(
        new CreateInstanceAccessControlAttributeConfigurationOperationRequest
        {
            XAmzTarget = XAmzTargetCreateInstanceAccessControlAttributeConfiguration.SwbExternalServiceCreateInstanceAccessControlAttributeConfiguration,
        });
}
catch (ApiException<CreateInstanceAccessControlAttributeConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateInstanceAccessControlAttributeConfigurationOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/CreateInstanceAccessControlAttributeConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[CreateInstanceAccessControlAttributeConfigurationError](src/AmazonIamIdentityCenter/Errors/CreateInstanceAccessControlAttributeConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreatePermissionSet(CreatePermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a permission set within a specified IAM Identity Center instance. To grant users and groups access to Amazon Web Services account resources, use CreateAccountAssignment .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.CreatePermissionSet(new CreatePermissionSetOperationRequest
    {
        XAmzTarget = XAmzTargetCreatePermissionSet.SwbExternalServiceCreatePermissionSet,
    });
}
catch (ApiException<CreatePermissionSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePermissionSetOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/CreatePermissionSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[CreatePermissionSetError](src/AmazonIamIdentityCenter/Errors/CreatePermissionSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteAccountAssignment(DeleteAccountAssignmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a principal's access from a specified Amazon Web Services account using a specified permission set. After a successful response, call DescribeAccountAssignmentDeletionStatus to describe the status of an assignment deletion request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.DeleteAccountAssignment(new DeleteAccountAssignmentOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteAccountAssignment.SwbExternalServiceDeleteAccountAssignment,
    });
}
catch (ApiException<DeleteAccountAssignmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccountAssignmentOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DeleteAccountAssignmentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DeleteAccountAssignmentError](src/AmazonIamIdentityCenter/Errors/DeleteAccountAssignmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteInlinePolicyFromPermissionSet(DeleteInlinePolicyFromPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the inline policy from a specified permission set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.DeleteInlinePolicyFromPermissionSet(
        new DeleteInlinePolicyFromPermissionSetOperationRequest
        {
            XAmzTarget = XAmzTargetDeleteInlinePolicyFromPermissionSet.SwbExternalServiceDeleteInlinePolicyFromPermissionSet,
        });
}
catch (ApiException<DeleteInlinePolicyFromPermissionSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteInlinePolicyFromPermissionSetOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DeleteInlinePolicyFromPermissionSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DeleteInlinePolicyFromPermissionSetError](src/AmazonIamIdentityCenter/Errors/DeleteInlinePolicyFromPermissionSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteInstanceAccessControlAttributeConfiguration(DeleteInstanceAccessControlAttributeConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables the attributes-based access control (ABAC) feature for the specified IAM Identity Center instance and deletes all of the attribute mappings that have been configured. Once deleted, any attributes that are received from an identity source and any custom attributes you have previously configured will not be passed. For more information about ABAC, see Attribute-Based Access Control in the IAM Identity Center User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.DeleteInstanceAccessControlAttributeConfiguration(
        new DeleteInstanceAccessControlAttributeConfigurationOperationRequest
        {
            XAmzTarget = XAmzTargetDeleteInstanceAccessControlAttributeConfiguration.SwbExternalServiceDeleteInstanceAccessControlAttributeConfiguration,
        });
}
catch (ApiException<DeleteInstanceAccessControlAttributeConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteInstanceAccessControlAttributeConfigurationOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DeleteInstanceAccessControlAttributeConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DeleteInstanceAccessControlAttributeConfigurationError](src/AmazonIamIdentityCenter/Errors/DeleteInstanceAccessControlAttributeConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeletePermissionSet(DeletePermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified permission set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.DeletePermissionSet(new DeletePermissionSetOperationRequest
    {
        XAmzTarget = XAmzTargetDeletePermissionSet.SwbExternalServiceDeletePermissionSet,
    });
}
catch (ApiException<DeletePermissionSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePermissionSetOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DeletePermissionSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DeletePermissionSetError](src/AmazonIamIdentityCenter/Errors/DeletePermissionSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeletePermissionsBoundaryFromPermissionSet(DeletePermissionsBoundaryFromPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the permissions boundary from a specified PermissionSet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.DeletePermissionsBoundaryFromPermissionSet(
        new DeletePermissionsBoundaryFromPermissionSetOperationRequest
        {
            XAmzTarget = XAmzTargetDeletePermissionsBoundaryFromPermissionSet.SwbExternalServiceDeletePermissionsBoundaryFromPermissionSet,
        });
}
catch (ApiException<DeletePermissionsBoundaryFromPermissionSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePermissionsBoundaryFromPermissionSetOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DeletePermissionsBoundaryFromPermissionSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DeletePermissionsBoundaryFromPermissionSetError](src/AmazonIamIdentityCenter/Errors/DeletePermissionsBoundaryFromPermissionSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAccountAssignmentCreationStatus(DescribeAccountAssignmentCreationStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the status of the assignment creation request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.DescribeAccountAssignmentCreationStatus(
        new DescribeAccountAssignmentCreationStatusOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeAccountAssignmentCreationStatus.SwbExternalServiceDescribeAccountAssignmentCreationStatus,
        });
}
catch (ApiException<DescribeAccountAssignmentCreationStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAccountAssignmentCreationStatusOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DescribeAccountAssignmentCreationStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DescribeAccountAssignmentCreationStatusError](src/AmazonIamIdentityCenter/Errors/DescribeAccountAssignmentCreationStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAccountAssignmentDeletionStatus(DescribeAccountAssignmentDeletionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the status of the assignment deletion request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.DescribeAccountAssignmentDeletionStatus(
        new DescribeAccountAssignmentDeletionStatusOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeAccountAssignmentDeletionStatus.SwbExternalServiceDescribeAccountAssignmentDeletionStatus,
        });
}
catch (ApiException<DescribeAccountAssignmentDeletionStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAccountAssignmentDeletionStatusOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DescribeAccountAssignmentDeletionStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DescribeAccountAssignmentDeletionStatusError](src/AmazonIamIdentityCenter/Errors/DescribeAccountAssignmentDeletionStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeInstanceAccessControlAttributeConfiguration(DescribeInstanceAccessControlAttributeConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the list of IAM Identity Center identity store attributes that have been configured to work with attributes-based access control (ABAC) for the specified IAM Identity Center instance. This will not return attributes configured and sent by an external identity provider. For more information about ABAC, see Attribute-Based Access Control in the IAM Identity Center User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.DescribeInstanceAccessControlAttributeConfiguration(
        new DescribeInstanceAccessControlAttributeConfigurationOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeInstanceAccessControlAttributeConfiguration.SwbExternalServiceDescribeInstanceAccessControlAttributeConfiguration,
        });
}
catch (ApiException<DescribeInstanceAccessControlAttributeConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeInstanceAccessControlAttributeConfigurationOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DescribeInstanceAccessControlAttributeConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DescribeInstanceAccessControlAttributeConfigurationError](src/AmazonIamIdentityCenter/Errors/DescribeInstanceAccessControlAttributeConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribePermissionSet(DescribePermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the details of the permission set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.DescribePermissionSet(new DescribePermissionSetOperationRequest
    {
        XAmzTarget = XAmzTargetDescribePermissionSet.SwbExternalServiceDescribePermissionSet,
    });
}
catch (ApiException<DescribePermissionSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePermissionSetOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DescribePermissionSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DescribePermissionSetError](src/AmazonIamIdentityCenter/Errors/DescribePermissionSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribePermissionSetProvisioningStatus(DescribePermissionSetProvisioningStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the status for the given permission set provisioning request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.DescribePermissionSetProvisioningStatus(
        new DescribePermissionSetProvisioningStatusOperationRequest
        {
            XAmzTarget = XAmzTargetDescribePermissionSetProvisioningStatus.SwbExternalServiceDescribePermissionSetProvisioningStatus,
        });
}
catch (ApiException<DescribePermissionSetProvisioningStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePermissionSetProvisioningStatusOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DescribePermissionSetProvisioningStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DescribePermissionSetProvisioningStatusError](src/AmazonIamIdentityCenter/Errors/DescribePermissionSetProvisioningStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DetachCustomerManagedPolicyReferenceFromPermissionSet(DetachCustomerManagedPolicyReferenceFromPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Detaches the specified customer managed policy from the specified PermissionSet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.DetachCustomerManagedPolicyReferenceFromPermissionSet(
        new DetachCustomerManagedPolicyReferenceFromPermissionSetOperationRequest
        {
            XAmzTarget = XAmzTargetDetachCustomerManagedPolicyReferenceFromPermissionSet.SwbExternalServiceDetachCustomerManagedPolicyReferenceFromPermissionSet,
        });
}
catch (ApiException<DetachCustomerManagedPolicyReferenceFromPermissionSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachCustomerManagedPolicyReferenceFromPermissionSetOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DetachCustomerManagedPolicyReferenceFromPermissionSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DetachCustomerManagedPolicyReferenceFromPermissionSetError](src/AmazonIamIdentityCenter/Errors/DetachCustomerManagedPolicyReferenceFromPermissionSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DetachManagedPolicyFromPermissionSet(DetachManagedPolicyFromPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Detaches the attached Amazon Web Services managed policy ARN from the specified permission set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.DetachManagedPolicyFromPermissionSet(
        new DetachManagedPolicyFromPermissionSetOperationRequest
        {
            XAmzTarget = XAmzTargetDetachManagedPolicyFromPermissionSet.SwbExternalServiceDetachManagedPolicyFromPermissionSet,
        });
}
catch (ApiException<DetachManagedPolicyFromPermissionSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachManagedPolicyFromPermissionSetOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/DetachManagedPolicyFromPermissionSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DetachManagedPolicyFromPermissionSetError](src/AmazonIamIdentityCenter/Errors/DetachManagedPolicyFromPermissionSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetInlinePolicyForPermissionSet(GetInlinePolicyForPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Obtains the inline policy assigned to the permission set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.GetInlinePolicyForPermissionSet(
        new GetInlinePolicyForPermissionSetOperationRequest
        {
            XAmzTarget = XAmzTargetGetInlinePolicyForPermissionSet.SwbExternalServiceGetInlinePolicyForPermissionSet,
        });
}
catch (ApiException<GetInlinePolicyForPermissionSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetInlinePolicyForPermissionSetOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/GetInlinePolicyForPermissionSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[GetInlinePolicyForPermissionSetError](src/AmazonIamIdentityCenter/Errors/GetInlinePolicyForPermissionSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetPermissionsBoundaryForPermissionSet(GetPermissionsBoundaryForPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Obtains the permissions boundary for a specified PermissionSet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.GetPermissionsBoundaryForPermissionSet(
        new GetPermissionsBoundaryForPermissionSetOperationRequest
        {
            XAmzTarget = XAmzTargetGetPermissionsBoundaryForPermissionSet.SwbExternalServiceGetPermissionsBoundaryForPermissionSet,
        });
}
catch (ApiException<GetPermissionsBoundaryForPermissionSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPermissionsBoundaryForPermissionSetOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/GetPermissionsBoundaryForPermissionSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[GetPermissionsBoundaryForPermissionSetError](src/AmazonIamIdentityCenter/Errors/GetPermissionsBoundaryForPermissionSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAccountAssignmentCreationStatus(ListAccountAssignmentCreationStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the status of the Amazon Web Services account assignment creation requests for a specified IAM Identity Center instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.ListAccountAssignmentCreationStatus(
        new ListAccountAssignmentCreationStatusOperationRequest
        {
            XAmzTarget = XAmzTargetListAccountAssignmentCreationStatus.SwbExternalServiceListAccountAssignmentCreationStatus,
        });
}
catch (ApiException<ListAccountAssignmentCreationStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccountAssignmentCreationStatusOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListAccountAssignmentCreationStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListAccountAssignmentCreationStatusError](src/AmazonIamIdentityCenter/Errors/ListAccountAssignmentCreationStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAccountAssignmentDeletionStatus(ListAccountAssignmentDeletionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the status of the Amazon Web Services account assignment deletion requests for a specified IAM Identity Center instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.ListAccountAssignmentDeletionStatus(
        new ListAccountAssignmentDeletionStatusOperationRequest
        {
            XAmzTarget = XAmzTargetListAccountAssignmentDeletionStatus.SwbExternalServiceListAccountAssignmentDeletionStatus,
        });
}
catch (ApiException<ListAccountAssignmentDeletionStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccountAssignmentDeletionStatusOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListAccountAssignmentDeletionStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListAccountAssignmentDeletionStatusError](src/AmazonIamIdentityCenter/Errors/ListAccountAssignmentDeletionStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAccountAssignments(ListAccountAssignmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the assignee of the specified Amazon Web Services account with the specified permission set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.ListAccountAssignments(new ListAccountAssignmentsOperationRequest
    {
        XAmzTarget = XAmzTargetListAccountAssignments.SwbExternalServiceListAccountAssignments,
    });
}
catch (ApiException<ListAccountAssignmentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccountAssignmentsOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListAccountAssignmentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListAccountAssignmentsError](src/AmazonIamIdentityCenter/Errors/ListAccountAssignmentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAccountsForProvisionedPermissionSet(ListAccountsForProvisionedPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the Amazon Web Services accounts where the specified permission set is provisioned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.ListAccountsForProvisionedPermissionSet(
        new ListAccountsForProvisionedPermissionSetOperationRequest
        {
            XAmzTarget = XAmzTargetListAccountsForProvisionedPermissionSet.SwbExternalServiceListAccountsForProvisionedPermissionSet,
        });
}
catch (ApiException<ListAccountsForProvisionedPermissionSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccountsForProvisionedPermissionSetOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListAccountsForProvisionedPermissionSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListAccountsForProvisionedPermissionSetError](src/AmazonIamIdentityCenter/Errors/ListAccountsForProvisionedPermissionSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListCustomerManagedPolicyReferencesInPermissionSet(ListCustomerManagedPolicyReferencesInPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all customer managed policies attached to a specified PermissionSet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.ListCustomerManagedPolicyReferencesInPermissionSet(
        new ListCustomerManagedPolicyReferencesInPermissionSetOperationRequest
        {
            XAmzTarget = XAmzTargetListCustomerManagedPolicyReferencesInPermissionSet.SwbExternalServiceListCustomerManagedPolicyReferencesInPermissionSet,
        });
}
catch (ApiException<ListCustomerManagedPolicyReferencesInPermissionSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCustomerManagedPolicyReferencesInPermissionSetOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListCustomerManagedPolicyReferencesInPermissionSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListCustomerManagedPolicyReferencesInPermissionSetError](src/AmazonIamIdentityCenter/Errors/ListCustomerManagedPolicyReferencesInPermissionSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListInstances(ListInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the details of the organization and account instances of IAM Identity Center that were created in or visible to the account calling this API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.ListInstances(new ListInstancesOperationRequest
    {
        XAmzTarget = XAmzTargetListInstances.SwbExternalServiceListInstances,
    });
}
catch (ApiException<ListInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInstancesOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListInstancesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListInstancesError](src/AmazonIamIdentityCenter/Errors/ListInstancesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListManagedPoliciesInPermissionSet(ListManagedPoliciesInPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Amazon Web Services managed policy that is attached to a specified permission set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.ListManagedPoliciesInPermissionSet(
        new ListManagedPoliciesInPermissionSetOperationRequest
        {
            XAmzTarget = XAmzTargetListManagedPoliciesInPermissionSet.SwbExternalServiceListManagedPoliciesInPermissionSet,
        });
}
catch (ApiException<ListManagedPoliciesInPermissionSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListManagedPoliciesInPermissionSetOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListManagedPoliciesInPermissionSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListManagedPoliciesInPermissionSetError](src/AmazonIamIdentityCenter/Errors/ListManagedPoliciesInPermissionSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPermissionSetProvisioningStatus(ListPermissionSetProvisioningStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the status of the permission set provisioning requests for a specified IAM Identity Center instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.ListPermissionSetProvisioningStatus(
        new ListPermissionSetProvisioningStatusOperationRequest
        {
            XAmzTarget = XAmzTargetListPermissionSetProvisioningStatus.SwbExternalServiceListPermissionSetProvisioningStatus,
        });
}
catch (ApiException<ListPermissionSetProvisioningStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPermissionSetProvisioningStatusOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListPermissionSetProvisioningStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListPermissionSetProvisioningStatusError](src/AmazonIamIdentityCenter/Errors/ListPermissionSetProvisioningStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPermissionSets(ListPermissionSetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the PermissionSets in an IAM Identity Center instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.ListPermissionSets(new ListPermissionSetsOperationRequest
    {
        XAmzTarget = XAmzTargetListPermissionSets.SwbExternalServiceListPermissionSets,
    });
}
catch (ApiException<ListPermissionSetsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPermissionSetsOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListPermissionSetsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListPermissionSetsError](src/AmazonIamIdentityCenter/Errors/ListPermissionSetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPermissionSetsProvisionedToAccount(ListPermissionSetsProvisionedToAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the permission sets that are provisioned to a specified Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.ListPermissionSetsProvisionedToAccount(
        new ListPermissionSetsProvisionedToAccountOperationRequest
        {
            XAmzTarget = XAmzTargetListPermissionSetsProvisionedToAccount.SwbExternalServiceListPermissionSetsProvisionedToAccount,
        });
}
catch (ApiException<ListPermissionSetsProvisionedToAccountError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPermissionSetsProvisionedToAccountOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListPermissionSetsProvisionedToAccountOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListPermissionSetsProvisionedToAccountError](src/AmazonIamIdentityCenter/Errors/ListPermissionSetsProvisionedToAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags that are attached to a specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.SwbExternalServiceListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonIamIdentityCenter/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ProvisionPermissionSet(ProvisionPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The process by which a specified permission set is provisioned to the specified target.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.ProvisionPermissionSet(new ProvisionPermissionSetOperationRequest
    {
        XAmzTarget = XAmzTargetProvisionPermissionSet.SwbExternalServiceProvisionPermissionSet,
    });
}
catch (ApiException<ProvisionPermissionSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ProvisionPermissionSetOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/ProvisionPermissionSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ProvisionPermissionSetError](src/AmazonIamIdentityCenter/Errors/ProvisionPermissionSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutInlinePolicyToPermissionSet(PutInlinePolicyToPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches an inline policy to a permission set. If the permission set is already referenced by one or more account assignments, you will need to call ProvisionPermissionSet after this action to apply the corresponding IAM policy updates to all assigned accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.PutInlinePolicyToPermissionSet(new PutInlinePolicyToPermissionSetOperationRequest
    {
        XAmzTarget = XAmzTargetPutInlinePolicyToPermissionSet.SwbExternalServicePutInlinePolicyToPermissionSet,
    });
}
catch (ApiException<PutInlinePolicyToPermissionSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutInlinePolicyToPermissionSetOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/PutInlinePolicyToPermissionSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[PutInlinePolicyToPermissionSetError](src/AmazonIamIdentityCenter/Errors/PutInlinePolicyToPermissionSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutPermissionsBoundaryToPermissionSet(PutPermissionsBoundaryToPermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches an Amazon Web Services managed or customer managed policy to the specified PermissionSet as a permissions boundary.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.PutPermissionsBoundaryToPermissionSet(
        new PutPermissionsBoundaryToPermissionSetOperationRequest
        {
            XAmzTarget = XAmzTargetPutPermissionsBoundaryToPermissionSet.SwbExternalServicePutPermissionsBoundaryToPermissionSet,
        });
}
catch (ApiException<PutPermissionsBoundaryToPermissionSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutPermissionsBoundaryToPermissionSetOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/PutPermissionsBoundaryToPermissionSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[PutPermissionsBoundaryToPermissionSetError](src/AmazonIamIdentityCenter/Errors/PutPermissionsBoundaryToPermissionSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a set of tags with a specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.SwbExternalServiceTagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonIamIdentityCenter/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a set of tags from a specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.SwbExternalServiceUntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonIamIdentityCenter/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateInstanceAccessControlAttributeConfiguration(UpdateInstanceAccessControlAttributeConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the IAM Identity Center identity store attributes that you can use with the IAM Identity Center instance for attributes-based access control (ABAC). When using an external identity provider as an identity source, you can pass attributes through the SAML assertion as an alternative to configuring attributes from the IAM Identity Center identity store. If a SAML assertion passes any of these attributes, IAM Identity Center replaces the attribute value with the value from the IAM Identity Center identity store. For more information about ABAC, see Attribute-Based Access Control in the IAM Identity Center User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.UpdateInstanceAccessControlAttributeConfiguration(
        new UpdateInstanceAccessControlAttributeConfigurationOperationRequest
        {
            XAmzTarget = XAmzTargetUpdateInstanceAccessControlAttributeConfiguration.SwbExternalServiceUpdateInstanceAccessControlAttributeConfiguration,
        });
}
catch (ApiException<UpdateInstanceAccessControlAttributeConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateInstanceAccessControlAttributeConfigurationOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/UpdateInstanceAccessControlAttributeConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[UpdateInstanceAccessControlAttributeConfigurationError](src/AmazonIamIdentityCenter/Errors/UpdateInstanceAccessControlAttributeConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdatePermissionSet(UpdatePermissionSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing permission set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSingleSignOnAdmin.UpdatePermissionSet(new UpdatePermissionSetOperationRequest
    {
        XAmzTarget = XAmzTargetUpdatePermissionSet.SwbExternalServiceUpdatePermissionSet,
    });
}
catch (ApiException<UpdatePermissionSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePermissionSetOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSingleSignOnAdmin/UpdatePermissionSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[UpdatePermissionSetError](src/AmazonIamIdentityCenter/Errors/UpdatePermissionSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AwsSsoIdentityStore

> Source: [AwsSsoIdentityStore](src/AmazonIamIdentityCenter/Api/AwsSsoIdentityStore.cs)

<details>
<summary><code>Task CreateGroup(CreateGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a group within the specified identity store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSsoIdentityStore.CreateGroup(new CreateGroupOperationRequest
    {
        XAmzTarget = XAmzTargetCreateGroup.AwsIdentityStoreCreateGroup,
    });
}
catch (ApiException<CreateGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGroupOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/CreateGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[CreateGroupError](src/AmazonIamIdentityCenter/Errors/CreateGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateGroupMembership(CreateGroupMembershipOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a relationship between a member and a group. The following identifiers must be specified: GroupId, IdentityStoreId, and MemberId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSsoIdentityStore.CreateGroupMembership(new CreateGroupMembershipOperationRequest
    {
        XAmzTarget = XAmzTargetCreateGroupMembership.AwsIdentityStoreCreateGroupMembership,
    });
}
catch (ApiException<CreateGroupMembershipError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGroupMembershipOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/CreateGroupMembershipOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[CreateGroupMembershipError](src/AmazonIamIdentityCenter/Errors/CreateGroupMembershipError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateUser(CreateUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a user within the specified identity store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSsoIdentityStore.CreateUser(new CreateUserOperationRequest
    {
        XAmzTarget = XAmzTargetCreateUser.AwsIdentityStoreCreateUser,
    });
}
catch (ApiException<CreateUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateUserOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/CreateUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[CreateUserError](src/AmazonIamIdentityCenter/Errors/CreateUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteGroup(DeleteGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a group within an identity store given GroupId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSsoIdentityStore.DeleteGroup(new DeleteGroupOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteGroup.AwsIdentityStoreDeleteGroup,
    });
}
catch (ApiException<DeleteGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGroupOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/DeleteGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DeleteGroupError](src/AmazonIamIdentityCenter/Errors/DeleteGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteGroupMembership(DeleteGroupMembershipOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a membership within a group given MembershipId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSsoIdentityStore.DeleteGroupMembership(new DeleteGroupMembershipOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteGroupMembership.AwsIdentityStoreDeleteGroupMembership,
    });
}
catch (ApiException<DeleteGroupMembershipError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGroupMembershipOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/DeleteGroupMembershipOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DeleteGroupMembershipError](src/AmazonIamIdentityCenter/Errors/DeleteGroupMembershipError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteUser(DeleteUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a user within an identity store given UserId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSsoIdentityStore.DeleteUser(new DeleteUserOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteUser.AwsIdentityStoreDeleteUser,
    });
}
catch (ApiException<DeleteUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteUserOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/DeleteUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DeleteUserError](src/AmazonIamIdentityCenter/Errors/DeleteUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeGroup(DescribeGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the group metadata and attributes from GroupId in an identity store. If you have access to a member account, you can use this API operation from the member account. For more information, see Limiting access to the identity store from member accounts in the IAM Identity Center User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSsoIdentityStore.DescribeGroup(new DescribeGroupOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeGroup.AwsIdentityStoreDescribeGroup,
    });
}
catch (ApiException<DescribeGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGroupOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/DescribeGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DescribeGroupError](src/AmazonIamIdentityCenter/Errors/DescribeGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeGroupMembership(DescribeGroupMembershipOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves membership metadata and attributes from MembershipId in an identity store. If you have access to a member account, you can use this API operation from the member account. For more information, see Limiting access to the identity store from member accounts in the IAM Identity Center User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSsoIdentityStore.DescribeGroupMembership(new DescribeGroupMembershipOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeGroupMembership.AwsIdentityStoreDescribeGroupMembership,
    });
}
catch (ApiException<DescribeGroupMembershipError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGroupMembershipOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/DescribeGroupMembershipOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DescribeGroupMembershipError](src/AmazonIamIdentityCenter/Errors/DescribeGroupMembershipError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeUser(DescribeUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the user metadata and attributes from the UserId in an identity store. If you have access to a member account, you can use this API operation from the member account. For more information, see Limiting access to the identity store from member accounts in the IAM Identity Center User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSsoIdentityStore.DescribeUser(new DescribeUserOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeUser.AwsIdentityStoreDescribeUser,
    });
}
catch (ApiException<DescribeUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeUserOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/DescribeUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DescribeUserError](src/AmazonIamIdentityCenter/Errors/DescribeUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetGroupId(GetGroupIdOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves GroupId in an identity store. If you have access to a member account, you can use this API operation from the member account. For more information, see Limiting access to the identity store from member accounts in the IAM Identity Center User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSsoIdentityStore.GetGroupId(new GetGroupIdOperationRequest
    {
        XAmzTarget = XAmzTargetGetGroupId.AwsIdentityStoreGetGroupId,
    });
}
catch (ApiException<GetGroupIdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGroupIdOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/GetGroupIdOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[GetGroupIdError](src/AmazonIamIdentityCenter/Errors/GetGroupIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetGroupMembershipId(GetGroupMembershipIdOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the MembershipId in an identity store. If you have access to a member account, you can use this API operation from the member account. For more information, see Limiting access to the identity store from member accounts in the IAM Identity Center User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSsoIdentityStore.GetGroupMembershipId(new GetGroupMembershipIdOperationRequest
    {
        XAmzTarget = XAmzTargetGetGroupMembershipId.AwsIdentityStoreGetGroupMembershipId,
    });
}
catch (ApiException<GetGroupMembershipIdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGroupMembershipIdOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/GetGroupMembershipIdOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[GetGroupMembershipIdError](src/AmazonIamIdentityCenter/Errors/GetGroupMembershipIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetUserId(GetUserIdOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the UserId in an identity store. If you have access to a member account, you can use this API operation from the member account. For more information, see Limiting access to the identity store from member accounts in the IAM Identity Center User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSsoIdentityStore.GetUserId(new GetUserIdOperationRequest
    {
        XAmzTarget = XAmzTargetGetUserId.AwsIdentityStoreGetUserId,
    });
}
catch (ApiException<GetUserIdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUserIdOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/GetUserIdOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[GetUserIdError](src/AmazonIamIdentityCenter/Errors/GetUserIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task IsMemberInGroups(IsMemberInGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Checks the user's membership in all requested groups and returns if the member exists in all queried groups. If you have access to a member account, you can use this API operation from the member account. For more information, see Limiting access to the identity store from member accounts in the IAM Identity Center User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSsoIdentityStore.IsMemberInGroups(new IsMemberInGroupsOperationRequest
    {
        XAmzTarget = XAmzTargetAwsSingleSignOnAwsSsoIdentityStoreApi.AwsIdentityStoreIsMemberInGroups,
    });
}
catch (ApiException<IsMemberInGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[IsMemberInGroupsOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/IsMemberInGroupsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[IsMemberInGroupsError](src/AmazonIamIdentityCenter/Errors/IsMemberInGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListGroupMemberships(ListGroupMembershipsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

For the specified group in the specified identity store, returns the list of all GroupMembership objects and returns results in paginated form. If you have access to a member account, you can use this API operation from the member account. For more information, see Limiting access to the identity store from member accounts in the IAM Identity Center User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSsoIdentityStore.ListGroupMemberships(new ListGroupMembershipsOperationRequest
    {
        XAmzTarget = XAmzTargetListGroupMemberships.AwsIdentityStoreListGroupMemberships,
    });
}
catch (ApiException<ListGroupMembershipsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroupMembershipsOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/ListGroupMembershipsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListGroupMembershipsError](src/AmazonIamIdentityCenter/Errors/ListGroupMembershipsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListGroupMembershipsForMember(ListGroupMembershipsForMemberOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

For the specified member in the specified identity store, returns the list of all GroupMembership objects and returns results in paginated form. If you have access to a member account, you can use this API operation from the member account. For more information, see Limiting access to the identity store from member accounts in the IAM Identity Center User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSsoIdentityStore.ListGroupMembershipsForMember(new ListGroupMembershipsForMemberOperationRequest
    {
        XAmzTarget = XAmzTargetListGroupMembershipsForMember.AwsIdentityStoreListGroupMembershipsForMember,
    });
}
catch (ApiException<ListGroupMembershipsForMemberError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroupMembershipsForMemberOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/ListGroupMembershipsForMemberOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListGroupMembershipsForMemberError](src/AmazonIamIdentityCenter/Errors/ListGroupMembershipsForMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListGroups(ListGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all groups in the identity store. Returns a paginated list of complete Group objects. Filtering for a Group by the DisplayName attribute is deprecated. Instead, use the GetGroupId API action. If you have access to a member account, you can use this API operation from the member account. For more information, see Limiting access to the identity store from member accounts in the IAM Identity Center User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSsoIdentityStore.ListGroups(new ListGroupsOperationRequest
    {
        XAmzTarget = XAmzTargetListGroups.AwsIdentityStoreListGroups,
    });
}
catch (ApiException<ListGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroupsOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/ListGroupsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListGroupsError](src/AmazonIamIdentityCenter/Errors/ListGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListUsers(ListUsersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all users in the identity store. Returns a paginated list of complete User objects. Filtering for a User by the UserName attribute is deprecated. Instead, use the GetUserId API action. If you have access to a member account, you can use this API operation from the member account. For more information, see Limiting access to the identity store from member accounts in the IAM Identity Center User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSsoIdentityStore.ListUsers(new ListUsersOperationRequest
    {
        XAmzTarget = XAmzTargetListUsers.AwsIdentityStoreListUsers,
    });
}
catch (ApiException<ListUsersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListUsersOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/ListUsersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListUsersError](src/AmazonIamIdentityCenter/Errors/ListUsersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateGroup(UpdateGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified group metadata and attributes in the specified identity store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSsoIdentityStore.UpdateGroup(new UpdateGroupOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateGroup.AwsIdentityStoreUpdateGroup,
    });
}
catch (ApiException<UpdateGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGroupOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/UpdateGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[UpdateGroupError](src/AmazonIamIdentityCenter/Errors/UpdateGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateUser(UpdateUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified user metadata and attributes in the specified identity store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsSsoIdentityStore.UpdateUser(new UpdateUserOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateUser.AwsIdentityStoreUpdateUser,
    });
}
catch (ApiException<UpdateUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateUserOperationRequest](src/AmazonIamIdentityCenter/Requests/AwsSsoIdentityStore/UpdateUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[UpdateUserError](src/AmazonIamIdentityCenter/Errors/UpdateUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## IdentityStoreApi

> Source: [IdentityStoreApi](src/AmazonIamIdentityCenter/Api/IdentityStoreApi.cs)

<details>
<summary><code>Task DescribeIdentityStore(DescribeIdentityStoreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about the specified identity store, including its Amazon Resource Name (ARN) and network configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IdentityStoreApi.DescribeIdentityStore(new DescribeIdentityStoreOperationRequest
    {
        XAmzTarget = XAmzTargetAwsSingleSignOnIdentityStoreApi.AwsIdentityStoreDescribeIdentityStore,
    });
}
catch (ApiException<DescribeIdentityStoreError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeIdentityStoreOperationRequest](src/AmazonIamIdentityCenter/Requests/IdentityStoreApi/DescribeIdentityStoreOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DescribeIdentityStoreError](src/AmazonIamIdentityCenter/Errors/DescribeIdentityStoreError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListIdentityStores(ListIdentityStoresOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the identity stores that you have access to. This operation returns only the identity store ID and Amazon Resource Name (ARN) of each identity store. To obtain additional information about an identity store, call DescribeIdentityStore. This operation returns results in paginated form. Use the NextToken parameter to retrieve additional pages of results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IdentityStoreApi.ListIdentityStores(new ListIdentityStoresOperationRequest
    {
        XAmzTarget = XAmzTargetListIdentityStores.AwsIdentityStoreListIdentityStores,
    });
}
catch (ApiException<ListIdentityStoresError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIdentityStoresOperationRequest](src/AmazonIamIdentityCenter/Requests/IdentityStoreApi/ListIdentityStoresOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListIdentityStoresError](src/AmazonIamIdentityCenter/Errors/ListIdentityStoresError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateIdentityStore(UpdateIdentityStoreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of the specified identity store, including its network configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IdentityStoreApi.UpdateIdentityStore(new UpdateIdentityStoreOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateIdentityStore.AwsIdentityStoreUpdateIdentityStore,
    });
}
catch (ApiException<UpdateIdentityStoreError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateIdentityStoreOperationRequest](src/AmazonIamIdentityCenter/Requests/IdentityStoreApi/UpdateIdentityStoreOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[UpdateIdentityStoreError](src/AmazonIamIdentityCenter/Errors/UpdateIdentityStoreError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Instance

> Source: [Instance](src/AmazonIamIdentityCenter/Api/Instance.cs)

<details>
<summary><code>Task CreateInstance(CreateInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an instance of IAM Identity Center for a standalone Amazon Web Services account that is not managed by Organizations or a member Amazon Web Services account in an organization. You can create only one instance per account and across all Amazon Web Services Regions. The CreateInstance request is rejected if the following apply: The instance is created within the organization management account. An instance already exists in the same account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Instance.CreateInstance(new CreateInstanceOperationRequest
    {
        XAmzTarget = XAmzTargetAwsSingleSignOnInstanceApi.SwbExternalServiceCreateInstance,
    });
}
catch (ApiException<CreateInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateInstanceOperationRequest](src/AmazonIamIdentityCenter/Requests/Instance/CreateInstanceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[CreateInstanceError](src/AmazonIamIdentityCenter/Errors/CreateInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteInstance(DeleteInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the instance of IAM Identity Center. Only the account that owns the instance can call this API. Neither the delegated administrator nor member account can delete the organization instance, but those roles can delete their own instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Instance.DeleteInstance(new DeleteInstanceOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteInstance.SwbExternalServiceDeleteInstance,
    });
}
catch (ApiException<DeleteInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteInstanceOperationRequest](src/AmazonIamIdentityCenter/Requests/Instance/DeleteInstanceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DeleteInstanceError](src/AmazonIamIdentityCenter/Errors/DeleteInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeInstance(DescribeInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the details of an instance of IAM Identity Center. The status can be one of the following: CREATE_IN_PROGRESS - The instance is in the process of being created. When the instance is ready for use, DescribeInstance returns the status of ACTIVE. While the instance is in the CREATE_IN_PROGRESS state, you can call only DescribeInstance and DeleteInstance operations. DELETE_IN_PROGRESS - The instance is being deleted. Returns AccessDeniedException after the delete operation completes. ACTIVE - The instance is active.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Instance.DescribeInstance(new DescribeInstanceOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeInstance.SwbExternalServiceDescribeInstance,
    });
}
catch (ApiException<DescribeInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeInstanceOperationRequest](src/AmazonIamIdentityCenter/Requests/Instance/DescribeInstanceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DescribeInstanceError](src/AmazonIamIdentityCenter/Errors/DescribeInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListInstances2(ListInstances2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the details of the organization and account instances of IAM Identity Center that were created in or visible to the account calling this API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Instance.ListInstances2(new ListInstances2Request
    {
        XAmzTarget = XAmzTargetListInstances.SwbExternalServiceListInstances,
    });
}
catch (ApiException<ListInstances2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInstances2Request](src/AmazonIamIdentityCenter/Requests/Instance/ListInstances2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListInstances2Error](src/AmazonIamIdentityCenter/Errors/ListInstances2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateInstance(UpdateInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update the details for the instance of IAM Identity Center that is owned by the Amazon Web Services account. In a single UpdateInstance request, you can perform only one of the following operations: Update the encryption configuration of the instance by specifying EncryptionConfiguration. Enable permission sets for the instance by specifying PermissionSetsEnabled. If you specify both EncryptionConfiguration and PermissionSetsEnabled in a request, the request returns a ValidationException. To perform both operations, call UpdateInstance separately for each. You can make the two calls in parallel.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Instance.UpdateInstance(new UpdateInstanceOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateInstance.SwbExternalServiceUpdateInstance,
    });
}
catch (ApiException<UpdateInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateInstanceOperationRequest](src/AmazonIamIdentityCenter/Requests/Instance/UpdateInstanceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[UpdateInstanceError](src/AmazonIamIdentityCenter/Errors/UpdateInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonIamIdentityCenter/Api/Operations.cs)

<details>
<summary><code>Task&lt;CreateTokenResponse&gt; CreateToken(CreateTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates and returns access and refresh tokens for clients that are authenticated using client secrets. The access token can be used to fetch short-lived credentials for the assigned AWS accounts or to access application APIs using bearer authentication.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateToken(new CreateTokenRequest
    {
        Body = new TokenRequest
        {
            ClientId = "_yzkThXVzLWVhc3QtMQEXAMPLECLIENTID",
            ClientSecret = "VERYLONGSECRETeyJraWQiOiJrZXktMTU2NDAyODA5OSIsImFsZyI6IkhTMzg0In0",
            GrantType = "urn:ietf:params:oauth:grant-type:device-code",
            DeviceCode = "yJraWQiOiJrZXktMTU2Njk2ODA4OCIsImFsZyI6IkhTMzIn0EXAMPLEDEVICECODE",
        },
    });
    // TODO: Handle 'response' of type CreateTokenResponse
}
catch (ApiException<CreateTokenError> ex)
{
    if (ex.Error.TryGetOidcAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type OidcAccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTokenRequest](src/AmazonIamIdentityCenter/Requests/Operations/CreateTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateTokenResponse](src/AmazonIamIdentityCenter/Models/CreateTokenResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[CreateTokenError](src/AmazonIamIdentityCenter/Errors/CreateTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateTokenWithIamResponse&gt; CreateTokenWithIam(CreateTokenWithIamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates and returns access and refresh tokens for authorized client applications that are authenticated using any IAM entity, such as a service role or user. These tokens might contain defined scopes that specify permissions such as read:profile or write:data. Through downscoping, you can use the scopes parameter to request tokens with reduced permissions compared to the original client application's permissions or, if applicable, the refresh token's scopes. The access token can be used to fetch short-lived credentials for the assigned Amazon Web Services accounts or to access application APIs using bearer authentication. This API is used with Signature Version 4. For more information, see Amazon Web Services Signature Version 4 for API Requests.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateTokenWithIam(new CreateTokenWithIamRequest
    {
        Body = new TokenAwsIamTRequest
        {
            ClientId = "arn:aws:sso::123456789012:application/ssoins-111111111111/apl-222222222222",
            GrantType = "authorization_code",
            Code = "yJraWQiOiJrZXktMTU2Njk2ODA4OCIsImFsZyI6IkhTMzg0In0EXAMPLEAUTHCODE",
            Scope = ["openid", "aws", "sts:identity_context"],
            RedirectUri = "https://mywebapp.example/redirect",
        },
    });
    // TODO: Handle 'response' of type CreateTokenWithIamResponse
}
catch (ApiException<CreateTokenWithIamError> ex)
{
    if (ex.Error.TryGetOidcAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type OidcAccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTokenWithIamRequest](src/AmazonIamIdentityCenter/Requests/Operations/CreateTokenWithIamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateTokenWithIamResponse](src/AmazonIamIdentityCenter/Models/CreateTokenWithIamResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[CreateTokenWithIamError](src/AmazonIamIdentityCenter/Errors/CreateTokenWithIamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeApplicationProvider(DescribeApplicationProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about a provider that can be used to connect an Amazon Web Services managed application or customer managed application to IAM Identity Center.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeApplicationProvider(new DescribeApplicationProviderOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeApplicationProvider.SwbExternalServiceDescribeApplicationProvider,
    });
}
catch (ApiException<DescribeApplicationProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeApplicationProviderOperationRequest](src/AmazonIamIdentityCenter/Requests/Operations/DescribeApplicationProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DescribeApplicationProviderError](src/AmazonIamIdentityCenter/Errors/DescribeApplicationProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetApplicationAssignmentConfiguration(GetApplicationAssignmentConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the configuration of PutApplicationAssignmentConfiguration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetApplicationAssignmentConfiguration(
        new GetApplicationAssignmentConfigurationOperationRequest
        {
            XAmzTarget = XAmzTargetGetApplicationAssignmentConfiguration.SwbExternalServiceGetApplicationAssignmentConfiguration,
        });
}
catch (ApiException<GetApplicationAssignmentConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApplicationAssignmentConfigurationOperationRequest](src/AmazonIamIdentityCenter/Requests/Operations/GetApplicationAssignmentConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[GetApplicationAssignmentConfigurationError](src/AmazonIamIdentityCenter/Errors/GetApplicationAssignmentConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetApplicationSessionConfiguration(GetApplicationSessionConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the session configuration for an application in IAM Identity Center. The session configuration determines how users can access an application. This includes whether user background sessions are enabled. User background sessions allow users to start a job on a supported Amazon Web Services managed application without having to remain signed in to an active session while the job runs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetApplicationSessionConfiguration(new GetApplicationSessionConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetGetApplicationSessionConfiguration.SwbExternalServiceGetApplicationSessionConfiguration,
    });
}
catch (ApiException<GetApplicationSessionConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApplicationSessionConfigurationOperationRequest](src/AmazonIamIdentityCenter/Requests/Operations/GetApplicationSessionConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[GetApplicationSessionConfigurationError](src/AmazonIamIdentityCenter/Errors/GetApplicationSessionConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRoleCredentialsResponse&gt; GetRoleCredentials(GetRoleCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the STS short-term credentials for a given role name that is assigned to the user.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetRoleCredentials(new GetRoleCredentialsRequest
    {
        RoleName = "some example string",
        AccountId = "some example string",
        XAmzSsoBearerToken = "some example string",
    });
    // TODO: Handle 'response' of type GetRoleCredentialsResponse
}
catch (ApiException<GetRoleCredentialsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRoleCredentialsRequest](src/AmazonIamIdentityCenter/Requests/Operations/GetRoleCredentialsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRoleCredentialsResponse](src/AmazonIamIdentityCenter/Models/GetRoleCredentialsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[GetRoleCredentialsError](src/AmazonIamIdentityCenter/Errors/GetRoleCredentialsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task IsMemberInGroups2(IsMemberInGroups2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Checks the user's membership in all requested groups and returns if the member exists in all queried groups. If you have access to a member account, you can use this API operation from the member account. For more information, see Limiting access to the identity store from member accounts in the IAM Identity Center User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.IsMemberInGroups2(new IsMemberInGroups2Request
    {
        XAmzTarget = XAmzTargetIsMemberInGroups.AwsIdentityStoreIsMemberInGroups,
    });
}
catch (ApiException<IsMemberInGroups2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[IsMemberInGroups2Request](src/AmazonIamIdentityCenter/Requests/Operations/IsMemberInGroups2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[IsMemberInGroups2Error](src/AmazonIamIdentityCenter/Errors/IsMemberInGroups2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAccountAssignmentsForPrincipal(ListAccountAssignmentsForPrincipalOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of the IAM Identity Center associated Amazon Web Services accounts that the principal has access to. This action must be called from the management account containing your organization instance of IAM Identity Center. This action is not valid for account instances of IAM Identity Center.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListAccountAssignmentsForPrincipal(new ListAccountAssignmentsForPrincipalOperationRequest
    {
        XAmzTarget = XAmzTargetListAccountAssignmentsForPrincipal.SwbExternalServiceListAccountAssignmentsForPrincipal,
    });
}
catch (ApiException<ListAccountAssignmentsForPrincipalError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccountAssignmentsForPrincipalOperationRequest](src/AmazonIamIdentityCenter/Requests/Operations/ListAccountAssignmentsForPrincipalOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListAccountAssignmentsForPrincipalError](src/AmazonIamIdentityCenter/Errors/ListAccountAssignmentsForPrincipalError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAccountRolesResponse&gt; ListAccountRoles(ListAccountRolesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all roles that are assigned to the user for a given AWS account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListAccountRoles(new ListAccountRolesRequest
    {
        AccountId = "some example string",
        XAmzSsoBearerToken = "some example string",
    });
    // TODO: Handle 'response' of type ListAccountRolesResponse
}
catch (ApiException<ListAccountRolesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccountRolesRequest](src/AmazonIamIdentityCenter/Requests/Operations/ListAccountRolesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAccountRolesResponse](src/AmazonIamIdentityCenter/Models/ListAccountRolesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListAccountRolesError](src/AmazonIamIdentityCenter/Errors/ListAccountRolesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAccountsResponse&gt; ListAccounts(ListAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all AWS accounts assigned to the user. These AWS accounts are assigned by the administrator of the account. For more information, see Assign User Access in the IAM Identity Center User Guide. This operation returns a paginated response.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListAccounts(new ListAccountsRequest
    {
        XAmzSsoBearerToken = "some example string",
    });
    // TODO: Handle 'response' of type ListAccountsResponse
}
catch (ApiException<ListAccountsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccountsRequest](src/AmazonIamIdentityCenter/Requests/Operations/ListAccountsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAccountsResponse](src/AmazonIamIdentityCenter/Models/ListAccountsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListAccountsError](src/AmazonIamIdentityCenter/Errors/ListAccountsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListApplicationProviders(ListApplicationProvidersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the application providers configured in the IAM Identity Center identity store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListApplicationProviders(new ListApplicationProvidersOperationRequest
    {
        XAmzTarget = XAmzTargetListApplicationProviders.SwbExternalServiceListApplicationProviders,
    });
}
catch (ApiException<ListApplicationProvidersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationProvidersOperationRequest](src/AmazonIamIdentityCenter/Requests/Operations/ListApplicationProvidersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListApplicationProvidersError](src/AmazonIamIdentityCenter/Errors/ListApplicationProvidersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; Logout(LogoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the locally stored SSO tokens from the client-side cache and sends an API call to the IAM Identity Center service to invalidate the corresponding server-side IAM Identity Center sign in session. If a user uses IAM Identity Center to access the AWS CLI, the user’s IAM Identity Center sign in session is used to obtain an IAM session, as specified in the corresponding IAM Identity Center permission set. More specifically, IAM Identity Center assumes an IAM role in the target account on behalf of the user, and the corresponding temporary AWS credentials are returned to the client. After user logout, any existing IAM role sessions that were created by using IAM Identity Center permission sets continue based on the duration configured in the permission set. For more information, see User authentications in the IAM Identity Center User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.Logout(new LogoutRequest { XAmzSsoBearerToken = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<LogoutError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[LogoutRequest](src/AmazonIamIdentityCenter/Requests/Operations/LogoutRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[LogoutError](src/AmazonIamIdentityCenter/Errors/LogoutError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ProvisionPermissionSet2(ProvisionPermissionSet2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The process by which a specified permission set is provisioned to the specified target.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ProvisionPermissionSet2(new ProvisionPermissionSet2Request
    {
        XAmzTarget = XAmzTargetProvisionPermissionSet.SwbExternalServiceProvisionPermissionSet,
    });
}
catch (ApiException<ProvisionPermissionSet2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ProvisionPermissionSet2Request](src/AmazonIamIdentityCenter/Requests/Operations/ProvisionPermissionSet2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ProvisionPermissionSet2Error](src/AmazonIamIdentityCenter/Errors/ProvisionPermissionSet2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutApplicationAssignmentConfiguration(PutApplicationAssignmentConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configure how users gain access to an application. If AssignmentsRequired is true (default value), users don’t have access to the application unless an assignment is created using the CreateApplicationAssignment API. If false, all users have access to the application. If an assignment is created using CreateApplicationAssignment., the user retains access if AssignmentsRequired is set to true.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutApplicationAssignmentConfiguration(
        new PutApplicationAssignmentConfigurationOperationRequest
        {
            XAmzTarget = XAmzTargetPutApplicationAssignmentConfiguration.SwbExternalServicePutApplicationAssignmentConfiguration,
        });
}
catch (ApiException<PutApplicationAssignmentConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutApplicationAssignmentConfigurationOperationRequest](src/AmazonIamIdentityCenter/Requests/Operations/PutApplicationAssignmentConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[PutApplicationAssignmentConfigurationError](src/AmazonIamIdentityCenter/Errors/PutApplicationAssignmentConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutApplicationSessionConfiguration(PutApplicationSessionConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the session configuration for an application in IAM Identity Center. The session configuration determines how users can access an application. This includes whether user background sessions are enabled. User background sessions allow users to start a job on a supported Amazon Web Services managed application without having to remain signed in to an active session while the job runs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutApplicationSessionConfiguration(new PutApplicationSessionConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetPutApplicationSessionConfiguration.SwbExternalServicePutApplicationSessionConfiguration,
    });
}
catch (ApiException<PutApplicationSessionConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutApplicationSessionConfigurationOperationRequest](src/AmazonIamIdentityCenter/Requests/Operations/PutApplicationSessionConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[PutApplicationSessionConfigurationError](src/AmazonIamIdentityCenter/Errors/PutApplicationSessionConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterClientResponse&gt; RegisterClient(RegisterClientRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers a public client with IAM Identity Center. This allows clients to perform authorization using the authorization code grant with Proof Key for Code Exchange (PKCE) or the device code grant.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RegisterClient(new RegisterClientRequest
    {
        Body = new ClientRegisterRequest
        {
            ClientName = "My IDE Plugin",
            ClientType = "public",
            Scopes = ["sso:account:access", "codewhisperer:completions"],
            RedirectUris = ["127.0.0.1:PORT/oauth/callback"],
            GrantTypes = ["authorization_code", "refresh_token"],
            IssuerUrl = "https://identitycenter.amazonaws.com/ssoins-1111111111111111",
            EntitledApplicationArn = "arn:aws:sso::ACCOUNTID:application/ssoins-1111111111111111/apl-1111111111111111",
        },
    });
    // TODO: Handle 'response' of type RegisterClientResponse
}
catch (ApiException<RegisterClientError> ex)
{
    if (ex.Error.TryGetInvalidClientMetadataException(out var error))
    {
        // TODO: Handle 'error' of type InvalidClientMetadataException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterClientRequest](src/AmazonIamIdentityCenter/Requests/Operations/RegisterClientRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterClientResponse](src/AmazonIamIdentityCenter/Models/RegisterClientResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[RegisterClientError](src/AmazonIamIdentityCenter/Errors/RegisterClientError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartDeviceAuthorizationResponse&gt; StartDeviceAuthorization(StartDeviceAuthorizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Initiates device authorization by requesting a pair of verification codes from the authorization service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartDeviceAuthorization(new StartDeviceAuthorizationRequest
    {
        Body = new DeviceAuthorizationRequest
        {
            ClientId = "_yzkThXVzLWVhc3QtMQEXAMPLECLIENTID",
            ClientSecret = "VERYLONGSECRETeyJraWQiOiJrZXktMTU2NDAyODA5OSIsImFsZyI6IkhTMzg0In0",
            StartUrl = "https://identitycenter.amazonaws.com/ssoins-111111111111",
        },
    });
    // TODO: Handle 'response' of type StartDeviceAuthorizationResponse
}
catch (ApiException<StartDeviceAuthorizationError> ex)
{
    if (ex.Error.TryGetOidcInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type OidcInvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartDeviceAuthorizationRequest](src/AmazonIamIdentityCenter/Requests/Operations/StartDeviceAuthorizationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartDeviceAuthorizationResponse](src/AmazonIamIdentityCenter/Models/StartDeviceAuthorizationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[StartDeviceAuthorizationError](src/AmazonIamIdentityCenter/Errors/StartDeviceAuthorizationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Region

> Source: [Region](src/AmazonIamIdentityCenter/Api/Region.cs)

<details>
<summary><code>Task AddRegion(AddRegionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a Region to an IAM Identity Center instance. This operation initiates an asynchronous workflow to replicate the IAM Identity Center instance to the target Region. The Region status is set to ADDING at first and changes to ACTIVE when the workflow completes. To use this operation, your IAM Identity Center instance and the target Region must meet the requirements described in the IAM Identity Center User Guide. The following actions are related to AddRegion: RemoveRegion DescribeRegion ListRegions

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Region.AddRegion(new AddRegionOperationRequest
    {
        XAmzTarget = XAmzTargetAwsSingleSignOnRegionApi.SwbExternalServiceAddRegion,
    });
}
catch (ApiException<AddRegionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddRegionOperationRequest](src/AmazonIamIdentityCenter/Requests/Region/AddRegionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[AddRegionError](src/AmazonIamIdentityCenter/Errors/AddRegionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeRegion(DescribeRegionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about a specific Region enabled in an IAM Identity Center instance. Details include the Region name, current status (ACTIVE, ADDING, or REMOVING), the date when the Region was added, and whether it is the primary Region. The request must be made from one of the enabled Regions of the IAM Identity Center instance. The following actions are related to DescribeRegion: AddRegion RemoveRegion ListRegions

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Region.DescribeRegion(new DescribeRegionOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeRegion.SwbExternalServiceDescribeRegion,
    });
}
catch (ApiException<DescribeRegionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeRegionOperationRequest](src/AmazonIamIdentityCenter/Requests/Region/DescribeRegionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DescribeRegionError](src/AmazonIamIdentityCenter/Errors/DescribeRegionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListRegions(ListRegionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all enabled Regions of an IAM Identity Center instance, including those that are being added or removed. This operation returns Regions with ACTIVE, ADDING, or REMOVING status. The following actions are related to ListRegions: AddRegion RemoveRegion DescribeRegion

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Region.ListRegions(new ListRegionsOperationRequest
    {
        XAmzTarget = XAmzTargetListRegions.SwbExternalServiceListRegions,
    });
}
catch (ApiException<ListRegionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRegionsOperationRequest](src/AmazonIamIdentityCenter/Requests/Region/ListRegionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListRegionsError](src/AmazonIamIdentityCenter/Errors/ListRegionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveRegion(RemoveRegionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes an additional Region from an IAM Identity Center instance. This operation initiates an asynchronous workflow to clean up IAM Identity Center resources in the specified additional Region. The Region status is set to REMOVING and the Region record is deleted when the workflow completes. The request must be made from the primary Region. The target Region cannot be the primary Region, and no other add or remove Region workflows can be in progress. The following actions are related to RemoveRegion: AddRegion DescribeRegion ListRegions

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Region.RemoveRegion(new RemoveRegionOperationRequest
    {
        XAmzTarget = XAmzTargetRemoveRegion.SwbExternalServiceRemoveRegion,
    });
}
catch (ApiException<RemoveRegionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveRegionOperationRequest](src/AmazonIamIdentityCenter/Requests/Region/RemoveRegionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[RemoveRegionError](src/AmazonIamIdentityCenter/Errors/RemoveRegionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TrustedTokenIssuer

> Source: [TrustedTokenIssuer](src/AmazonIamIdentityCenter/Api/TrustedTokenIssuer.cs)

<details>
<summary><code>Task CreateTrustedTokenIssuer(CreateTrustedTokenIssuerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a connection to a trusted token issuer in an instance of IAM Identity Center. A trusted token issuer enables trusted identity propagation to be used with applications that authenticate outside of Amazon Web Services. This trusted token issuer describes an external identity provider (IdP) that can generate claims or assertions in the form of access tokens for a user. Applications enabled for IAM Identity Center can use these tokens for authentication.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TrustedTokenIssuer.CreateTrustedTokenIssuer(new CreateTrustedTokenIssuerOperationRequest
    {
        XAmzTarget = XAmzTargetAwsSingleSignOnTrustedTokenIssuerApi.SwbExternalServiceCreateTrustedTokenIssuer,
    });
}
catch (ApiException<CreateTrustedTokenIssuerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTrustedTokenIssuerOperationRequest](src/AmazonIamIdentityCenter/Requests/TrustedTokenIssuer/CreateTrustedTokenIssuerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[CreateTrustedTokenIssuerError](src/AmazonIamIdentityCenter/Errors/CreateTrustedTokenIssuerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteTrustedTokenIssuer(DeleteTrustedTokenIssuerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a trusted token issuer configuration from an instance of IAM Identity Center. Deleting this trusted token issuer configuration will cause users to lose access to any applications that are configured to use the trusted token issuer.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TrustedTokenIssuer.DeleteTrustedTokenIssuer(new DeleteTrustedTokenIssuerOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteTrustedTokenIssuer.SwbExternalServiceDeleteTrustedTokenIssuer,
    });
}
catch (ApiException<DeleteTrustedTokenIssuerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTrustedTokenIssuerOperationRequest](src/AmazonIamIdentityCenter/Requests/TrustedTokenIssuer/DeleteTrustedTokenIssuerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DeleteTrustedTokenIssuerError](src/AmazonIamIdentityCenter/Errors/DeleteTrustedTokenIssuerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeTrustedTokenIssuer(DescribeTrustedTokenIssuerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about a trusted token issuer configuration stored in an instance of IAM Identity Center. Details include the name of the trusted token issuer, the issuer URL, and the path of the source attribute and the destination attribute for a trusted token issuer configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TrustedTokenIssuer.DescribeTrustedTokenIssuer(new DescribeTrustedTokenIssuerOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeTrustedTokenIssuer.SwbExternalServiceDescribeTrustedTokenIssuer,
    });
}
catch (ApiException<DescribeTrustedTokenIssuerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTrustedTokenIssuerOperationRequest](src/AmazonIamIdentityCenter/Requests/TrustedTokenIssuer/DescribeTrustedTokenIssuerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[DescribeTrustedTokenIssuerError](src/AmazonIamIdentityCenter/Errors/DescribeTrustedTokenIssuerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTrustedTokenIssuers(ListTrustedTokenIssuersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the trusted token issuers configured in an instance of IAM Identity Center.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TrustedTokenIssuer.ListTrustedTokenIssuers(new ListTrustedTokenIssuersOperationRequest
    {
        XAmzTarget = XAmzTargetListTrustedTokenIssuers.SwbExternalServiceListTrustedTokenIssuers,
    });
}
catch (ApiException<ListTrustedTokenIssuersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTrustedTokenIssuersOperationRequest](src/AmazonIamIdentityCenter/Requests/TrustedTokenIssuer/ListTrustedTokenIssuersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[ListTrustedTokenIssuersError](src/AmazonIamIdentityCenter/Errors/ListTrustedTokenIssuersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateTrustedTokenIssuer(UpdateTrustedTokenIssuerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the name of the trusted token issuer, or the path of a source attribute or destination attribute for a trusted token issuer configuration. Updating this trusted token issuer configuration might cause users to lose access to any applications that are configured to use the trusted token issuer.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TrustedTokenIssuer.UpdateTrustedTokenIssuer(new UpdateTrustedTokenIssuerOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateTrustedTokenIssuer.SwbExternalServiceUpdateTrustedTokenIssuer,
    });
}
catch (ApiException<UpdateTrustedTokenIssuerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTrustedTokenIssuerOperationRequest](src/AmazonIamIdentityCenter/Requests/TrustedTokenIssuer/UpdateTrustedTokenIssuerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIamIdentityCenter/Core/Exceptions/ApiException.cs)&lt;[UpdateTrustedTokenIssuerError](src/AmazonIamIdentityCenter/Errors/UpdateTrustedTokenIssuerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

