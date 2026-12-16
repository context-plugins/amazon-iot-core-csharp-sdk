<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonIotCore/Api/Operations.cs` · 52 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateMulticastGroupWithFuotaTask2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AssociateMulticastGroupWithFuotaTask2(AssociateMulticastGroupWithFuotaTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateMulticastGroupWithFuotaTask2Error>> AssociateMulticastGroupWithFuotaTask2AsResult(AssociateMulticastGroupWithFuotaTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateMulticastGroupWithFuotaTask2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateMulticastGroupWithFuotaTask2Request` | `src/AmazonIotCore/Requests/Operations/AssociateMulticastGroupWithFuotaTask2Request.cs` |
| `FuotaTasksMulticastGroupRequest` | `src/AmazonIotCore/Models/FuotaTasksMulticastGroupRequest.cs` |
| `AssociateMulticastGroupWithFuotaTask2Error` | `src/AmazonIotCore/Errors/AssociateMulticastGroupWithFuotaTask2Error.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### AssociateSbomWithPackageVersion

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateSbomWithPackageVersion(AssociateSbomWithPackageVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageName`, `VersionName`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `AssociateSbomWithPackageVersionResponse`
- **Result**: `Task<ApiResult<AssociateSbomWithPackageVersionResponse, AssociateSbomWithPackageVersionError>> AssociateSbomWithPackageVersionAsResult(AssociateSbomWithPackageVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateSbomWithPackageVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateSbomWithPackageVersionRequest` | `src/AmazonIotCore/Requests/Operations/AssociateSbomWithPackageVersionRequest.cs` |
| `PackagesVersionsSbomRequest` | `src/AmazonIotCore/Models/PackagesVersionsSbomRequest.cs` |
| `AssociateSbomWithPackageVersionResponse` | `src/AmazonIotCore/Models/AssociateSbomWithPackageVersionResponse.cs` |
| `AssociateSbomWithPackageVersionError` | `src/AmazonIotCore/Errors/AssociateSbomWithPackageVersionError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonIotCore/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIotCore/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### AssociateWirelessDeviceWithFuotaTask

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AssociateWirelessDeviceWithFuotaTask(AssociateWirelessDeviceWithFuotaTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateWirelessDeviceWithFuotaTaskError>> AssociateWirelessDeviceWithFuotaTaskAsResult(AssociateWirelessDeviceWithFuotaTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateWirelessDeviceWithFuotaTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateWirelessDeviceWithFuotaTaskRequest` | `src/AmazonIotCore/Requests/Operations/AssociateWirelessDeviceWithFuotaTaskRequest.cs` |
| `FuotaTasksWirelessDeviceRequest` | `src/AmazonIotCore/Models/FuotaTasksWirelessDeviceRequest.cs` |
| `AssociateWirelessDeviceWithFuotaTaskError` | `src/AmazonIotCore/Errors/AssociateWirelessDeviceWithFuotaTaskError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### AssociateWirelessDeviceWithMulticastGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AssociateWirelessDeviceWithMulticastGroup(AssociateWirelessDeviceWithMulticastGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateWirelessDeviceWithMulticastGroupError>> AssociateWirelessDeviceWithMulticastGroupAsResult(AssociateWirelessDeviceWithMulticastGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateWirelessDeviceWithMulticastGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateWirelessDeviceWithMulticastGroupRequest` | `src/AmazonIotCore/Requests/Operations/AssociateWirelessDeviceWithMulticastGroupRequest.cs` |
| `MulticastGroupsWirelessDeviceRequest` | `src/AmazonIotCore/Models/MulticastGroupsWirelessDeviceRequest.cs` |
| `AssociateWirelessDeviceWithMulticastGroupError` | `src/AmazonIotCore/Errors/AssociateWirelessDeviceWithMulticastGroupError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### CloseTunnel

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `CloseTunnel(CloseTunnelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CloseTunnelError>> CloseTunnelAsResult(CloseTunnelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CloseTunnelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CloseTunnelOperationRequest` | `src/AmazonIotCore/Requests/Operations/CloseTunnelOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonIotCore/Models/Enums/XAmzTarget.cs` |
| `CloseTunnelError` | `src/AmazonIotCore/Errors/CloseTunnelError.cs` |

### DeleteConnection

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConnection(DeleteConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClientId`
- **Query params (wire ← C#)**: `cleanSession` ← `CleanSession`, `preventWillMessage` ← `PreventWillMessage`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteConnectionError>> DeleteConnectionAsResult(DeleteConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConnectionRequest` | `src/AmazonIotCore/Requests/Operations/DeleteConnectionRequest.cs` |
| `DeleteConnectionError` | `src/AmazonIotCore/Errors/DeleteConnectionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ForbiddenException` | `src/AmazonIotCore/Models/ForbiddenException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DeleteV2LoggingLevel

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteV2LoggingLevel(DeleteV2LoggingLevelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TargetType`, `TargetName`
- **Query params (wire ← C#)**: `targetType` ← `TargetType`, `targetName` ← `TargetName`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteV2LoggingLevelError>> DeleteV2LoggingLevelAsResult(DeleteV2LoggingLevelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteV2LoggingLevelError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteV2LoggingLevelRequest` | `src/AmazonIotCore/Requests/Operations/DeleteV2LoggingLevelRequest.cs` |
| `TargetTypeVariantQipmwb` | `src/AmazonIotCore/Models/Enums/TargetTypeVariantQipmwb.cs` |
| `DeleteV2LoggingLevelError` | `src/AmazonIotCore/Errors/DeleteV2LoggingLevelError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DeregisterWirelessDevice

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterWirelessDevice(DeregisterWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`
- **Query params (wire ← C#)**: `WirelessDeviceType` ← `WirelessDeviceType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeregisterWirelessDeviceError>> DeregisterWirelessDeviceAsResult(DeregisterWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeregisterWirelessDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterWirelessDeviceRequest` | `src/AmazonIotCore/Requests/Operations/DeregisterWirelessDeviceRequest.cs` |
| `WirelessDeviceType` | `src/AmazonIotCore/Models/Enums/WirelessDeviceType.cs` |
| `DeregisterWirelessDeviceError` | `src/AmazonIotCore/Errors/DeregisterWirelessDeviceError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### DescribeEncryptionConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEncryptionConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeEncryptionConfigurationResponse`
- **Result**: `Task<ApiResult<DescribeEncryptionConfigurationResponse, DescribeEncryptionConfigurationError>> DescribeEncryptionConfigurationAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeEncryptionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEncryptionConfigurationResponse` | `src/AmazonIotCore/Models/DescribeEncryptionConfigurationResponse.cs` |
| `DescribeEncryptionConfigurationError` | `src/AmazonIotCore/Errors/DescribeEncryptionConfigurationError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DescribeTunnel

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTunnel(DescribeTunnelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeTunnelError>> DescribeTunnelAsResult(DescribeTunnelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeTunnelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTunnelOperationRequest` | `src/AmazonIotCore/Requests/Operations/DescribeTunnelOperationRequest.cs` |
| `XAmzTargetDescribeTunnel` | `src/AmazonIotCore/Models/Enums/XAmzTargetDescribeTunnel.cs` |
| `DescribeTunnelError` | `src/AmazonIotCore/Errors/DescribeTunnelError.cs` |

### DisassociateSbomFromPackageVersion

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateSbomFromPackageVersion(DisassociateSbomFromPackageVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageName`, `VersionName`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateSbomFromPackageVersionError>> DisassociateSbomFromPackageVersionAsResult(DisassociateSbomFromPackageVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateSbomFromPackageVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateSbomFromPackageVersionRequest` | `src/AmazonIotCore/Requests/Operations/DisassociateSbomFromPackageVersionRequest.cs` |
| `DisassociateSbomFromPackageVersionError` | `src/AmazonIotCore/Errors/DisassociateSbomFromPackageVersionError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIotCore/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### GetConnection

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetConnection(GetConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClientId`
- **Query params (wire ← C#)**: `includeSocketInformation` ← `IncludeSocketInformation`
- **Returns**: `GetConnectionResponse`
- **Result**: `Task<ApiResult<GetConnectionResponse, GetConnectionError>> GetConnectionAsResult(GetConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConnectionRequest` | `src/AmazonIotCore/Requests/Operations/GetConnectionRequest.cs` |
| `GetConnectionResponse` | `src/AmazonIotCore/Models/GetConnectionResponse.cs` |
| `GetConnectionError` | `src/AmazonIotCore/Errors/GetConnectionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ForbiddenException` | `src/AmazonIotCore/Models/ForbiddenException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### GetEventConfigurationByResourceTypes

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetEventConfigurationByResourceTypes(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetEventConfigurationByResourceTypesResponse`
- **Result**: `Task<ApiResult<GetEventConfigurationByResourceTypesResponse, GetEventConfigurationByResourceTypesError>> GetEventConfigurationByResourceTypesAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEventConfigurationByResourceTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEventConfigurationByResourceTypesResponse` | `src/AmazonIotCore/Models/GetEventConfigurationByResourceTypesResponse.cs` |
| `GetEventConfigurationByResourceTypesError` | `src/AmazonIotCore/Errors/GetEventConfigurationByResourceTypesError.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### GetMetricConfiguration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetMetricConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetMetricConfigurationResponse`
- **Result**: `Task<ApiResult<GetMetricConfigurationResponse, GetMetricConfigurationError>> GetMetricConfigurationAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMetricConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMetricConfigurationResponse` | `src/AmazonIotCore/Models/GetMetricConfigurationResponse.cs` |
| `GetMetricConfigurationError` | `src/AmazonIotCore/Errors/GetMetricConfigurationError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### GetMetrics

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetMetrics(GetMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetMetricsResponse`
- **Result**: `Task<ApiResult<GetMetricsResponse, GetMetricsError>> GetMetricsAsResult(GetMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMetricsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMetricsRequest` | `src/AmazonIotCore/Requests/Operations/GetMetricsRequest.cs` |
| `MetricsRequest` | `src/AmazonIotCore/Models/MetricsRequest.cs` |
| `GetMetricsResponse` | `src/AmazonIotCore/Models/GetMetricsResponse.cs` |
| `GetMetricsError` | `src/AmazonIotCore/Errors/GetMetricsError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### GetPackageConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetPackageConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetPackageConfigurationResponse`
- **Result**: `Task<ApiResult<GetPackageConfigurationResponse, GetPackageConfigurationError>> GetPackageConfigurationAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPackageConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPackageConfigurationResponse` | `src/AmazonIotCore/Models/GetPackageConfigurationResponse.cs` |
| `GetPackageConfigurationError` | `src/AmazonIotCore/Errors/GetPackageConfigurationError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### GetPosition

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPosition(GetPositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceIdentifier`, `ResourceType`
- **Query params (wire ← C#)**: `resourceType` ← `ResourceType`
- **Returns**: `GetPositionResponse`
- **Result**: `Task<ApiResult<GetPositionResponse, GetPositionError>> GetPositionAsResult(GetPositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPositionError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPositionRequest` | `src/AmazonIotCore/Requests/Operations/GetPositionRequest.cs` |
| `ResourceTypeAwsIoTOperationsApi` | `src/AmazonIotCore/Models/Enums/ResourceTypeAwsIoTOperationsApi.cs` |
| `GetPositionResponse` | `src/AmazonIotCore/Models/GetPositionResponse.cs` |
| `GetPositionError` | `src/AmazonIotCore/Errors/GetPositionError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### GetPositionEstimate

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPositionEstimate(GetPositionEstimateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetPositionEstimateResponse`
- **Result**: `Task<ApiResult<GetPositionEstimateResponse, GetPositionEstimateError>> GetPositionEstimateAsResult(GetPositionEstimateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPositionEstimateError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPositionEstimateRequest` | `src/AmazonIotCore/Requests/Operations/GetPositionEstimateRequest.cs` |
| `PositionEstimateRequest` | `src/AmazonIotCore/Models/PositionEstimateRequest.cs` |
| `GetPositionEstimateResponse` | `src/AmazonIotCore/Models/GetPositionEstimateResponse.cs` |
| `GetPositionEstimateError` | `src/AmazonIotCore/Errors/GetPositionEstimateError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### GetResourcePosition

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetResourcePosition(GetResourcePositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceIdentifier`, `ResourceType`
- **Query params (wire ← C#)**: `resourceType` ← `ResourceType`
- **Returns**: `GetResourcePositionResponse`
- **Result**: `Task<ApiResult<GetResourcePositionResponse, GetResourcePositionError>> GetResourcePositionAsResult(GetResourcePositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetResourcePositionError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourcePositionRequest` | `src/AmazonIotCore/Requests/Operations/GetResourcePositionRequest.cs` |
| `ResourceTypeAwsIoTOperationsApi` | `src/AmazonIotCore/Models/Enums/ResourceTypeAwsIoTOperationsApi.cs` |
| `GetResourcePositionResponse` | `src/AmazonIotCore/Models/GetResourcePositionResponse.cs` |
| `GetResourcePositionError` | `src/AmazonIotCore/Errors/GetResourcePositionError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### GetRetainedMessage

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetRetainedMessage(GetRetainedMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Topic`
- **Returns**: `GetRetainedMessageResponse`
- **Result**: `Task<ApiResult<GetRetainedMessageResponse, GetRetainedMessageError>> GetRetainedMessageAsResult(GetRetainedMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRetainedMessageError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetMethodNotAllowedException([NotNullWhen(true)] out MethodNotAllowedException? value)` [405] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRetainedMessageRequest` | `src/AmazonIotCore/Requests/Operations/GetRetainedMessageRequest.cs` |
| `GetRetainedMessageResponse` | `src/AmazonIotCore/Models/GetRetainedMessageResponse.cs` |
| `GetRetainedMessageError` | `src/AmazonIotCore/Errors/GetRetainedMessageError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `MethodNotAllowedException` | `src/AmazonIotCore/Models/MethodNotAllowedException.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### GetServiceEndpoint

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetServiceEndpoint(GetServiceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `serviceType` ← `ServiceType`
- **Returns**: `GetServiceEndpointResponse`
- **Result**: `Task<ApiResult<GetServiceEndpointResponse, GetServiceEndpointError>> GetServiceEndpointAsResult(GetServiceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetServiceEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetServiceEndpointRequest` | `src/AmazonIotCore/Requests/Operations/GetServiceEndpointRequest.cs` |
| `ServiceTypeGetServiceEndpoint` | `src/AmazonIotCore/Models/Enums/ServiceTypeGetServiceEndpoint.cs` |
| `GetServiceEndpointResponse` | `src/AmazonIotCore/Models/GetServiceEndpointResponse.cs` |
| `GetServiceEndpointError` | `src/AmazonIotCore/Errors/GetServiceEndpointError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### GetSuiteRunReport

- **Server group**: `Quinary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetSuiteRunReport(GetSuiteRunReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SuiteDefinitionId`, `SuiteRunId`
- **Returns**: `GetSuiteRunReportResponse`
- **Result**: `Task<ApiResult<GetSuiteRunReportResponse, GetSuiteRunReportError>> GetSuiteRunReportAsResult(GetSuiteRunReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSuiteRunReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotdeviceadvisorValidationException([NotNullWhen(true)] out ApiIotdeviceadvisorValidationException? value)` [400] · `TryGetApiIotdeviceadvisorResourceNotFoundException([NotNullWhen(true)] out ApiIotdeviceadvisorResourceNotFoundException? value)` [404] · `TryGetApiIotdeviceadvisorInternalServerException([NotNullWhen(true)] out ApiIotdeviceadvisorInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSuiteRunReportRequest` | `src/AmazonIotCore/Requests/Operations/GetSuiteRunReportRequest.cs` |
| `GetSuiteRunReportResponse` | `src/AmazonIotCore/Models/GetSuiteRunReportResponse.cs` |
| `GetSuiteRunReportError` | `src/AmazonIotCore/Errors/GetSuiteRunReportError.cs` |
| `ApiIotdeviceadvisorValidationException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorValidationException.cs` |
| `ApiIotdeviceadvisorResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorResourceNotFoundException.cs` |
| `ApiIotdeviceadvisorInternalServerException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorInternalServerException.cs` |

### GetThingConnectivityData

- **Auth**: `options.Sigv4`
- **Signature**: `GetThingConnectivityData(GetThingConnectivityDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Returns**: `GetThingConnectivityDataResponse`
- **Result**: `Task<ApiResult<GetThingConnectivityDataResponse, GetThingConnectivityDataError>> GetThingConnectivityDataAsResult(GetThingConnectivityDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetThingConnectivityDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetIndexNotReadyException([NotNullWhen(true)] out IndexNotReadyException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetThingConnectivityDataRequest` | `src/AmazonIotCore/Requests/Operations/GetThingConnectivityDataRequest.cs` |
| `ThingsConnectivityDataRequest` | `src/AmazonIotCore/Models/ThingsConnectivityDataRequest.cs` |
| `GetThingConnectivityDataResponse` | `src/AmazonIotCore/Models/GetThingConnectivityDataResponse.cs` |
| `GetThingConnectivityDataError` | `src/AmazonIotCore/Errors/GetThingConnectivityDataError.cs` |
| `IndexNotReadyException` | `src/AmazonIotCore/Models/IndexNotReadyException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### GetV2LoggingOptions

- **Auth**: `options.Sigv4`
- **Signature**: `GetV2LoggingOptions(GetV2LoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `verbose` ← `Verbose`
- **Returns**: `GetV2LoggingOptionsResponse`
- **Result**: `Task<ApiResult<GetV2LoggingOptionsResponse, GetV2LoggingOptionsError>> GetV2LoggingOptionsAsResult(GetV2LoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV2LoggingOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNotConfiguredException([NotNullWhen(true)] out NotConfiguredException? value)` [404] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV2LoggingOptionsRequest` | `src/AmazonIotCore/Requests/Operations/GetV2LoggingOptionsRequest.cs` |
| `GetV2LoggingOptionsResponse` | `src/AmazonIotCore/Models/GetV2LoggingOptionsResponse.cs` |
| `GetV2LoggingOptionsError` | `src/AmazonIotCore/Errors/GetV2LoggingOptionsError.cs` |
| `NotConfiguredException` | `src/AmazonIotCore/Models/NotConfiguredException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### GetWirelessDeviceStatistics

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetWirelessDeviceStatistics(GetWirelessDeviceStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WirelessDeviceId`
- **Returns**: `GetWirelessDeviceStatisticsResponse`
- **Result**: `Task<ApiResult<GetWirelessDeviceStatisticsResponse, GetWirelessDeviceStatisticsError>> GetWirelessDeviceStatisticsAsResult(GetWirelessDeviceStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWirelessDeviceStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWirelessDeviceStatisticsRequest` | `src/AmazonIotCore/Requests/Operations/GetWirelessDeviceStatisticsRequest.cs` |
| `GetWirelessDeviceStatisticsResponse` | `src/AmazonIotCore/Models/GetWirelessDeviceStatisticsResponse.cs` |
| `GetWirelessDeviceStatisticsError` | `src/AmazonIotCore/Errors/GetWirelessDeviceStatisticsError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### GetWirelessGatewayFirmwareInformation

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetWirelessGatewayFirmwareInformation(GetWirelessGatewayFirmwareInformationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GetWirelessGatewayFirmwareInformationResponse`
- **Result**: `Task<ApiResult<GetWirelessGatewayFirmwareInformationResponse, GetWirelessGatewayFirmwareInformationError>> GetWirelessGatewayFirmwareInformationAsResult(GetWirelessGatewayFirmwareInformationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWirelessGatewayFirmwareInformationError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWirelessGatewayFirmwareInformationRequest` | `src/AmazonIotCore/Requests/Operations/GetWirelessGatewayFirmwareInformationRequest.cs` |
| `GetWirelessGatewayFirmwareInformationResponse` | `src/AmazonIotCore/Models/GetWirelessGatewayFirmwareInformationResponse.cs` |
| `GetWirelessGatewayFirmwareInformationError` | `src/AmazonIotCore/Errors/GetWirelessGatewayFirmwareInformationError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### GetWirelessGatewayStatistics

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetWirelessGatewayStatistics(GetWirelessGatewayStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WirelessGatewayId`
- **Returns**: `GetWirelessGatewayStatisticsResponse`
- **Result**: `Task<ApiResult<GetWirelessGatewayStatisticsResponse, GetWirelessGatewayStatisticsError>> GetWirelessGatewayStatisticsAsResult(GetWirelessGatewayStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWirelessGatewayStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWirelessGatewayStatisticsRequest` | `src/AmazonIotCore/Requests/Operations/GetWirelessGatewayStatisticsRequest.cs` |
| `GetWirelessGatewayStatisticsResponse` | `src/AmazonIotCore/Models/GetWirelessGatewayStatisticsResponse.cs` |
| `GetWirelessGatewayStatisticsError` | `src/AmazonIotCore/Errors/GetWirelessGatewayStatisticsError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### ListNamedShadowsForThing

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListNamedShadowsForThing(ListNamedShadowsForThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `pageSize` ← `PageSize`
- **Returns**: `ListNamedShadowsForThingResponse`
- **Result**: `Task<ApiResult<ListNamedShadowsForThingResponse, ListNamedShadowsForThingError>> ListNamedShadowsForThingAsResult(ListNamedShadowsForThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNamedShadowsForThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetMethodNotAllowedException([NotNullWhen(true)] out MethodNotAllowedException? value)` [405] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNamedShadowsForThingRequest` | `src/AmazonIotCore/Requests/Operations/ListNamedShadowsForThingRequest.cs` |
| `ListNamedShadowsForThingResponse` | `src/AmazonIotCore/Models/ListNamedShadowsForThingResponse.cs` |
| `ListNamedShadowsForThingError` | `src/AmazonIotCore/Errors/ListNamedShadowsForThingError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `MethodNotAllowedException` | `src/AmazonIotCore/Models/MethodNotAllowedException.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListRetainedMessages

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListRetainedMessages(ListRetainedMessagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListRetainedMessagesResponse`
- **Result**: `Task<ApiResult<ListRetainedMessagesResponse, ListRetainedMessagesError>> ListRetainedMessagesAsResult(ListRetainedMessagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRetainedMessagesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetMethodNotAllowedException([NotNullWhen(true)] out MethodNotAllowedException? value)` [405] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRetainedMessagesRequest` | `src/AmazonIotCore/Requests/Operations/ListRetainedMessagesRequest.cs` |
| `ListRetainedMessagesResponse` | `src/AmazonIotCore/Models/ListRetainedMessagesResponse.cs` |
| `ListRetainedMessagesError` | `src/AmazonIotCore/Errors/ListRetainedMessagesError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `MethodNotAllowedException` | `src/AmazonIotCore/Models/MethodNotAllowedException.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListSbomValidationResults

- **Auth**: `options.Sigv4`
- **Signature**: `ListSbomValidationResults(ListSbomValidationResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageName`, `VersionName`
- **Query params (wire ← C#)**: `validationResult` ← `ValidationResult`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListSbomValidationResultsResponse`
- **Result**: `Task<ApiResult<ListSbomValidationResultsResponse, ListSbomValidationResultsError>> ListSbomValidationResultsAsResult(ListSbomValidationResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSbomValidationResultsError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSbomValidationResultsRequest` | `src/AmazonIotCore/Requests/Operations/ListSbomValidationResultsRequest.cs` |
| `ValidationResultListSbomValidationResults` | `src/AmazonIotCore/Models/Enums/ValidationResultListSbomValidationResults.cs` |
| `ListSbomValidationResultsResponse` | `src/AmazonIotCore/Models/ListSbomValidationResultsResponse.cs` |
| `ListSbomValidationResultsError` | `src/AmazonIotCore/Errors/ListSbomValidationResultsError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### ListSubscriptions

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListSubscriptions(ListSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClientId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListSubscriptionsResponse`
- **Result**: `Task<ApiResult<ListSubscriptionsResponse, ListSubscriptionsError>> ListSubscriptionsAsResult(ListSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSubscriptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSubscriptionsRequest` | `src/AmazonIotCore/Requests/Operations/ListSubscriptionsRequest.cs` |
| `ListSubscriptionsResponse` | `src/AmazonIotCore/Models/ListSubscriptionsResponse.cs` |
| `ListSubscriptionsError` | `src/AmazonIotCore/Errors/ListSubscriptionsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ForbiddenException` | `src/AmazonIotCore/Models/ForbiddenException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListThingPrincipalsV2

- **Auth**: `options.Sigv4`
- **Signature**: `ListThingPrincipalsV2(ListThingPrincipalsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `thingPrincipalType` ← `ThingPrincipalType`
- **Returns**: `ListThingPrincipalsV2Response`
- **Result**: `Task<ApiResult<ListThingPrincipalsV2Response, ListThingPrincipalsV2Error>> ListThingPrincipalsV2AsResult(ListThingPrincipalsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListThingPrincipalsV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingPrincipalsV2Request` | `src/AmazonIotCore/Requests/Operations/ListThingPrincipalsV2Request.cs` |
| `ThingPrincipalTypeListThingPrincipalsV2` | `src/AmazonIotCore/Models/Enums/ThingPrincipalTypeListThingPrincipalsV2.cs` |
| `ListThingPrincipalsV2Response` | `src/AmazonIotCore/Models/ListThingPrincipalsV2Response.cs` |
| `ListThingPrincipalsV2Error` | `src/AmazonIotCore/Errors/ListThingPrincipalsV2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListTunnels

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTunnels(ListTunnelsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> ListTunnelsAsResult(ListTunnelsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListTunnelsOperationRequest` | `src/AmazonIotCore/Requests/Operations/ListTunnelsOperationRequest.cs` |
| `XAmzTargetListTunnels` | `src/AmazonIotCore/Models/Enums/XAmzTargetListTunnels.cs` |

### ListV2LoggingLevels

- **Auth**: `options.Sigv4`
- **Signature**: `ListV2LoggingLevels(ListV2LoggingLevelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `targetType` ← `TargetType`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListV2LoggingLevelsResponse`
- **Result**: `Task<ApiResult<ListV2LoggingLevelsResponse, ListV2LoggingLevelsError>> ListV2LoggingLevelsAsResult(ListV2LoggingLevelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListV2LoggingLevelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetNotConfiguredException([NotNullWhen(true)] out NotConfiguredException? value)` [404] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListV2LoggingLevelsRequest` | `src/AmazonIotCore/Requests/Operations/ListV2LoggingLevelsRequest.cs` |
| `TargetTypeVariantQipmwb` | `src/AmazonIotCore/Models/Enums/TargetTypeVariantQipmwb.cs` |
| `ListV2LoggingLevelsResponse` | `src/AmazonIotCore/Models/ListV2LoggingLevelsResponse.cs` |
| `ListV2LoggingLevelsError` | `src/AmazonIotCore/Errors/ListV2LoggingLevelsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `NotConfiguredException` | `src/AmazonIotCore/Models/NotConfiguredException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListWirelessDeviceImportTasks

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListWirelessDeviceImportTasks(ListWirelessDeviceImportTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListWirelessDeviceImportTasksResponse`
- **Result**: `Task<ApiResult<ListWirelessDeviceImportTasksResponse, ListWirelessDeviceImportTasksError>> ListWirelessDeviceImportTasksAsResult(ListWirelessDeviceImportTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWirelessDeviceImportTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWirelessDeviceImportTasksRequest` | `src/AmazonIotCore/Requests/Operations/ListWirelessDeviceImportTasksRequest.cs` |
| `ListWirelessDeviceImportTasksResponse` | `src/AmazonIotCore/Models/ListWirelessDeviceImportTasksResponse.cs` |
| `ListWirelessDeviceImportTasksError` | `src/AmazonIotCore/Errors/ListWirelessDeviceImportTasksError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### OpenTunnel

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `OpenTunnel(OpenTunnelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, OpenTunnelError>> OpenTunnelAsResult(OpenTunnelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<OpenTunnelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpenTunnelOperationRequest` | `src/AmazonIotCore/Requests/Operations/OpenTunnelOperationRequest.cs` |
| `XAmzTargetOpenTunnel` | `src/AmazonIotCore/Models/Enums/XAmzTargetOpenTunnel.cs` |
| `OpenTunnelError` | `src/AmazonIotCore/Errors/OpenTunnelError.cs` |

### Publish

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `Publish(PublishRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Topic`
- **Query params (wire ← C#)**: `qos` ← `Qos`, `retain` ← `Retain`, `contentType` ← `ContentTypeQuery`, `responseTopic` ← `ResponseTopic`, `messageExpiry` ← `MessageExpiry`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, PublishError>> PublishAsResult(PublishRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PublishError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetMethodNotAllowedException([NotNullWhen(true)] out MethodNotAllowedException? value)` [405] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PublishRequest` | `src/AmazonIotCore/Requests/Operations/PublishRequest.cs` |
| `XAmzMqtt5PayloadFormatIndicator` | `src/AmazonIotCore/Models/Enums/XAmzMqtt5PayloadFormatIndicator.cs` |
| `PublishError` | `src/AmazonIotCore/Errors/PublishError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `MethodNotAllowedException` | `src/AmazonIotCore/Models/MethodNotAllowedException.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### RotateTunnelAccessToken

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `RotateTunnelAccessToken(RotateTunnelAccessTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RotateTunnelAccessTokenError>> RotateTunnelAccessTokenAsResult(RotateTunnelAccessTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RotateTunnelAccessTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RotateTunnelAccessTokenOperationRequest` | `src/AmazonIotCore/Requests/Operations/RotateTunnelAccessTokenOperationRequest.cs` |
| `XAmzTargetRotateTunnelAccessToken` | `src/AmazonIotCore/Models/Enums/XAmzTargetRotateTunnelAccessToken.cs` |
| `RotateTunnelAccessTokenError` | `src/AmazonIotCore/Errors/RotateTunnelAccessTokenError.cs` |

### SendDirectMessage

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `SendDirectMessage(SendDirectMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClientId`, `Topic`
- **Query params (wire ← C#)**: `topic` ← `Topic`, `contentType` ← `ContentTypeQuery`, `responseTopic` ← `ResponseTopic`, `confirmation` ← `Confirmation`, `timeout` ← `Timeout`
- **Returns**: `SendDirectMessageResponse`
- **Result**: `Task<ApiResult<SendDirectMessageResponse, SendDirectMessageError>> SendDirectMessageAsResult(SendDirectMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SendDirectMessageError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestEntityTooLargeException([NotNullWhen(true)] out RequestEntityTooLargeException? value)` [413] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetGatewayTimeoutException([NotNullWhen(true)] out GatewayTimeoutException? value)` [504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendDirectMessageRequest` | `src/AmazonIotCore/Requests/Operations/SendDirectMessageRequest.cs` |
| `XAmzMqtt5PayloadFormatIndicator` | `src/AmazonIotCore/Models/Enums/XAmzMqtt5PayloadFormatIndicator.cs` |
| `SendDirectMessageResponse` | `src/AmazonIotCore/Models/SendDirectMessageResponse.cs` |
| `SendDirectMessageError` | `src/AmazonIotCore/Errors/SendDirectMessageError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ForbiddenException` | `src/AmazonIotCore/Models/ForbiddenException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `RequestEntityTooLargeException` | `src/AmazonIotCore/Models/RequestEntityTooLargeException.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `GatewayTimeoutException` | `src/AmazonIotCore/Models/GatewayTimeoutException.cs` |

### SetV2LoggingLevel

- **Auth**: `options.Sigv4`
- **Signature**: `SetV2LoggingLevel(SetV2LoggingLevelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, SetV2LoggingLevelError>> SetV2LoggingLevelAsResult(SetV2LoggingLevelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SetV2LoggingLevelError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetNotConfiguredException([NotNullWhen(true)] out NotConfiguredException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetV2LoggingLevelRequest` | `src/AmazonIotCore/Requests/Operations/SetV2LoggingLevelRequest.cs` |
| `V2LoggingLevelRequest` | `src/AmazonIotCore/Models/V2LoggingLevelRequest.cs` |
| `SetV2LoggingLevelError` | `src/AmazonIotCore/Errors/SetV2LoggingLevelError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `NotConfiguredException` | `src/AmazonIotCore/Models/NotConfiguredException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### SetV2LoggingOptions

- **Auth**: `options.Sigv4`
- **Signature**: `SetV2LoggingOptions(SetV2LoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, SetV2LoggingOptionsError>> SetV2LoggingOptionsAsResult(SetV2LoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SetV2LoggingOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetV2LoggingOptionsRequest` | `src/AmazonIotCore/Requests/Operations/SetV2LoggingOptionsRequest.cs` |
| `V2LoggingOptionsRequest` | `src/AmazonIotCore/Models/V2LoggingOptionsRequest.cs` |
| `SetV2LoggingOptionsError` | `src/AmazonIotCore/Errors/SetV2LoggingOptionsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### StartBulkAssociateWirelessDeviceWithMulticastGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `StartBulkAssociateWirelessDeviceWithMulticastGroup(StartBulkAssociateWirelessDeviceWithMulticastGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StartBulkAssociateWirelessDeviceWithMulticastGroupError>> StartBulkAssociateWirelessDeviceWithMulticastGroupAsResult(StartBulkAssociateWirelessDeviceWithMulticastGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartBulkAssociateWirelessDeviceWithMulticastGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartBulkAssociateWirelessDeviceWithMulticastGroupRequest` | `src/AmazonIotCore/Requests/Operations/StartBulkAssociateWirelessDeviceWithMulticastGroupRequest.cs` |
| `MulticastGroupsBulkRequest` | `src/AmazonIotCore/Models/MulticastGroupsBulkRequest.cs` |
| `StartBulkAssociateWirelessDeviceWithMulticastGroupError` | `src/AmazonIotCore/Errors/StartBulkAssociateWirelessDeviceWithMulticastGroupError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### StartBulkDisassociateWirelessDeviceFromMulticastGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `StartBulkDisassociateWirelessDeviceFromMulticastGroup(StartBulkDisassociateWirelessDeviceFromMulticastGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StartBulkDisassociateWirelessDeviceFromMulticastGroupError>> StartBulkDisassociateWirelessDeviceFromMulticastGroupAsResult(StartBulkDisassociateWirelessDeviceFromMulticastGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartBulkDisassociateWirelessDeviceFromMulticastGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartBulkDisassociateWirelessDeviceFromMulticastGroupRequest` | `src/AmazonIotCore/Requests/Operations/StartBulkDisassociateWirelessDeviceFromMulticastGroupRequest.cs` |
| `MulticastGroupsBulkRequest` | `src/AmazonIotCore/Models/MulticastGroupsBulkRequest.cs` |
| `StartBulkDisassociateWirelessDeviceFromMulticastGroupError` | `src/AmazonIotCore/Errors/StartBulkDisassociateWirelessDeviceFromMulticastGroupError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### StartSingleWirelessDeviceImportTask

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `StartSingleWirelessDeviceImportTask(StartSingleWirelessDeviceImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartSingleWirelessDeviceImportTaskResponse`
- **Result**: `Task<ApiResult<StartSingleWirelessDeviceImportTaskResponse, StartSingleWirelessDeviceImportTaskError>> StartSingleWirelessDeviceImportTaskAsResult(StartSingleWirelessDeviceImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartSingleWirelessDeviceImportTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartSingleWirelessDeviceImportTaskRequest` | `src/AmazonIotCore/Requests/Operations/StartSingleWirelessDeviceImportTaskRequest.cs` |
| `WirelessSingleDeviceImportTaskRequest` | `src/AmazonIotCore/Models/WirelessSingleDeviceImportTaskRequest.cs` |
| `StartSingleWirelessDeviceImportTaskResponse` | `src/AmazonIotCore/Models/StartSingleWirelessDeviceImportTaskResponse.cs` |
| `StartSingleWirelessDeviceImportTaskError` | `src/AmazonIotCore/Errors/StartSingleWirelessDeviceImportTaskError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### StopSuiteRun

- **Server group**: `Quinary`
- **Auth**: `options.Sigv4`
- **Signature**: `StopSuiteRun(StopSuiteRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SuiteDefinitionId`, `SuiteRunId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopSuiteRunError>> StopSuiteRunAsResult(StopSuiteRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopSuiteRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotdeviceadvisorValidationException([NotNullWhen(true)] out ApiIotdeviceadvisorValidationException? value)` [400] · `TryGetApiIotdeviceadvisorResourceNotFoundException([NotNullWhen(true)] out ApiIotdeviceadvisorResourceNotFoundException? value)` [404] · `TryGetApiIotdeviceadvisorInternalServerException([NotNullWhen(true)] out ApiIotdeviceadvisorInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopSuiteRunRequest` | `src/AmazonIotCore/Requests/Operations/StopSuiteRunRequest.cs` |
| `StopSuiteRunError` | `src/AmazonIotCore/Errors/StopSuiteRunError.cs` |
| `ApiIotdeviceadvisorValidationException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorValidationException.cs` |
| `ApiIotdeviceadvisorResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorResourceNotFoundException.cs` |
| `ApiIotdeviceadvisorInternalServerException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorInternalServerException.cs` |

### TestWirelessDevice

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `TestWirelessDevice(TestWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `TestWirelessDeviceResponse`
- **Result**: `Task<ApiResult<TestWirelessDeviceResponse, TestWirelessDeviceError>> TestWirelessDeviceAsResult(TestWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TestWirelessDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TestWirelessDeviceRequest` | `src/AmazonIotCore/Requests/Operations/TestWirelessDeviceRequest.cs` |
| `TestWirelessDeviceResponse` | `src/AmazonIotCore/Models/TestWirelessDeviceResponse.cs` |
| `TestWirelessDeviceError` | `src/AmazonIotCore/Errors/TestWirelessDeviceError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### UpdateEncryptionConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEncryptionConfiguration(UpdateEncryptionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateEncryptionConfigurationError>> UpdateEncryptionConfigurationAsResult(UpdateEncryptionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateEncryptionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEncryptionConfigurationRequest` | `src/AmazonIotCore/Requests/Operations/UpdateEncryptionConfigurationRequest.cs` |
| `EncryptionConfigurationRequest` | `src/AmazonIotCore/Models/EncryptionConfigurationRequest.cs` |
| `UpdateEncryptionConfigurationError` | `src/AmazonIotCore/Errors/UpdateEncryptionConfigurationError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### UpdateEventConfigurationByResourceTypes

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEventConfigurationByResourceTypes(UpdateEventConfigurationByResourceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateEventConfigurationByResourceTypesError>> UpdateEventConfigurationByResourceTypesAsResult(UpdateEventConfigurationByResourceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateEventConfigurationByResourceTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEventConfigurationByResourceTypesRequest` | `src/AmazonIotCore/Requests/Operations/UpdateEventConfigurationByResourceTypesRequest.cs` |
| `GetEventConfigurationByResourceTypesResponse` | `src/AmazonIotCore/Models/GetEventConfigurationByResourceTypesResponse.cs` |
| `UpdateEventConfigurationByResourceTypesError` | `src/AmazonIotCore/Errors/UpdateEventConfigurationByResourceTypesError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### UpdateMetricConfiguration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateMetricConfiguration(UpdateMetricConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateMetricConfigurationError>> UpdateMetricConfigurationAsResult(UpdateMetricConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateMetricConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMetricConfigurationRequest` | `src/AmazonIotCore/Requests/Operations/UpdateMetricConfigurationRequest.cs` |
| `GetMetricConfigurationResponse` | `src/AmazonIotCore/Models/GetMetricConfigurationResponse.cs` |
| `UpdateMetricConfigurationError` | `src/AmazonIotCore/Errors/UpdateMetricConfigurationError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### UpdatePackageConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePackageConfiguration(UpdatePackageConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdatePackageConfigurationError>> UpdatePackageConfigurationAsResult(UpdatePackageConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePackageConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePackageConfigurationRequest` | `src/AmazonIotCore/Requests/Operations/UpdatePackageConfigurationRequest.cs` |
| `GetPackageConfigurationResponse` | `src/AmazonIotCore/Models/GetPackageConfigurationResponse.cs` |
| `UpdatePackageConfigurationError` | `src/AmazonIotCore/Errors/UpdatePackageConfigurationError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `ConflictException` | `src/AmazonIotCore/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### UpdatePosition

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePosition(UpdatePositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceIdentifier`, `ResourceType`
- **Query params (wire ← C#)**: `resourceType` ← `ResourceType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdatePositionError>> UpdatePositionAsResult(UpdatePositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePositionError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePositionRequest` | `src/AmazonIotCore/Requests/Operations/UpdatePositionRequest.cs` |
| `ResourceTypeAwsIoTOperationsApi` | `src/AmazonIotCore/Models/Enums/ResourceTypeAwsIoTOperationsApi.cs` |
| `PositionsRequest` | `src/AmazonIotCore/Models/PositionsRequest.cs` |
| `UpdatePositionError` | `src/AmazonIotCore/Errors/UpdatePositionError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### UpdateResourcePosition

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateResourcePosition(UpdateResourcePositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceIdentifier`, `ResourceType`
- **Query params (wire ← C#)**: `resourceType` ← `ResourceType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateResourcePositionError>> UpdateResourcePositionAsResult(UpdateResourcePositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateResourcePositionError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateResourcePositionRequest` | `src/AmazonIotCore/Requests/Operations/UpdateResourcePositionRequest.cs` |
| `ResourceTypeAwsIoTOperationsApi` | `src/AmazonIotCore/Models/Enums/ResourceTypeAwsIoTOperationsApi.cs` |
| `UpdateResourcePositionError` | `src/AmazonIotCore/Errors/UpdateResourcePositionError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

