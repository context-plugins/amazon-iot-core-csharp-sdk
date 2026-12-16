<!-- Generated file — do not edit; regenerated with the SDK. -->

# CacertificateApi — operations

Accessor: `client.CacertificateApi` · Source: `src/AmazonIotCore/Api/CacertificateApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteCaCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCaCertificate(DeleteCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteCaCertificateError>> DeleteCaCertificateAsResult(DeleteCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCaCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetCertificateStateException([NotNullWhen(true)] out CertificateStateException? value)` [406] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCaCertificateRequest` | `src/AmazonIotCore/Requests/CacertificateApi/DeleteCaCertificateRequest.cs` |
| `DeleteCaCertificateError` | `src/AmazonIotCore/Errors/DeleteCaCertificateError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `CertificateStateException` | `src/AmazonIotCore/Models/CertificateStateException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DescribeCaCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCaCertificate(DescribeCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateId`
- **Returns**: `DescribeCaCertificateResponse`
- **Result**: `Task<ApiResult<DescribeCaCertificateResponse, DescribeCaCertificateError>> DescribeCaCertificateAsResult(DescribeCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCaCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCaCertificateRequest` | `src/AmazonIotCore/Requests/CacertificateApi/DescribeCaCertificateRequest.cs` |
| `DescribeCaCertificateResponse` | `src/AmazonIotCore/Models/DescribeCaCertificateResponse.cs` |
| `DescribeCaCertificateError` | `src/AmazonIotCore/Errors/DescribeCaCertificateError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### RegisterCaCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterCaCertificate(RegisterCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `setAsActive` ← `SetAsActive`, `allowAutoRegistration` ← `AllowAutoRegistration`
- **Returns**: `RegisterCaCertificateResponse`
- **Result**: `Task<ApiResult<RegisterCaCertificateResponse, RegisterCaCertificateError>> RegisterCaCertificateAsResult(RegisterCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterCaCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetCertificateValidationException([NotNullWhen(true)] out CertificateValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterCaCertificateRequest` | `src/AmazonIotCore/Requests/CacertificateApi/RegisterCaCertificateRequest.cs` |
| `CacertificateRequestRegisterCaCertificate` | `src/AmazonIotCore/Models/CacertificateRequestRegisterCaCertificate.cs` |
| `RegisterCaCertificateResponse` | `src/AmazonIotCore/Models/RegisterCaCertificateResponse.cs` |
| `RegisterCaCertificateError` | `src/AmazonIotCore/Errors/RegisterCaCertificateError.cs` |
| `CertificateValidationException` | `src/AmazonIotCore/Models/CertificateValidationException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### UpdateCaCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCaCertificate(UpdateCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateId`
- **Query params (wire ← C#)**: `newStatus` ← `NewStatus`, `newAutoRegistrationStatus` ← `NewAutoRegistrationStatus`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateCaCertificateError>> UpdateCaCertificateAsResult(UpdateCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCaCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCaCertificateRequest` | `src/AmazonIotCore/Requests/CacertificateApi/UpdateCaCertificateRequest.cs` |
| `NewStatus` | `src/AmazonIotCore/Models/Enums/NewStatus.cs` |
| `NewAutoRegistrationStatus` | `src/AmazonIotCore/Models/Enums/NewAutoRegistrationStatus.cs` |
| `CacertificateRequest` | `src/AmazonIotCore/Models/CacertificateRequest.cs` |
| `UpdateCaCertificateError` | `src/AmazonIotCore/Errors/UpdateCaCertificateError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

