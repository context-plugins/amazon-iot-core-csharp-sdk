<!-- Generated file — do not edit; regenerated with the SDK. -->

# Cacertificates — operations

Accessor: `client.Cacertificates` · Source: `src/AmazonIotCore/Api/Cacertificates.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteCaCertificate2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCaCertificate2(DeleteCaCertificate2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteCaCertificate2Error>> DeleteCaCertificate2AsResult(DeleteCaCertificate2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCaCertificate2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetCertificateStateException([NotNullWhen(true)] out CertificateStateException? value)` [406] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCaCertificate2Request` | `src/AmazonIotCore/Requests/Cacertificates/DeleteCaCertificate2Request.cs` |
| `DeleteCaCertificate2Error` | `src/AmazonIotCore/Errors/DeleteCaCertificate2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `CertificateStateException` | `src/AmazonIotCore/Models/CertificateStateException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DescribeCaCertificate2

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCaCertificate2(DescribeCaCertificate2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateId`
- **Returns**: `DescribeCaCertificateResponse`
- **Result**: `Task<ApiResult<DescribeCaCertificateResponse, DescribeCaCertificate2Error>> DescribeCaCertificate2AsResult(DescribeCaCertificate2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCaCertificate2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCaCertificate2Request` | `src/AmazonIotCore/Requests/Cacertificates/DescribeCaCertificate2Request.cs` |
| `DescribeCaCertificateResponse` | `src/AmazonIotCore/Models/DescribeCaCertificateResponse.cs` |
| `DescribeCaCertificate2Error` | `src/AmazonIotCore/Errors/DescribeCaCertificate2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListCaCertificates

- **Auth**: `options.Sigv4`
- **Signature**: `ListCaCertificates(ListCaCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `pageSize` ← `PageSize`, `marker` ← `Marker`, `isAscendingOrder` ← `IsAscendingOrder`, `templateName` ← `TemplateName`
- **Returns**: `ListCaCertificatesResponse`
- **Result**: `Task<ApiResult<ListCaCertificatesResponse, ListCaCertificatesError>> ListCaCertificatesAsResult(ListCaCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCaCertificatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCaCertificatesRequest` | `src/AmazonIotCore/Requests/Cacertificates/ListCaCertificatesRequest.cs` |
| `ListCaCertificatesResponse` | `src/AmazonIotCore/Models/ListCaCertificatesResponse.cs` |
| `ListCaCertificatesError` | `src/AmazonIotCore/Errors/ListCaCertificatesError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### RegisterCaCertificate2

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterCaCertificate2(RegisterCaCertificate2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `setAsActive` ← `SetAsActive`, `allowAutoRegistration` ← `AllowAutoRegistration`
- **Returns**: `RegisterCaCertificateResponse`
- **Result**: `Task<ApiResult<RegisterCaCertificateResponse, RegisterCaCertificate2Error>> RegisterCaCertificate2AsResult(RegisterCaCertificate2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterCaCertificate2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetCertificateValidationException([NotNullWhen(true)] out CertificateValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterCaCertificate2Request` | `src/AmazonIotCore/Requests/Cacertificates/RegisterCaCertificate2Request.cs` |
| `CacertificateRequestRegisterCaCertificate` | `src/AmazonIotCore/Models/CacertificateRequestRegisterCaCertificate.cs` |
| `RegisterCaCertificateResponse` | `src/AmazonIotCore/Models/RegisterCaCertificateResponse.cs` |
| `RegisterCaCertificate2Error` | `src/AmazonIotCore/Errors/RegisterCaCertificate2Error.cs` |
| `CertificateValidationException` | `src/AmazonIotCore/Models/CertificateValidationException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### UpdateCaCertificate2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCaCertificate2(UpdateCaCertificate2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateId`
- **Query params (wire ← C#)**: `newStatus` ← `NewStatus`, `newAutoRegistrationStatus` ← `NewAutoRegistrationStatus`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateCaCertificate2Error>> UpdateCaCertificate2AsResult(UpdateCaCertificate2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCaCertificate2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCaCertificate2Request` | `src/AmazonIotCore/Requests/Cacertificates/UpdateCaCertificate2Request.cs` |
| `NewStatus` | `src/AmazonIotCore/Models/Enums/NewStatus.cs` |
| `NewAutoRegistrationStatus` | `src/AmazonIotCore/Models/Enums/NewAutoRegistrationStatus.cs` |
| `CacertificateRequest` | `src/AmazonIotCore/Models/CacertificateRequest.cs` |
| `UpdateCaCertificate2Error` | `src/AmazonIotCore/Errors/UpdateCaCertificate2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

