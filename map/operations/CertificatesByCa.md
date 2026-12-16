<!-- Generated file — do not edit; regenerated with the SDK. -->

# CertificatesByCa — operations

Accessor: `client.CertificatesByCa` · Source: `src/AmazonIotCore/Api/CertificatesByCa.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListCertificatesByCa

- **Auth**: `options.Sigv4`
- **Signature**: `ListCertificatesByCa(ListCertificatesByCaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CaCertificateId`
- **Query params (wire ← C#)**: `pageSize` ← `PageSize`, `marker` ← `Marker`, `isAscendingOrder` ← `IsAscendingOrder`
- **Returns**: `ListCertificatesByCaResponse`
- **Result**: `Task<ApiResult<ListCertificatesByCaResponse, ListCertificatesByCaError>> ListCertificatesByCaAsResult(ListCertificatesByCaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCertificatesByCaError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCertificatesByCaRequest` | `src/AmazonIotCore/Requests/CertificatesByCa/ListCertificatesByCaRequest.cs` |
| `ListCertificatesByCaResponse` | `src/AmazonIotCore/Models/ListCertificatesByCaResponse.cs` |
| `ListCertificatesByCaError` | `src/AmazonIotCore/Errors/ListCertificatesByCaError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

