<!-- Generated file — do not edit; regenerated with the SDK. -->

# DynamicThingGroups — operations

Accessor: `client.DynamicThingGroups` · Source: `src/AmazonIotCore/Api/DynamicThingGroups.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDynamicThingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDynamicThingGroup(CreateDynamicThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingGroupName`
- **Returns**: `CreateDynamicThingGroupResponse`
- **Result**: `Task<ApiResult<CreateDynamicThingGroupResponse, CreateDynamicThingGroupError>> CreateDynamicThingGroupAsResult(CreateDynamicThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDynamicThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidQueryException([NotNullWhen(true)] out InvalidQueryException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDynamicThingGroupRequest` | `src/AmazonIotCore/Requests/DynamicThingGroups/CreateDynamicThingGroupRequest.cs` |
| `DynamicThingGroupsRequest` | `src/AmazonIotCore/Models/DynamicThingGroupsRequest.cs` |
| `CreateDynamicThingGroupResponse` | `src/AmazonIotCore/Models/CreateDynamicThingGroupResponse.cs` |
| `CreateDynamicThingGroupError` | `src/AmazonIotCore/Errors/CreateDynamicThingGroupError.cs` |
| `InvalidQueryException` | `src/AmazonIotCore/Models/InvalidQueryException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DeleteDynamicThingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDynamicThingGroup(DeleteDynamicThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingGroupName`
- **Query params (wire ← C#)**: `expectedVersion` ← `ExpectedVersion`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteDynamicThingGroupError>> DeleteDynamicThingGroupAsResult(DeleteDynamicThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDynamicThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetVersionConflictException([NotNullWhen(true)] out VersionConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDynamicThingGroupRequest` | `src/AmazonIotCore/Requests/DynamicThingGroups/DeleteDynamicThingGroupRequest.cs` |
| `DeleteDynamicThingGroupError` | `src/AmazonIotCore/Errors/DeleteDynamicThingGroupError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `VersionConflictException` | `src/AmazonIotCore/Models/VersionConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### UpdateDynamicThingGroup

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDynamicThingGroup(UpdateDynamicThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingGroupName`
- **Returns**: `UpdateDynamicThingGroupResponse`
- **Result**: `Task<ApiResult<UpdateDynamicThingGroupResponse, UpdateDynamicThingGroupError>> UpdateDynamicThingGroupAsResult(UpdateDynamicThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDynamicThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidQueryException([NotNullWhen(true)] out InvalidQueryException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetVersionConflictException([NotNullWhen(true)] out VersionConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDynamicThingGroupRequest` | `src/AmazonIotCore/Requests/DynamicThingGroups/UpdateDynamicThingGroupRequest.cs` |
| `DynamicThingGroupsRequestUpdateDynamicThingGroup` | `src/AmazonIotCore/Models/DynamicThingGroupsRequestUpdateDynamicThingGroup.cs` |
| `UpdateDynamicThingGroupResponse` | `src/AmazonIotCore/Models/UpdateDynamicThingGroupResponse.cs` |
| `UpdateDynamicThingGroupError` | `src/AmazonIotCore/Errors/UpdateDynamicThingGroupError.cs` |
| `InvalidQueryException` | `src/AmazonIotCore/Models/InvalidQueryException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `VersionConflictException` | `src/AmazonIotCore/Models/VersionConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

