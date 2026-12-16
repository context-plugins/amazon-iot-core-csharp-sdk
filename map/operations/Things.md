<!-- Generated file — do not edit; regenerated with the SDK. -->

# Things — operations

Accessor: `client.Things` · Source: `src/AmazonIotCore/Api/Things.cs` · 21 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateWirelessDeviceWithThing

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AssociateWirelessDeviceWithThing(AssociateWirelessDeviceWithThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateWirelessDeviceWithThingError>> AssociateWirelessDeviceWithThingAsResult(AssociateWirelessDeviceWithThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateWirelessDeviceWithThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateWirelessDeviceWithThingRequest` | `src/AmazonIotCore/Requests/Things/AssociateWirelessDeviceWithThingRequest.cs` |
| `WirelessDevicesThingRequest` | `src/AmazonIotCore/Models/WirelessDevicesThingRequest.cs` |
| `AssociateWirelessDeviceWithThingError` | `src/AmazonIotCore/Errors/AssociateWirelessDeviceWithThingError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### AssociateWirelessGatewayWithThing

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AssociateWirelessGatewayWithThing(AssociateWirelessGatewayWithThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateWirelessGatewayWithThingError>> AssociateWirelessGatewayWithThingAsResult(AssociateWirelessGatewayWithThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateWirelessGatewayWithThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateWirelessGatewayWithThingRequest` | `src/AmazonIotCore/Requests/Things/AssociateWirelessGatewayWithThingRequest.cs` |
| `WirelessGatewaysThingRequest` | `src/AmazonIotCore/Models/WirelessGatewaysThingRequest.cs` |
| `AssociateWirelessGatewayWithThingError` | `src/AmazonIotCore/Errors/AssociateWirelessGatewayWithThingError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### AttachThingPrincipal2

- **Auth**: `options.Sigv4`
- **Signature**: `AttachThingPrincipal2(AttachThingPrincipal2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`, `XAmznPrincipal`
- **Query params (wire ← C#)**: `thingPrincipalType` ← `ThingPrincipalType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AttachThingPrincipal2Error>> AttachThingPrincipal2AsResult(AttachThingPrincipal2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AttachThingPrincipal2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachThingPrincipal2Request` | `src/AmazonIotCore/Requests/Things/AttachThingPrincipal2Request.cs` |
| `ThingPrincipalTypeListThingPrincipalsV2` | `src/AmazonIotCore/Models/Enums/ThingPrincipalTypeListThingPrincipalsV2.cs` |
| `AttachThingPrincipal2Error` | `src/AmazonIotCore/Errors/AttachThingPrincipal2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### CancelJobExecution

- **Auth**: `options.Sigv4`
- **Signature**: `CancelJobExecution(CancelJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`, `ThingName`
- **Query params (wire ← C#)**: `force` ← `Force`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, CancelJobExecutionError>> CancelJobExecutionAsResult(CancelJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelJobExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInvalidStateTransitionException([NotNullWhen(true)] out InvalidStateTransitionException? value)` [409] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelJobExecutionRequest` | `src/AmazonIotCore/Requests/Things/CancelJobExecutionRequest.cs` |
| `ThingsJobsCancelRequest` | `src/AmazonIotCore/Models/ThingsJobsCancelRequest.cs` |
| `CancelJobExecutionError` | `src/AmazonIotCore/Errors/CancelJobExecutionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InvalidStateTransitionException` | `src/AmazonIotCore/Models/InvalidStateTransitionException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### CreateThing

- **Auth**: `options.Sigv4`
- **Signature**: `CreateThing(CreateThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Returns**: `CreateThingResponse`
- **Result**: `Task<ApiResult<CreateThingResponse, CreateThingError>> CreateThingAsResult(CreateThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateThingRequest` | `src/AmazonIotCore/Requests/Things/CreateThingRequest.cs` |
| `ThingsRequest` | `src/AmazonIotCore/Models/ThingsRequest.cs` |
| `CreateThingResponse` | `src/AmazonIotCore/Models/CreateThingResponse.cs` |
| `CreateThingError` | `src/AmazonIotCore/Errors/CreateThingError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DeleteJobExecution

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteJobExecution(DeleteJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`, `ThingName`, `ExecutionNumber`
- **Query params (wire ← C#)**: `force` ← `Force`, `namespaceId` ← `NamespaceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteJobExecutionError>> DeleteJobExecutionAsResult(DeleteJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteJobExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInvalidStateTransitionException([NotNullWhen(true)] out InvalidStateTransitionException? value)` [409] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteJobExecutionRequest` | `src/AmazonIotCore/Requests/Things/DeleteJobExecutionRequest.cs` |
| `DeleteJobExecutionError` | `src/AmazonIotCore/Errors/DeleteJobExecutionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InvalidStateTransitionException` | `src/AmazonIotCore/Models/InvalidStateTransitionException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DeleteThing

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteThing(DeleteThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Query params (wire ← C#)**: `expectedVersion` ← `ExpectedVersion`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteThingError>> DeleteThingAsResult(DeleteThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetVersionConflictException([NotNullWhen(true)] out VersionConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteThingRequest` | `src/AmazonIotCore/Requests/Things/DeleteThingRequest.cs` |
| `DeleteThingError` | `src/AmazonIotCore/Errors/DeleteThingError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `VersionConflictException` | `src/AmazonIotCore/Models/VersionConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DescribeJobExecution2

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeJobExecution2(DescribeJobExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`, `ThingName`
- **Query params (wire ← C#)**: `executionNumber` ← `ExecutionNumber`
- **Returns**: `DescribeJobExecutionResponse`
- **Result**: `Task<ApiResult<DescribeJobExecutionResponse, DescribeJobExecution2Error>> DescribeJobExecution2AsResult(DescribeJobExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeJobExecution2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeJobExecution2Request` | `src/AmazonIotCore/Requests/Things/DescribeJobExecution2Request.cs` |
| `DescribeJobExecutionResponse` | `src/AmazonIotCore/Models/DescribeJobExecutionResponse.cs` |
| `DescribeJobExecution2Error` | `src/AmazonIotCore/Errors/DescribeJobExecution2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DescribeThing

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeThing(DescribeThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Returns**: `DescribeThingResponse`
- **Result**: `Task<ApiResult<DescribeThingResponse, DescribeThingError>> DescribeThingAsResult(DescribeThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeThingRequest` | `src/AmazonIotCore/Requests/Things/DescribeThingRequest.cs` |
| `DescribeThingResponse` | `src/AmazonIotCore/Models/DescribeThingResponse.cs` |
| `DescribeThingError` | `src/AmazonIotCore/Errors/DescribeThingError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DetachThingPrincipal2

- **Auth**: `options.Sigv4`
- **Signature**: `DetachThingPrincipal2(DetachThingPrincipal2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`, `XAmznPrincipal`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DetachThingPrincipal2Error>> DetachThingPrincipal2AsResult(DetachThingPrincipal2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DetachThingPrincipal2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachThingPrincipal2Request` | `src/AmazonIotCore/Requests/Things/DetachThingPrincipal2Request.cs` |
| `DetachThingPrincipal2Error` | `src/AmazonIotCore/Errors/DetachThingPrincipal2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DisassociateWirelessDeviceFromThing

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateWirelessDeviceFromThing(DisassociateWirelessDeviceFromThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateWirelessDeviceFromThingError>> DisassociateWirelessDeviceFromThingAsResult(DisassociateWirelessDeviceFromThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateWirelessDeviceFromThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateWirelessDeviceFromThingRequest` | `src/AmazonIotCore/Requests/Things/DisassociateWirelessDeviceFromThingRequest.cs` |
| `DisassociateWirelessDeviceFromThingError` | `src/AmazonIotCore/Errors/DisassociateWirelessDeviceFromThingError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### DisassociateWirelessGatewayFromThing

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateWirelessGatewayFromThing(DisassociateWirelessGatewayFromThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateWirelessGatewayFromThingError>> DisassociateWirelessGatewayFromThingAsResult(DisassociateWirelessGatewayFromThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateWirelessGatewayFromThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateWirelessGatewayFromThingRequest` | `src/AmazonIotCore/Requests/Things/DisassociateWirelessGatewayFromThingRequest.cs` |
| `DisassociateWirelessGatewayFromThingError` | `src/AmazonIotCore/Errors/DisassociateWirelessGatewayFromThingError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### ListJobExecutionsForJob2

- **Auth**: `options.Sigv4`
- **Signature**: `ListJobExecutionsForJob2(ListJobExecutionsForJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Query params (wire ← C#)**: `status` ← `Status`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListJobExecutionsForJobResponse`
- **Result**: `Task<ApiResult<ListJobExecutionsForJobResponse, ListJobExecutionsForJob2Error>> ListJobExecutionsForJob2AsResult(ListJobExecutionsForJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListJobExecutionsForJob2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListJobExecutionsForJob2Request` | `src/AmazonIotCore/Requests/Things/ListJobExecutionsForJob2Request.cs` |
| `StatusVariantKeydvk` | `src/AmazonIotCore/Models/Enums/StatusVariantKeydvk.cs` |
| `ListJobExecutionsForJobResponse` | `src/AmazonIotCore/Models/ListJobExecutionsForJobResponse.cs` |
| `ListJobExecutionsForJob2Error` | `src/AmazonIotCore/Errors/ListJobExecutionsForJob2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListJobExecutionsForThing2

- **Auth**: `options.Sigv4`
- **Signature**: `ListJobExecutionsForThing2(ListJobExecutionsForThing2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Query params (wire ← C#)**: `status` ← `Status`, `namespaceId` ← `NamespaceId`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `jobId` ← `JobId`
- **Returns**: `ListJobExecutionsForThingResponse`
- **Result**: `Task<ApiResult<ListJobExecutionsForThingResponse, ListJobExecutionsForThing2Error>> ListJobExecutionsForThing2AsResult(ListJobExecutionsForThing2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListJobExecutionsForThing2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListJobExecutionsForThing2Request` | `src/AmazonIotCore/Requests/Things/ListJobExecutionsForThing2Request.cs` |
| `StatusVariantKeydvk` | `src/AmazonIotCore/Models/Enums/StatusVariantKeydvk.cs` |
| `ListJobExecutionsForThingResponse` | `src/AmazonIotCore/Models/ListJobExecutionsForThingResponse.cs` |
| `ListJobExecutionsForThing2Error` | `src/AmazonIotCore/Errors/ListJobExecutionsForThing2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListThingGroupsForThing2

- **Auth**: `options.Sigv4`
- **Signature**: `ListThingGroupsForThing2(ListThingGroupsForThing2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListThingGroupsForThingResponse`
- **Result**: `Task<ApiResult<ListThingGroupsForThingResponse, ListThingGroupsForThing2Error>> ListThingGroupsForThing2AsResult(ListThingGroupsForThing2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListThingGroupsForThing2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingGroupsForThing2Request` | `src/AmazonIotCore/Requests/Things/ListThingGroupsForThing2Request.cs` |
| `ListThingGroupsForThingResponse` | `src/AmazonIotCore/Models/ListThingGroupsForThingResponse.cs` |
| `ListThingGroupsForThing2Error` | `src/AmazonIotCore/Errors/ListThingGroupsForThing2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListThingPrincipals2

- **Auth**: `options.Sigv4`
- **Signature**: `ListThingPrincipals2(ListThingPrincipals2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListThingPrincipalsResponse`
- **Result**: `Task<ApiResult<ListThingPrincipalsResponse, ListThingPrincipals2Error>> ListThingPrincipals2AsResult(ListThingPrincipals2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListThingPrincipals2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingPrincipals2Request` | `src/AmazonIotCore/Requests/Things/ListThingPrincipals2Request.cs` |
| `ListThingPrincipalsResponse` | `src/AmazonIotCore/Models/ListThingPrincipalsResponse.cs` |
| `ListThingPrincipals2Error` | `src/AmazonIotCore/Errors/ListThingPrincipals2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListThings

- **Auth**: `options.Sigv4`
- **Signature**: `ListThings(ListThingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `attributeName` ← `AttributeName`, `attributeValue` ← `AttributeValue`, `thingTypeName` ← `ThingTypeName`, `usePrefixAttributeValue` ← `UsePrefixAttributeValue`
- **Returns**: `ListThingsResponse`
- **Result**: `Task<ApiResult<ListThingsResponse, ListThingsError>> ListThingsAsResult(ListThingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListThingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingsRequest` | `src/AmazonIotCore/Requests/Things/ListThingsRequest.cs` |
| `ListThingsResponse` | `src/AmazonIotCore/Models/ListThingsResponse.cs` |
| `ListThingsError` | `src/AmazonIotCore/Errors/ListThingsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListThingsInBillingGroup2

- **Auth**: `options.Sigv4`
- **Signature**: `ListThingsInBillingGroup2(ListThingsInBillingGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BillingGroupName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListThingsInBillingGroupResponse`
- **Result**: `Task<ApiResult<ListThingsInBillingGroupResponse, ListThingsInBillingGroup2Error>> ListThingsInBillingGroup2AsResult(ListThingsInBillingGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListThingsInBillingGroup2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingsInBillingGroup2Request` | `src/AmazonIotCore/Requests/Things/ListThingsInBillingGroup2Request.cs` |
| `ListThingsInBillingGroupResponse` | `src/AmazonIotCore/Models/ListThingsInBillingGroupResponse.cs` |
| `ListThingsInBillingGroup2Error` | `src/AmazonIotCore/Errors/ListThingsInBillingGroup2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListThingsInThingGroup2

- **Auth**: `options.Sigv4`
- **Signature**: `ListThingsInThingGroup2(ListThingsInThingGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingGroupName`
- **Query params (wire ← C#)**: `recursive` ← `Recursive`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListThingsInThingGroupResponse`
- **Result**: `Task<ApiResult<ListThingsInThingGroupResponse, ListThingsInThingGroup2Error>> ListThingsInThingGroup2AsResult(ListThingsInThingGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListThingsInThingGroup2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingsInThingGroup2Request` | `src/AmazonIotCore/Requests/Things/ListThingsInThingGroup2Request.cs` |
| `ListThingsInThingGroupResponse` | `src/AmazonIotCore/Models/ListThingsInThingGroupResponse.cs` |
| `ListThingsInThingGroup2Error` | `src/AmazonIotCore/Errors/ListThingsInThingGroup2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### RegisterThing

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterThing(RegisterThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RegisterThingResponse`
- **Result**: `Task<ApiResult<RegisterThingResponse, RegisterThingError>> RegisterThingAsResult(RegisterThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetConflictingResourceUpdateException([NotNullWhen(true)] out ConflictingResourceUpdateException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterThingRequest` | `src/AmazonIotCore/Requests/Things/RegisterThingRequest.cs` |
| `ThingsRequestRegisterThing` | `src/AmazonIotCore/Models/ThingsRequestRegisterThing.cs` |
| `RegisterThingResponse` | `src/AmazonIotCore/Models/RegisterThingResponse.cs` |
| `RegisterThingError` | `src/AmazonIotCore/Errors/RegisterThingError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ConflictingResourceUpdateException` | `src/AmazonIotCore/Models/ConflictingResourceUpdateException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### UpdateThing

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateThing(UpdateThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateThingError>> UpdateThingAsResult(UpdateThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetVersionConflictException([NotNullWhen(true)] out VersionConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateThingRequest` | `src/AmazonIotCore/Requests/Things/UpdateThingRequest.cs` |
| `ThingsRequestUpdateThing` | `src/AmazonIotCore/Models/ThingsRequestUpdateThing.cs` |
| `UpdateThingError` | `src/AmazonIotCore/Errors/UpdateThingError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `VersionConflictException` | `src/AmazonIotCore/Models/VersionConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

