<!-- Generated file — do not edit; regenerated with the SDK. -->

# WirelessDevices — operations

Accessor: `client.WirelessDevices` · Source: `src/AmazonIotCore/Api/WirelessDevices.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateWirelessDeviceWithFuotaTask2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AssociateWirelessDeviceWithFuotaTask2(AssociateWirelessDeviceWithFuotaTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateWirelessDeviceWithFuotaTask2Error>> AssociateWirelessDeviceWithFuotaTask2AsResult(AssociateWirelessDeviceWithFuotaTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateWirelessDeviceWithFuotaTask2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateWirelessDeviceWithFuotaTask2Request` | `src/AmazonIotCore/Requests/WirelessDevices/AssociateWirelessDeviceWithFuotaTask2Request.cs` |
| `FuotaTasksWirelessDeviceRequest` | `src/AmazonIotCore/Models/FuotaTasksWirelessDeviceRequest.cs` |
| `AssociateWirelessDeviceWithFuotaTask2Error` | `src/AmazonIotCore/Errors/AssociateWirelessDeviceWithFuotaTask2Error.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### AssociateWirelessDeviceWithMulticastGroup2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AssociateWirelessDeviceWithMulticastGroup2(AssociateWirelessDeviceWithMulticastGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateWirelessDeviceWithMulticastGroup2Error>> AssociateWirelessDeviceWithMulticastGroup2AsResult(AssociateWirelessDeviceWithMulticastGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateWirelessDeviceWithMulticastGroup2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateWirelessDeviceWithMulticastGroup2Request` | `src/AmazonIotCore/Requests/WirelessDevices/AssociateWirelessDeviceWithMulticastGroup2Request.cs` |
| `MulticastGroupsWirelessDeviceRequest` | `src/AmazonIotCore/Models/MulticastGroupsWirelessDeviceRequest.cs` |
| `AssociateWirelessDeviceWithMulticastGroup2Error` | `src/AmazonIotCore/Errors/AssociateWirelessDeviceWithMulticastGroup2Error.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### CreateWirelessDevice

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateWirelessDevice(CreateWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateWirelessDeviceResponse`
- **Result**: `Task<ApiResult<CreateWirelessDeviceResponse, CreateWirelessDeviceError>> CreateWirelessDeviceAsResult(CreateWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateWirelessDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWirelessDeviceRequest` | `src/AmazonIotCore/Requests/WirelessDevices/CreateWirelessDeviceRequest.cs` |
| `WirelessDevicesRequest` | `src/AmazonIotCore/Models/WirelessDevicesRequest.cs` |
| `CreateWirelessDeviceResponse` | `src/AmazonIotCore/Models/CreateWirelessDeviceResponse.cs` |
| `CreateWirelessDeviceError` | `src/AmazonIotCore/Errors/CreateWirelessDeviceError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### DeleteWirelessDevice

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteWirelessDevice(DeleteWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteWirelessDeviceError>> DeleteWirelessDeviceAsResult(DeleteWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteWirelessDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWirelessDeviceRequest` | `src/AmazonIotCore/Requests/WirelessDevices/DeleteWirelessDeviceRequest.cs` |
| `DeleteWirelessDeviceError` | `src/AmazonIotCore/Errors/DeleteWirelessDeviceError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### DisassociateWirelessDeviceFromFuotaTask

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateWirelessDeviceFromFuotaTask(DisassociateWirelessDeviceFromFuotaTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `WirelessDeviceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateWirelessDeviceFromFuotaTaskError>> DisassociateWirelessDeviceFromFuotaTaskAsResult(DisassociateWirelessDeviceFromFuotaTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateWirelessDeviceFromFuotaTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateWirelessDeviceFromFuotaTaskRequest` | `src/AmazonIotCore/Requests/WirelessDevices/DisassociateWirelessDeviceFromFuotaTaskRequest.cs` |
| `DisassociateWirelessDeviceFromFuotaTaskError` | `src/AmazonIotCore/Errors/DisassociateWirelessDeviceFromFuotaTaskError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### DisassociateWirelessDeviceFromMulticastGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateWirelessDeviceFromMulticastGroup(DisassociateWirelessDeviceFromMulticastGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `WirelessDeviceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateWirelessDeviceFromMulticastGroupError>> DisassociateWirelessDeviceFromMulticastGroupAsResult(DisassociateWirelessDeviceFromMulticastGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateWirelessDeviceFromMulticastGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateWirelessDeviceFromMulticastGroupRequest` | `src/AmazonIotCore/Requests/WirelessDevices/DisassociateWirelessDeviceFromMulticastGroupRequest.cs` |
| `DisassociateWirelessDeviceFromMulticastGroupError` | `src/AmazonIotCore/Errors/DisassociateWirelessDeviceFromMulticastGroupError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### GetWirelessDevice

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetWirelessDevice(GetWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`, `IdentifierType`
- **Query params (wire ← C#)**: `identifierType` ← `IdentifierType`
- **Returns**: `GetWirelessDeviceResponse`
- **Result**: `Task<ApiResult<GetWirelessDeviceResponse, GetWirelessDeviceError>> GetWirelessDeviceAsResult(GetWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWirelessDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWirelessDeviceRequest` | `src/AmazonIotCore/Requests/WirelessDevices/GetWirelessDeviceRequest.cs` |
| `IdentifierTypeAwsIoTWirelessDevicesApi` | `src/AmazonIotCore/Models/Enums/IdentifierTypeAwsIoTWirelessDevicesApi.cs` |
| `GetWirelessDeviceResponse` | `src/AmazonIotCore/Models/GetWirelessDeviceResponse.cs` |
| `GetWirelessDeviceError` | `src/AmazonIotCore/Errors/GetWirelessDeviceError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### ListWirelessDevices

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListWirelessDevices(ListWirelessDevicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `destinationName` ← `DestinationName`, `deviceProfileId` ← `DeviceProfileId`, `serviceProfileId` ← `ServiceProfileId`, `wirelessDeviceType` ← `WirelessDeviceType`, `fuotaTaskId` ← `FuotaTaskId`, `multicastGroupId` ← `MulticastGroupId`
- **Returns**: `ListWirelessDevicesResponse`
- **Result**: `Task<ApiResult<ListWirelessDevicesResponse, ListWirelessDevicesError>> ListWirelessDevicesAsResult(ListWirelessDevicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWirelessDevicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWirelessDevicesRequest` | `src/AmazonIotCore/Requests/WirelessDevices/ListWirelessDevicesRequest.cs` |
| `WirelessDeviceType` | `src/AmazonIotCore/Models/Enums/WirelessDeviceType.cs` |
| `ListWirelessDevicesResponse` | `src/AmazonIotCore/Models/ListWirelessDevicesResponse.cs` |
| `ListWirelessDevicesError` | `src/AmazonIotCore/Errors/ListWirelessDevicesError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### UpdateWirelessDevice

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateWirelessDevice(UpdateWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateWirelessDeviceError>> UpdateWirelessDeviceAsResult(UpdateWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWirelessDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWirelessDeviceRequest` | `src/AmazonIotCore/Requests/WirelessDevices/UpdateWirelessDeviceRequest.cs` |
| `WirelessDevicesRequestUpdateWirelessDevice` | `src/AmazonIotCore/Models/WirelessDevicesRequestUpdateWirelessDevice.cs` |
| `UpdateWirelessDeviceError` | `src/AmazonIotCore/Errors/UpdateWirelessDeviceError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

