<!-- Generated file — do not edit; regenerated with the SDK. -->

# Authorizers — operations

Accessor: `client.Authorizers` · Source: `src/AmazonIotCore/Api/Authorizers.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListAuthorizers2

- **Auth**: `options.Sigv4`
- **Signature**: `ListAuthorizers2(ListAuthorizers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `pageSize` ← `PageSize`, `marker` ← `Marker`, `isAscendingOrder` ← `IsAscendingOrder`, `status` ← `Status`
- **Returns**: `ListAuthorizersResponse`
- **Result**: `Task<ApiResult<ListAuthorizersResponse, ListAuthorizers2Error>> ListAuthorizers2AsResult(ListAuthorizers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAuthorizers2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAuthorizers2Request` | `src/AmazonIotCore/Requests/Authorizers/ListAuthorizers2Request.cs` |
| `StatusListAuthorizers` | `src/AmazonIotCore/Models/Enums/StatusListAuthorizers.cs` |
| `ListAuthorizersResponse` | `src/AmazonIotCore/Models/ListAuthorizersResponse.cs` |
| `ListAuthorizers2Error` | `src/AmazonIotCore/Errors/ListAuthorizers2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

