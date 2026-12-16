<!-- Generated file — do not edit; regenerated with the SDK. -->

# BillingGroups — operations

Accessor: `client.BillingGroups` · Source: `src/AmazonIotCore/Api/BillingGroups.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddThingToBillingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `AddThingToBillingGroup(AddThingToBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AddThingToBillingGroupError>> AddThingToBillingGroupAsResult(AddThingToBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddThingToBillingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddThingToBillingGroupRequest` | `src/AmazonIotCore/Requests/BillingGroups/AddThingToBillingGroupRequest.cs` |
| `BillingGroupsAddThingToBillingGroupRequest` | `src/AmazonIotCore/Models/BillingGroupsAddThingToBillingGroupRequest.cs` |
| `AddThingToBillingGroupError` | `src/AmazonIotCore/Errors/AddThingToBillingGroupError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### CreateBillingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateBillingGroup(CreateBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BillingGroupName`
- **Returns**: `CreateBillingGroupResponse`
- **Result**: `Task<ApiResult<CreateBillingGroupResponse, CreateBillingGroupError>> CreateBillingGroupAsResult(CreateBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateBillingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBillingGroupRequest` | `src/AmazonIotCore/Requests/BillingGroups/CreateBillingGroupRequest.cs` |
| `BillingGroupsRequest` | `src/AmazonIotCore/Models/BillingGroupsRequest.cs` |
| `CreateBillingGroupResponse` | `src/AmazonIotCore/Models/CreateBillingGroupResponse.cs` |
| `CreateBillingGroupError` | `src/AmazonIotCore/Errors/CreateBillingGroupError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DeleteBillingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteBillingGroup(DeleteBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BillingGroupName`
- **Query params (wire ← C#)**: `expectedVersion` ← `ExpectedVersion`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteBillingGroupError>> DeleteBillingGroupAsResult(DeleteBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteBillingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetVersionConflictException([NotNullWhen(true)] out VersionConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBillingGroupRequest` | `src/AmazonIotCore/Requests/BillingGroups/DeleteBillingGroupRequest.cs` |
| `DeleteBillingGroupError` | `src/AmazonIotCore/Errors/DeleteBillingGroupError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `VersionConflictException` | `src/AmazonIotCore/Models/VersionConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DescribeBillingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeBillingGroup(DescribeBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BillingGroupName`
- **Returns**: `DescribeBillingGroupResponse`
- **Result**: `Task<ApiResult<DescribeBillingGroupResponse, DescribeBillingGroupError>> DescribeBillingGroupAsResult(DescribeBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeBillingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeBillingGroupRequest` | `src/AmazonIotCore/Requests/BillingGroups/DescribeBillingGroupRequest.cs` |
| `DescribeBillingGroupResponse` | `src/AmazonIotCore/Models/DescribeBillingGroupResponse.cs` |
| `DescribeBillingGroupError` | `src/AmazonIotCore/Errors/DescribeBillingGroupError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListBillingGroups

- **Auth**: `options.Sigv4`
- **Signature**: `ListBillingGroups(ListBillingGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `namePrefixFilter` ← `NamePrefixFilter`
- **Returns**: `ListBillingGroupsResponse`
- **Result**: `Task<ApiResult<ListBillingGroupsResponse, ListBillingGroupsError>> ListBillingGroupsAsResult(ListBillingGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBillingGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBillingGroupsRequest` | `src/AmazonIotCore/Requests/BillingGroups/ListBillingGroupsRequest.cs` |
| `ListBillingGroupsResponse` | `src/AmazonIotCore/Models/ListBillingGroupsResponse.cs` |
| `ListBillingGroupsError` | `src/AmazonIotCore/Errors/ListBillingGroupsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListThingsInBillingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `ListThingsInBillingGroup(ListThingsInBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BillingGroupName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListThingsInBillingGroupResponse`
- **Result**: `Task<ApiResult<ListThingsInBillingGroupResponse, ListThingsInBillingGroupError>> ListThingsInBillingGroupAsResult(ListThingsInBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListThingsInBillingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingsInBillingGroupRequest` | `src/AmazonIotCore/Requests/BillingGroups/ListThingsInBillingGroupRequest.cs` |
| `ListThingsInBillingGroupResponse` | `src/AmazonIotCore/Models/ListThingsInBillingGroupResponse.cs` |
| `ListThingsInBillingGroupError` | `src/AmazonIotCore/Errors/ListThingsInBillingGroupError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### RemoveThingFromBillingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveThingFromBillingGroup(RemoveThingFromBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, RemoveThingFromBillingGroupError>> RemoveThingFromBillingGroupAsResult(RemoveThingFromBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveThingFromBillingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveThingFromBillingGroupRequest` | `src/AmazonIotCore/Requests/BillingGroups/RemoveThingFromBillingGroupRequest.cs` |
| `BillingGroupsRemoveThingFromBillingGroupRequest` | `src/AmazonIotCore/Models/BillingGroupsRemoveThingFromBillingGroupRequest.cs` |
| `RemoveThingFromBillingGroupError` | `src/AmazonIotCore/Errors/RemoveThingFromBillingGroupError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### UpdateBillingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateBillingGroup(UpdateBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BillingGroupName`
- **Returns**: `UpdateBillingGroupResponse`
- **Result**: `Task<ApiResult<UpdateBillingGroupResponse, UpdateBillingGroupError>> UpdateBillingGroupAsResult(UpdateBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateBillingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetVersionConflictException([NotNullWhen(true)] out VersionConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBillingGroupRequest` | `src/AmazonIotCore/Requests/BillingGroups/UpdateBillingGroupRequest.cs` |
| `BillingGroupsRequestUpdateBillingGroup` | `src/AmazonIotCore/Models/BillingGroupsRequestUpdateBillingGroup.cs` |
| `UpdateBillingGroupResponse` | `src/AmazonIotCore/Models/UpdateBillingGroupResponse.cs` |
| `UpdateBillingGroupError` | `src/AmazonIotCore/Errors/UpdateBillingGroupError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `VersionConflictException` | `src/AmazonIotCore/Models/VersionConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

