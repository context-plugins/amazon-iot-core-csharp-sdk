<!-- Generated file — do not edit; regenerated with the SDK. -->

# LogLevels — operations

Accessor: `client.LogLevels` · Source: `src/AmazonIotCore/Api/LogLevels.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetLogLevelsByResourceTypes

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetLogLevelsByResourceTypes(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetLogLevelsByResourceTypesResponse`
- **Result**: `Task<ApiResult<GetLogLevelsByResourceTypesResponse, GetLogLevelsByResourceTypesError>> GetLogLevelsByResourceTypesAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLogLevelsByResourceTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLogLevelsByResourceTypesResponse` | `src/AmazonIotCore/Models/GetLogLevelsByResourceTypesResponse.cs` |
| `GetLogLevelsByResourceTypesError` | `src/AmazonIotCore/Errors/GetLogLevelsByResourceTypesError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### GetResourceLogLevel

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetResourceLogLevel(GetResourceLogLevelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceIdentifier`, `ResourceType`
- **Query params (wire ← C#)**: `resourceType` ← `ResourceType`
- **Returns**: `GetResourceLogLevelResponse`
- **Result**: `Task<ApiResult<GetResourceLogLevelResponse, GetResourceLogLevelError>> GetResourceLogLevelAsResult(GetResourceLogLevelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetResourceLogLevelError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourceLogLevelRequest` | `src/AmazonIotCore/Requests/LogLevels/GetResourceLogLevelRequest.cs` |
| `GetResourceLogLevelResponse` | `src/AmazonIotCore/Models/GetResourceLogLevelResponse.cs` |
| `GetResourceLogLevelError` | `src/AmazonIotCore/Errors/GetResourceLogLevelError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### PutResourceLogLevel

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `PutResourceLogLevel(PutResourceLogLevelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceIdentifier`, `ResourceType`
- **Query params (wire ← C#)**: `resourceType` ← `ResourceType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, PutResourceLogLevelError>> PutResourceLogLevelAsResult(PutResourceLogLevelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutResourceLogLevelError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutResourceLogLevelRequest` | `src/AmazonIotCore/Requests/LogLevels/PutResourceLogLevelRequest.cs` |
| `LogLevelsRequestPutResourceLogLevel` | `src/AmazonIotCore/Models/LogLevelsRequestPutResourceLogLevel.cs` |
| `PutResourceLogLevelError` | `src/AmazonIotCore/Errors/PutResourceLogLevelError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### ResetAllResourceLogLevels

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ResetAllResourceLogLevels(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, ResetAllResourceLogLevelsError>> ResetAllResourceLogLevelsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResetAllResourceLogLevelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResetAllResourceLogLevelsError` | `src/AmazonIotCore/Errors/ResetAllResourceLogLevelsError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### ResetResourceLogLevel

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ResetResourceLogLevel(ResetResourceLogLevelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceIdentifier`, `ResourceType`
- **Query params (wire ← C#)**: `resourceType` ← `ResourceType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, ResetResourceLogLevelError>> ResetResourceLogLevelAsResult(ResetResourceLogLevelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResetResourceLogLevelError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResetResourceLogLevelRequest` | `src/AmazonIotCore/Requests/LogLevels/ResetResourceLogLevelRequest.cs` |
| `ResetResourceLogLevelError` | `src/AmazonIotCore/Errors/ResetResourceLogLevelError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### UpdateLogLevelsByResourceTypes

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLogLevelsByResourceTypes(UpdateLogLevelsByResourceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateLogLevelsByResourceTypesError>> UpdateLogLevelsByResourceTypesAsResult(UpdateLogLevelsByResourceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateLogLevelsByResourceTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLogLevelsByResourceTypesRequest` | `src/AmazonIotCore/Requests/LogLevels/UpdateLogLevelsByResourceTypesRequest.cs` |
| `GetLogLevelsByResourceTypesResponse` | `src/AmazonIotCore/Models/GetLogLevelsByResourceTypesResponse.cs` |
| `UpdateLogLevelsByResourceTypesError` | `src/AmazonIotCore/Errors/UpdateLogLevelsByResourceTypesError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

