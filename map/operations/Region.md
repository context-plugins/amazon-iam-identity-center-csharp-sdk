<!-- Generated file — do not edit; regenerated with the SDK. -->

# Region — operations

Accessor: `client.Region` · Source: `src/AmazonIamIdentityCenter/Api/Region.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddRegion

- **Auth**: `options.Sigv4`
- **Signature**: `AddRegion(AddRegionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AddRegionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddRegionOperationRequest` | `src/AmazonIamIdentityCenter/Requests/Region/AddRegionOperationRequest.cs` |
| `XAmzTargetAwsSingleSignOnRegionApi` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetAwsSingleSignOnRegionApi.cs` |
| `AddRegionError` | `src/AmazonIamIdentityCenter/Errors/AddRegionError.cs` |

### DescribeRegion

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRegion(DescribeRegionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeRegionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeRegionOperationRequest` | `src/AmazonIamIdentityCenter/Requests/Region/DescribeRegionOperationRequest.cs` |
| `XAmzTargetDescribeRegion` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetDescribeRegion.cs` |
| `DescribeRegionError` | `src/AmazonIamIdentityCenter/Errors/DescribeRegionError.cs` |

### ListRegions

- **Auth**: `options.Sigv4`
- **Signature**: `ListRegions(ListRegionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListRegionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRegionsOperationRequest` | `src/AmazonIamIdentityCenter/Requests/Region/ListRegionsOperationRequest.cs` |
| `XAmzTargetListRegions` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetListRegions.cs` |
| `ListRegionsError` | `src/AmazonIamIdentityCenter/Errors/ListRegionsError.cs` |

### RemoveRegion

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveRegion(RemoveRegionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RemoveRegionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveRegionOperationRequest` | `src/AmazonIamIdentityCenter/Requests/Region/RemoveRegionOperationRequest.cs` |
| `XAmzTargetRemoveRegion` | `src/AmazonIamIdentityCenter/Models/Enums/XAmzTargetRemoveRegion.cs` |
| `RemoveRegionError` | `src/AmazonIamIdentityCenter/Errors/RemoveRegionError.cs` |

