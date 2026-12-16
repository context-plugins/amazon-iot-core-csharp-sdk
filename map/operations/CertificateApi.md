<!-- Generated file — do not edit; regenerated with the SDK. -->

# CertificateApi — operations

Accessor: `client.CertificateApi` · Source: `src/AmazonIotCore/Api/CertificateApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### RegisterCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterCertificate(RegisterCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `setAsActive` ← `SetAsActive`
- **Returns**: `RegisterCertificateResponse`
- **Result**: `Task<ApiResult<RegisterCertificateResponse, RegisterCertificateError>> RegisterCertificateAsResult(RegisterCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetCertificateValidationException([NotNullWhen(true)] out CertificateValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetCertificateStateException([NotNullWhen(true)] out CertificateStateException? value)` [406] · `TryGetCertificateConflictException([NotNullWhen(true)] out CertificateConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterCertificateRequest` | `src/AmazonIotCore/Requests/CertificateApi/RegisterCertificateRequest.cs` |
| `CertificateRegisterRequest` | `src/AmazonIotCore/Models/CertificateRegisterRequest.cs` |
| `RegisterCertificateResponse` | `src/AmazonIotCore/Models/RegisterCertificateResponse.cs` |
| `RegisterCertificateError` | `src/AmazonIotCore/Errors/RegisterCertificateError.cs` |
| `CertificateValidationException` | `src/AmazonIotCore/Models/CertificateValidationException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `CertificateStateException` | `src/AmazonIotCore/Models/CertificateStateException.cs` |
| `CertificateConflictException` | `src/AmazonIotCore/Models/CertificateConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### RegisterCertificateWithoutCa

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterCertificateWithoutCa(RegisterCertificateWithoutCaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RegisterCertificateWithoutCaResponse`
- **Result**: `Task<ApiResult<RegisterCertificateWithoutCaResponse, RegisterCertificateWithoutCaError>> RegisterCertificateWithoutCaAsResult(RegisterCertificateWithoutCaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterCertificateWithoutCaError>` — **Case A (typed)**
- **Error accessors**: `TryGetCertificateValidationException([NotNullWhen(true)] out CertificateValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetCertificateStateException([NotNullWhen(true)] out CertificateStateException? value)` [406] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterCertificateWithoutCaRequest` | `src/AmazonIotCore/Requests/CertificateApi/RegisterCertificateWithoutCaRequest.cs` |
| `CertificateRegisterNoCaRequest` | `src/AmazonIotCore/Models/CertificateRegisterNoCaRequest.cs` |
| `RegisterCertificateWithoutCaResponse` | `src/AmazonIotCore/Models/RegisterCertificateWithoutCaResponse.cs` |
| `RegisterCertificateWithoutCaError` | `src/AmazonIotCore/Errors/RegisterCertificateWithoutCaError.cs` |
| `CertificateValidationException` | `src/AmazonIotCore/Models/CertificateValidationException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `CertificateStateException` | `src/AmazonIotCore/Models/CertificateStateException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

