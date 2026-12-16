<!-- Generated file — do not edit; regenerated with the SDK. -->

# Data — operations

Accessor: `client.Data` · Source: `src/AmazonIotCore/Api/Data.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteQueuedMessages

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteQueuedMessages(DeleteQueuedMessagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `MessageId`
- **Query params (wire ← C#)**: `messageId` ← `MessageId`, `WirelessDeviceType` ← `WirelessDeviceType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteQueuedMessagesError>> DeleteQueuedMessagesAsResult(DeleteQueuedMessagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteQueuedMessagesError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteQueuedMessagesRequest` | `src/AmazonIotCore/Requests/Data/DeleteQueuedMessagesRequest.cs` |
| `WirelessDeviceType` | `src/AmazonIotCore/Models/Enums/WirelessDeviceType.cs` |
| `DeleteQueuedMessagesError` | `src/AmazonIotCore/Errors/DeleteQueuedMessagesError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### ListQueuedMessages

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListQueuedMessages(ListQueuedMessagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `WirelessDeviceType` ← `WirelessDeviceType`
- **Returns**: `ListQueuedMessagesResponse`
- **Result**: `Task<ApiResult<ListQueuedMessagesResponse, ListQueuedMessagesError>> ListQueuedMessagesAsResult(ListQueuedMessagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListQueuedMessagesError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListQueuedMessagesRequest` | `src/AmazonIotCore/Requests/Data/ListQueuedMessagesRequest.cs` |
| `WirelessDeviceType` | `src/AmazonIotCore/Models/Enums/WirelessDeviceType.cs` |
| `ListQueuedMessagesResponse` | `src/AmazonIotCore/Models/ListQueuedMessagesResponse.cs` |
| `ListQueuedMessagesError` | `src/AmazonIotCore/Errors/ListQueuedMessagesError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### SendDataToMulticastGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `SendDataToMulticastGroup(SendDataToMulticastGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `SendDataToMulticastGroupResponse`
- **Result**: `Task<ApiResult<SendDataToMulticastGroupResponse, SendDataToMulticastGroupError>> SendDataToMulticastGroupAsResult(SendDataToMulticastGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SendDataToMulticastGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendDataToMulticastGroupRequest` | `src/AmazonIotCore/Requests/Data/SendDataToMulticastGroupRequest.cs` |
| `MulticastGroupsDataRequest` | `src/AmazonIotCore/Models/MulticastGroupsDataRequest.cs` |
| `SendDataToMulticastGroupResponse` | `src/AmazonIotCore/Models/SendDataToMulticastGroupResponse.cs` |
| `SendDataToMulticastGroupError` | `src/AmazonIotCore/Errors/SendDataToMulticastGroupError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### SendDataToWirelessDevice

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `SendDataToWirelessDevice(SendDataToWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `SendDataToWirelessDeviceResponse`
- **Result**: `Task<ApiResult<SendDataToWirelessDeviceResponse, SendDataToWirelessDeviceError>> SendDataToWirelessDeviceAsResult(SendDataToWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SendDataToWirelessDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendDataToWirelessDeviceRequest` | `src/AmazonIotCore/Requests/Data/SendDataToWirelessDeviceRequest.cs` |
| `WirelessDevicesDataRequest` | `src/AmazonIotCore/Models/WirelessDevicesDataRequest.cs` |
| `SendDataToWirelessDeviceResponse` | `src/AmazonIotCore/Models/SendDataToWirelessDeviceResponse.cs` |
| `SendDataToWirelessDeviceError` | `src/AmazonIotCore/Errors/SendDataToWirelessDeviceError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

