<!-- Generated file — do not edit; regenerated with the SDK. -->

# WirelessDeviceImportTaskApi — operations

Accessor: `client.WirelessDeviceImportTaskApi` · Source: `src/AmazonIotCore/Api/WirelessDeviceImportTaskApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteWirelessDeviceImportTask

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteWirelessDeviceImportTask(DeleteWirelessDeviceImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteWirelessDeviceImportTaskError>> DeleteWirelessDeviceImportTaskAsResult(DeleteWirelessDeviceImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteWirelessDeviceImportTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWirelessDeviceImportTaskRequest` | `src/AmazonIotCore/Requests/WirelessDeviceImportTaskApi/DeleteWirelessDeviceImportTaskRequest.cs` |
| `DeleteWirelessDeviceImportTaskError` | `src/AmazonIotCore/Errors/DeleteWirelessDeviceImportTaskError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### GetWirelessDeviceImportTask

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetWirelessDeviceImportTask(GetWirelessDeviceImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GetWirelessDeviceImportTaskResponse`
- **Result**: `Task<ApiResult<GetWirelessDeviceImportTaskResponse, GetWirelessDeviceImportTaskError>> GetWirelessDeviceImportTaskAsResult(GetWirelessDeviceImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWirelessDeviceImportTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWirelessDeviceImportTaskRequest` | `src/AmazonIotCore/Requests/WirelessDeviceImportTaskApi/GetWirelessDeviceImportTaskRequest.cs` |
| `GetWirelessDeviceImportTaskResponse` | `src/AmazonIotCore/Models/GetWirelessDeviceImportTaskResponse.cs` |
| `GetWirelessDeviceImportTaskError` | `src/AmazonIotCore/Errors/GetWirelessDeviceImportTaskError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### ListDevicesForWirelessDeviceImportTask

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDevicesForWirelessDeviceImportTask(ListDevicesForWirelessDeviceImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `id` ← `Id`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `status` ← `Status`
- **Returns**: `ListDevicesForWirelessDeviceImportTaskResponse`
- **Result**: `Task<ApiResult<ListDevicesForWirelessDeviceImportTaskResponse, ListDevicesForWirelessDeviceImportTaskError>> ListDevicesForWirelessDeviceImportTaskAsResult(ListDevicesForWirelessDeviceImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDevicesForWirelessDeviceImportTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDevicesForWirelessDeviceImportTaskRequest` | `src/AmazonIotCore/Requests/WirelessDeviceImportTaskApi/ListDevicesForWirelessDeviceImportTaskRequest.cs` |
| `StatusListDevicesForWirelessDeviceImportTask` | `src/AmazonIotCore/Models/Enums/StatusListDevicesForWirelessDeviceImportTask.cs` |
| `ListDevicesForWirelessDeviceImportTaskResponse` | `src/AmazonIotCore/Models/ListDevicesForWirelessDeviceImportTaskResponse.cs` |
| `ListDevicesForWirelessDeviceImportTaskError` | `src/AmazonIotCore/Errors/ListDevicesForWirelessDeviceImportTaskError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### ListWirelessDeviceImportTasks2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListWirelessDeviceImportTasks2(ListWirelessDeviceImportTasks2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListWirelessDeviceImportTasksResponse`
- **Result**: `Task<ApiResult<ListWirelessDeviceImportTasksResponse, ListWirelessDeviceImportTasks2Error>> ListWirelessDeviceImportTasks2AsResult(ListWirelessDeviceImportTasks2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWirelessDeviceImportTasks2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWirelessDeviceImportTasks2Request` | `src/AmazonIotCore/Requests/WirelessDeviceImportTaskApi/ListWirelessDeviceImportTasks2Request.cs` |
| `ListWirelessDeviceImportTasksResponse` | `src/AmazonIotCore/Models/ListWirelessDeviceImportTasksResponse.cs` |
| `ListWirelessDeviceImportTasks2Error` | `src/AmazonIotCore/Errors/ListWirelessDeviceImportTasks2Error.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### StartWirelessDeviceImportTask

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `StartWirelessDeviceImportTask(StartWirelessDeviceImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartWirelessDeviceImportTaskResponse`
- **Result**: `Task<ApiResult<StartWirelessDeviceImportTaskResponse, StartWirelessDeviceImportTaskError>> StartWirelessDeviceImportTaskAsResult(StartWirelessDeviceImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartWirelessDeviceImportTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartWirelessDeviceImportTaskRequest` | `src/AmazonIotCore/Requests/WirelessDeviceImportTaskApi/StartWirelessDeviceImportTaskRequest.cs` |
| `WirelessDeviceImportTaskRequestStartWirelessDeviceImportTask` | `src/AmazonIotCore/Models/WirelessDeviceImportTaskRequestStartWirelessDeviceImportTask.cs` |
| `StartWirelessDeviceImportTaskResponse` | `src/AmazonIotCore/Models/StartWirelessDeviceImportTaskResponse.cs` |
| `StartWirelessDeviceImportTaskError` | `src/AmazonIotCore/Errors/StartWirelessDeviceImportTaskError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### UpdateWirelessDeviceImportTask

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateWirelessDeviceImportTask(UpdateWirelessDeviceImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateWirelessDeviceImportTaskError>> UpdateWirelessDeviceImportTaskAsResult(UpdateWirelessDeviceImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWirelessDeviceImportTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWirelessDeviceImportTaskRequest` | `src/AmazonIotCore/Requests/WirelessDeviceImportTaskApi/UpdateWirelessDeviceImportTaskRequest.cs` |
| `WirelessDeviceImportTaskRequest` | `src/AmazonIotCore/Models/WirelessDeviceImportTaskRequest.cs` |
| `UpdateWirelessDeviceImportTaskError` | `src/AmazonIotCore/Errors/UpdateWirelessDeviceImportTaskError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

