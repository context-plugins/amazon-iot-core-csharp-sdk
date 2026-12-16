<!-- Generated file — do not edit; regenerated with the SDK. -->

# OtaUpdates — operations

Accessor: `client.OtaUpdates` · Source: `src/AmazonIotCore/Api/OtaUpdates.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateOtaUpdate

- **Auth**: `options.Sigv4`
- **Signature**: `CreateOtaUpdate(CreateOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OtaUpdateId`
- **Returns**: `CreateOtaUpdateResponse`
- **Result**: `Task<ApiResult<CreateOtaUpdateResponse, CreateOtaUpdateError>> CreateOtaUpdateAsResult(CreateOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateOtaUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOtaUpdateRequest` | `src/AmazonIotCore/Requests/OtaUpdates/CreateOtaUpdateRequest.cs` |
| `OtaUpdatesRequest` | `src/AmazonIotCore/Models/OtaUpdatesRequest.cs` |
| `CreateOtaUpdateResponse` | `src/AmazonIotCore/Models/CreateOtaUpdateResponse.cs` |
| `CreateOtaUpdateError` | `src/AmazonIotCore/Errors/CreateOtaUpdateError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DeleteOtaUpdate

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteOtaUpdate(DeleteOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OtaUpdateId`
- **Query params (wire ← C#)**: `deleteStream` ← `DeleteStream`, `forceDeleteAWSJob` ← `ForceDeleteAwsJob`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteOtaUpdateError>> DeleteOtaUpdateAsResult(DeleteOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteOtaUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetVersionConflictException([NotNullWhen(true)] out VersionConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteOtaUpdateRequest` | `src/AmazonIotCore/Requests/OtaUpdates/DeleteOtaUpdateRequest.cs` |
| `DeleteOtaUpdateError` | `src/AmazonIotCore/Errors/DeleteOtaUpdateError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `VersionConflictException` | `src/AmazonIotCore/Models/VersionConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### GetOtaUpdate

- **Auth**: `options.Sigv4`
- **Signature**: `GetOtaUpdate(GetOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OtaUpdateId`
- **Returns**: `GetOtaUpdateResponse`
- **Result**: `Task<ApiResult<GetOtaUpdateResponse, GetOtaUpdateError>> GetOtaUpdateAsResult(GetOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetOtaUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOtaUpdateRequest` | `src/AmazonIotCore/Requests/OtaUpdates/GetOtaUpdateRequest.cs` |
| `GetOtaUpdateResponse` | `src/AmazonIotCore/Models/GetOtaUpdateResponse.cs` |
| `GetOtaUpdateError` | `src/AmazonIotCore/Errors/GetOtaUpdateError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListOtaUpdates

- **Auth**: `options.Sigv4`
- **Signature**: `ListOtaUpdates(ListOtaUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `otaUpdateStatus` ← `OtaUpdateStatus`
- **Returns**: `ListOtaUpdatesResponse`
- **Result**: `Task<ApiResult<ListOtaUpdatesResponse, ListOtaUpdatesError>> ListOtaUpdatesAsResult(ListOtaUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListOtaUpdatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOtaUpdatesRequest` | `src/AmazonIotCore/Requests/OtaUpdates/ListOtaUpdatesRequest.cs` |
| `OtaUpdateStatusListOtaUpdates` | `src/AmazonIotCore/Models/Enums/OtaUpdateStatusListOtaUpdates.cs` |
| `ListOtaUpdatesResponse` | `src/AmazonIotCore/Models/ListOtaUpdatesResponse.cs` |
| `ListOtaUpdatesError` | `src/AmazonIotCore/Errors/ListOtaUpdatesError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

