<!-- Generated file — do not edit; regenerated with the SDK. -->

# KeysAndCertificate — operations

Accessor: `client.KeysAndCertificate` · Source: `src/AmazonIotCore/Api/KeysAndCertificate.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateKeysAndCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `CreateKeysAndCertificate(CreateKeysAndCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `setAsActive` ← `SetAsActive`
- **Returns**: `CreateKeysAndCertificateResponse`
- **Result**: `Task<ApiResult<CreateKeysAndCertificateResponse, CreateKeysAndCertificateError>> CreateKeysAndCertificateAsResult(CreateKeysAndCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateKeysAndCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateKeysAndCertificateRequest` | `src/AmazonIotCore/Requests/KeysAndCertificate/CreateKeysAndCertificateRequest.cs` |
| `CreateKeysAndCertificateResponse` | `src/AmazonIotCore/Models/CreateKeysAndCertificateResponse.cs` |
| `CreateKeysAndCertificateError` | `src/AmazonIotCore/Errors/CreateKeysAndCertificateError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

