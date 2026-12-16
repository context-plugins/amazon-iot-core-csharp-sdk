<!-- Generated file — do not edit; regenerated with the SDK. -->

# Certificates — operations

Accessor: `client.Certificates` · Source: `src/AmazonIotCore/Api/Certificates.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateWirelessGatewayWithCertificate

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AssociateWirelessGatewayWithCertificate(AssociateWirelessGatewayWithCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AssociateWirelessGatewayWithCertificateResponse`
- **Result**: `Task<ApiResult<AssociateWirelessGatewayWithCertificateResponse, AssociateWirelessGatewayWithCertificateError>> AssociateWirelessGatewayWithCertificateAsResult(AssociateWirelessGatewayWithCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateWirelessGatewayWithCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateWirelessGatewayWithCertificateRequest` | `src/AmazonIotCore/Requests/Certificates/AssociateWirelessGatewayWithCertificateRequest.cs` |
| `WirelessGatewaysCertificateRequest` | `src/AmazonIotCore/Models/WirelessGatewaysCertificateRequest.cs` |
| `AssociateWirelessGatewayWithCertificateResponse` | `src/AmazonIotCore/Models/AssociateWirelessGatewayWithCertificateResponse.cs` |
| `AssociateWirelessGatewayWithCertificateError` | `src/AmazonIotCore/Errors/AssociateWirelessGatewayWithCertificateError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### CreateCertificateFromCsr

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCertificateFromCsr(CreateCertificateFromCsrRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `setAsActive` ← `SetAsActive`
- **Returns**: `CreateCertificateFromCsrResponse`
- **Result**: `Task<ApiResult<CreateCertificateFromCsrResponse, CreateCertificateFromCsrError>> CreateCertificateFromCsrAsResult(CreateCertificateFromCsrRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCertificateFromCsrError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCertificateFromCsrRequest` | `src/AmazonIotCore/Requests/Certificates/CreateCertificateFromCsrRequest.cs` |
| `CertificatesRequest` | `src/AmazonIotCore/Models/CertificatesRequest.cs` |
| `CreateCertificateFromCsrResponse` | `src/AmazonIotCore/Models/CreateCertificateFromCsrResponse.cs` |
| `CreateCertificateFromCsrError` | `src/AmazonIotCore/Errors/CreateCertificateFromCsrError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DeleteCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCertificate(DeleteCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateId`
- **Query params (wire ← C#)**: `forceDelete` ← `ForceDelete`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteCertificateError>> DeleteCertificateAsResult(DeleteCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetCertificateStateException([NotNullWhen(true)] out CertificateStateException? value)` [406] · `TryGetDeleteConflictException([NotNullWhen(true)] out DeleteConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCertificateRequest` | `src/AmazonIotCore/Requests/Certificates/DeleteCertificateRequest.cs` |
| `DeleteCertificateError` | `src/AmazonIotCore/Errors/DeleteCertificateError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `CertificateStateException` | `src/AmazonIotCore/Models/CertificateStateException.cs` |
| `DeleteConflictException` | `src/AmazonIotCore/Models/DeleteConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DescribeCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCertificate(DescribeCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateId`
- **Returns**: `DescribeCertificateResponse`
- **Result**: `Task<ApiResult<DescribeCertificateResponse, DescribeCertificateError>> DescribeCertificateAsResult(DescribeCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCertificateRequest` | `src/AmazonIotCore/Requests/Certificates/DescribeCertificateRequest.cs` |
| `DescribeCertificateResponse` | `src/AmazonIotCore/Models/DescribeCertificateResponse.cs` |
| `DescribeCertificateError` | `src/AmazonIotCore/Errors/DescribeCertificateError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DisassociateWirelessGatewayFromCertificate

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateWirelessGatewayFromCertificate(DisassociateWirelessGatewayFromCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateWirelessGatewayFromCertificateError>> DisassociateWirelessGatewayFromCertificateAsResult(DisassociateWirelessGatewayFromCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateWirelessGatewayFromCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateWirelessGatewayFromCertificateRequest` | `src/AmazonIotCore/Requests/Certificates/DisassociateWirelessGatewayFromCertificateRequest.cs` |
| `DisassociateWirelessGatewayFromCertificateError` | `src/AmazonIotCore/Errors/DisassociateWirelessGatewayFromCertificateError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### GetWirelessGatewayCertificate

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetWirelessGatewayCertificate(GetWirelessGatewayCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GetWirelessGatewayCertificateResponse`
- **Result**: `Task<ApiResult<GetWirelessGatewayCertificateResponse, GetWirelessGatewayCertificateError>> GetWirelessGatewayCertificateAsResult(GetWirelessGatewayCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWirelessGatewayCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWirelessGatewayCertificateRequest` | `src/AmazonIotCore/Requests/Certificates/GetWirelessGatewayCertificateRequest.cs` |
| `GetWirelessGatewayCertificateResponse` | `src/AmazonIotCore/Models/GetWirelessGatewayCertificateResponse.cs` |
| `GetWirelessGatewayCertificateError` | `src/AmazonIotCore/Errors/GetWirelessGatewayCertificateError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### ListCertificates

- **Auth**: `options.Sigv4`
- **Signature**: `ListCertificates(ListCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `pageSize` ← `PageSize`, `marker` ← `Marker`, `isAscendingOrder` ← `IsAscendingOrder`
- **Returns**: `ListCertificatesResponse`
- **Result**: `Task<ApiResult<ListCertificatesResponse, ListCertificatesError>> ListCertificatesAsResult(ListCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCertificatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCertificatesRequest` | `src/AmazonIotCore/Requests/Certificates/ListCertificatesRequest.cs` |
| `ListCertificatesResponse` | `src/AmazonIotCore/Models/ListCertificatesResponse.cs` |
| `ListCertificatesError` | `src/AmazonIotCore/Errors/ListCertificatesError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### RegisterCertificate2

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterCertificate2(RegisterCertificate2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `setAsActive` ← `SetAsActive`
- **Returns**: `RegisterCertificateResponse`
- **Result**: `Task<ApiResult<RegisterCertificateResponse, RegisterCertificate2Error>> RegisterCertificate2AsResult(RegisterCertificate2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterCertificate2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetCertificateValidationException([NotNullWhen(true)] out CertificateValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetCertificateStateException([NotNullWhen(true)] out CertificateStateException? value)` [406] · `TryGetCertificateConflictException([NotNullWhen(true)] out CertificateConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterCertificate2Request` | `src/AmazonIotCore/Requests/Certificates/RegisterCertificate2Request.cs` |
| `CertificateRegisterRequestAwsIoTCertificatesApi` | `src/AmazonIotCore/Models/CertificateRegisterRequestAwsIoTCertificatesApi.cs` |
| `RegisterCertificateResponse` | `src/AmazonIotCore/Models/RegisterCertificateResponse.cs` |
| `RegisterCertificate2Error` | `src/AmazonIotCore/Errors/RegisterCertificate2Error.cs` |
| `CertificateValidationException` | `src/AmazonIotCore/Models/CertificateValidationException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `CertificateStateException` | `src/AmazonIotCore/Models/CertificateStateException.cs` |
| `CertificateConflictException` | `src/AmazonIotCore/Models/CertificateConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### RegisterCertificateWithoutCa2

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterCertificateWithoutCa2(RegisterCertificateWithoutCa2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RegisterCertificateWithoutCaResponse`
- **Result**: `Task<ApiResult<RegisterCertificateWithoutCaResponse, RegisterCertificateWithoutCa2Error>> RegisterCertificateWithoutCa2AsResult(RegisterCertificateWithoutCa2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterCertificateWithoutCa2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetCertificateValidationException([NotNullWhen(true)] out CertificateValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetCertificateStateException([NotNullWhen(true)] out CertificateStateException? value)` [406] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterCertificateWithoutCa2Request` | `src/AmazonIotCore/Requests/Certificates/RegisterCertificateWithoutCa2Request.cs` |
| `CertificateRegisterNoCaRequest` | `src/AmazonIotCore/Models/CertificateRegisterNoCaRequest.cs` |
| `RegisterCertificateWithoutCaResponse` | `src/AmazonIotCore/Models/RegisterCertificateWithoutCaResponse.cs` |
| `RegisterCertificateWithoutCa2Error` | `src/AmazonIotCore/Errors/RegisterCertificateWithoutCa2Error.cs` |
| `CertificateValidationException` | `src/AmazonIotCore/Models/CertificateValidationException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `CertificateStateException` | `src/AmazonIotCore/Models/CertificateStateException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### UpdateCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCertificate(UpdateCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateId`, `NewStatus`
- **Query params (wire ← C#)**: `newStatus` ← `NewStatus`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateCertificateError>> UpdateCertificateAsResult(UpdateCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetCertificateStateException([NotNullWhen(true)] out CertificateStateException? value)` [406] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCertificateRequest` | `src/AmazonIotCore/Requests/Certificates/UpdateCertificateRequest.cs` |
| `NewStatusAwsIoTCertificatesApi` | `src/AmazonIotCore/Models/Enums/NewStatusAwsIoTCertificatesApi.cs` |
| `UpdateCertificateError` | `src/AmazonIotCore/Errors/UpdateCertificateError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `CertificateStateException` | `src/AmazonIotCore/Models/CertificateStateException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

