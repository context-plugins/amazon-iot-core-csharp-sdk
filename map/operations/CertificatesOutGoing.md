<!-- Generated file — do not edit; regenerated with the SDK. -->

# CertificatesOutGoing — operations

Accessor: `client.CertificatesOutGoing` · Source: `src/AmazonIotCore/Api/CertificatesOutGoing.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListOutgoingCertificates

- **Auth**: `options.Sigv4`
- **Signature**: `ListOutgoingCertificates(ListOutgoingCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `pageSize` ← `PageSize`, `marker` ← `Marker`, `isAscendingOrder` ← `IsAscendingOrder`
- **Returns**: `ListOutgoingCertificatesResponse`
- **Result**: `Task<ApiResult<ListOutgoingCertificatesResponse, ListOutgoingCertificatesError>> ListOutgoingCertificatesAsResult(ListOutgoingCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListOutgoingCertificatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOutgoingCertificatesRequest` | `src/AmazonIotCore/Requests/CertificatesOutGoing/ListOutgoingCertificatesRequest.cs` |
| `ListOutgoingCertificatesResponse` | `src/AmazonIotCore/Models/ListOutgoingCertificatesResponse.cs` |
| `ListOutgoingCertificatesError` | `src/AmazonIotCore/Errors/ListOutgoingCertificatesError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

