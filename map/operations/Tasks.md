<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tasks — operations

Accessor: `client.Tasks` · Source: `src/AmazonIotCore/Api/Tasks.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWirelessGatewayTask

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateWirelessGatewayTask(CreateWirelessGatewayTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `CreateWirelessGatewayTaskResponse`
- **Result**: `Task<ApiResult<CreateWirelessGatewayTaskResponse, CreateWirelessGatewayTaskError>> CreateWirelessGatewayTaskAsResult(CreateWirelessGatewayTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateWirelessGatewayTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWirelessGatewayTaskRequest` | `src/AmazonIotCore/Requests/Tasks/CreateWirelessGatewayTaskRequest.cs` |
| `WirelessGatewaysTasksRequest` | `src/AmazonIotCore/Models/WirelessGatewaysTasksRequest.cs` |
| `CreateWirelessGatewayTaskResponse` | `src/AmazonIotCore/Models/CreateWirelessGatewayTaskResponse.cs` |
| `CreateWirelessGatewayTaskError` | `src/AmazonIotCore/Errors/CreateWirelessGatewayTaskError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### DeleteWirelessGatewayTask

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteWirelessGatewayTask(DeleteWirelessGatewayTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteWirelessGatewayTaskError>> DeleteWirelessGatewayTaskAsResult(DeleteWirelessGatewayTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteWirelessGatewayTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWirelessGatewayTaskRequest` | `src/AmazonIotCore/Requests/Tasks/DeleteWirelessGatewayTaskRequest.cs` |
| `DeleteWirelessGatewayTaskError` | `src/AmazonIotCore/Errors/DeleteWirelessGatewayTaskError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### GetWirelessGatewayTask

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetWirelessGatewayTask(GetWirelessGatewayTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GetWirelessGatewayTaskResponse`
- **Result**: `Task<ApiResult<GetWirelessGatewayTaskResponse, GetWirelessGatewayTaskError>> GetWirelessGatewayTaskAsResult(GetWirelessGatewayTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWirelessGatewayTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWirelessGatewayTaskRequest` | `src/AmazonIotCore/Requests/Tasks/GetWirelessGatewayTaskRequest.cs` |
| `GetWirelessGatewayTaskResponse` | `src/AmazonIotCore/Models/GetWirelessGatewayTaskResponse.cs` |
| `GetWirelessGatewayTaskError` | `src/AmazonIotCore/Errors/GetWirelessGatewayTaskError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

