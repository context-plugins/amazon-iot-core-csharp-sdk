<!-- Generated file — do not edit; regenerated with the SDK. -->

# ThingGroups — operations

Accessor: `client.ThingGroups` · Source: `src/AmazonIotCore/Api/ThingGroups.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddThingToThingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `AddThingToThingGroup(AddThingToThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AddThingToThingGroupError>> AddThingToThingGroupAsResult(AddThingToThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddThingToThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddThingToThingGroupRequest` | `src/AmazonIotCore/Requests/ThingGroups/AddThingToThingGroupRequest.cs` |
| `ThingGroupsAddThingToThingGroupRequest` | `src/AmazonIotCore/Models/ThingGroupsAddThingToThingGroupRequest.cs` |
| `AddThingToThingGroupError` | `src/AmazonIotCore/Errors/AddThingToThingGroupError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### CreateThingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateThingGroup(CreateThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingGroupName`
- **Returns**: `CreateThingGroupResponse`
- **Result**: `Task<ApiResult<CreateThingGroupResponse, CreateThingGroupError>> CreateThingGroupAsResult(CreateThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateThingGroupRequest` | `src/AmazonIotCore/Requests/ThingGroups/CreateThingGroupRequest.cs` |
| `ThingGroupsRequest` | `src/AmazonIotCore/Models/ThingGroupsRequest.cs` |
| `CreateThingGroupResponse` | `src/AmazonIotCore/Models/CreateThingGroupResponse.cs` |
| `CreateThingGroupError` | `src/AmazonIotCore/Errors/CreateThingGroupError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DeleteThingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteThingGroup(DeleteThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingGroupName`
- **Query params (wire ← C#)**: `expectedVersion` ← `ExpectedVersion`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteThingGroupError>> DeleteThingGroupAsResult(DeleteThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetVersionConflictException([NotNullWhen(true)] out VersionConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteThingGroupRequest` | `src/AmazonIotCore/Requests/ThingGroups/DeleteThingGroupRequest.cs` |
| `DeleteThingGroupError` | `src/AmazonIotCore/Errors/DeleteThingGroupError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `VersionConflictException` | `src/AmazonIotCore/Models/VersionConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DescribeThingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeThingGroup(DescribeThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingGroupName`
- **Returns**: `DescribeThingGroupResponse`
- **Result**: `Task<ApiResult<DescribeThingGroupResponse, DescribeThingGroupError>> DescribeThingGroupAsResult(DescribeThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeThingGroupRequest` | `src/AmazonIotCore/Requests/ThingGroups/DescribeThingGroupRequest.cs` |
| `DescribeThingGroupResponse` | `src/AmazonIotCore/Models/DescribeThingGroupResponse.cs` |
| `DescribeThingGroupError` | `src/AmazonIotCore/Errors/DescribeThingGroupError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListThingGroups

- **Auth**: `options.Sigv4`
- **Signature**: `ListThingGroups(ListThingGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `parentGroup` ← `ParentGroup`, `namePrefixFilter` ← `NamePrefixFilter`, `recursive` ← `Recursive`
- **Returns**: `ListThingGroupsResponse`
- **Result**: `Task<ApiResult<ListThingGroupsResponse, ListThingGroupsError>> ListThingGroupsAsResult(ListThingGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListThingGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingGroupsRequest` | `src/AmazonIotCore/Requests/ThingGroups/ListThingGroupsRequest.cs` |
| `ListThingGroupsResponse` | `src/AmazonIotCore/Models/ListThingGroupsResponse.cs` |
| `ListThingGroupsError` | `src/AmazonIotCore/Errors/ListThingGroupsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListThingGroupsForThing

- **Auth**: `options.Sigv4`
- **Signature**: `ListThingGroupsForThing(ListThingGroupsForThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListThingGroupsForThingResponse`
- **Result**: `Task<ApiResult<ListThingGroupsForThingResponse, ListThingGroupsForThingError>> ListThingGroupsForThingAsResult(ListThingGroupsForThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListThingGroupsForThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingGroupsForThingRequest` | `src/AmazonIotCore/Requests/ThingGroups/ListThingGroupsForThingRequest.cs` |
| `ListThingGroupsForThingResponse` | `src/AmazonIotCore/Models/ListThingGroupsForThingResponse.cs` |
| `ListThingGroupsForThingError` | `src/AmazonIotCore/Errors/ListThingGroupsForThingError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListThingsInThingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `ListThingsInThingGroup(ListThingsInThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingGroupName`
- **Query params (wire ← C#)**: `recursive` ← `Recursive`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListThingsInThingGroupResponse`
- **Result**: `Task<ApiResult<ListThingsInThingGroupResponse, ListThingsInThingGroupError>> ListThingsInThingGroupAsResult(ListThingsInThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListThingsInThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingsInThingGroupRequest` | `src/AmazonIotCore/Requests/ThingGroups/ListThingsInThingGroupRequest.cs` |
| `ListThingsInThingGroupResponse` | `src/AmazonIotCore/Models/ListThingsInThingGroupResponse.cs` |
| `ListThingsInThingGroupError` | `src/AmazonIotCore/Errors/ListThingsInThingGroupError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### RemoveThingFromThingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveThingFromThingGroup(RemoveThingFromThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, RemoveThingFromThingGroupError>> RemoveThingFromThingGroupAsResult(RemoveThingFromThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveThingFromThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveThingFromThingGroupRequest` | `src/AmazonIotCore/Requests/ThingGroups/RemoveThingFromThingGroupRequest.cs` |
| `ThingGroupsRemoveThingFromThingGroupRequest` | `src/AmazonIotCore/Models/ThingGroupsRemoveThingFromThingGroupRequest.cs` |
| `RemoveThingFromThingGroupError` | `src/AmazonIotCore/Errors/RemoveThingFromThingGroupError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### UpdateThingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateThingGroup(UpdateThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingGroupName`
- **Returns**: `UpdateThingGroupResponse`
- **Result**: `Task<ApiResult<UpdateThingGroupResponse, UpdateThingGroupError>> UpdateThingGroupAsResult(UpdateThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetVersionConflictException([NotNullWhen(true)] out VersionConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateThingGroupRequest` | `src/AmazonIotCore/Requests/ThingGroups/UpdateThingGroupRequest.cs` |
| `ThingGroupsRequestUpdateThingGroup` | `src/AmazonIotCore/Models/ThingGroupsRequestUpdateThingGroup.cs` |
| `UpdateThingGroupResponse` | `src/AmazonIotCore/Models/UpdateThingGroupResponse.cs` |
| `UpdateThingGroupError` | `src/AmazonIotCore/Errors/UpdateThingGroupError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `VersionConflictException` | `src/AmazonIotCore/Models/VersionConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### UpdateThingGroupsForThing

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateThingGroupsForThing(UpdateThingGroupsForThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateThingGroupsForThingError>> UpdateThingGroupsForThingAsResult(UpdateThingGroupsForThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateThingGroupsForThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateThingGroupsForThingRequest` | `src/AmazonIotCore/Requests/ThingGroups/UpdateThingGroupsForThingRequest.cs` |
| `ThingGroupsUpdateThingGroupsForThingRequest` | `src/AmazonIotCore/Models/ThingGroupsUpdateThingGroupsForThingRequest.cs` |
| `UpdateThingGroupsForThingError` | `src/AmazonIotCore/Errors/UpdateThingGroupsForThingError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

