<!-- Generated file — do not edit; regenerated with the SDK. -->

# PolicyPrincipals — operations

Accessor: `client.PolicyPrincipals` · Source: `src/AmazonIotCore/Api/PolicyPrincipals.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListPolicyPrincipals

- **Auth**: `options.Sigv4`
- **Signature**: `ListPolicyPrincipals(ListPolicyPrincipalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmznIotPolicy`
- **Query params (wire ← C#)**: `marker` ← `Marker`, `pageSize` ← `PageSize`, `isAscendingOrder` ← `IsAscendingOrder`
- **Returns**: `ListPolicyPrincipalsResponse`
- **Result**: `Task<ApiResult<ListPolicyPrincipalsResponse, ListPolicyPrincipalsError>> ListPolicyPrincipalsAsResult(ListPolicyPrincipalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPolicyPrincipalsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPolicyPrincipalsRequest` | `src/AmazonIotCore/Requests/PolicyPrincipals/ListPolicyPrincipalsRequest.cs` |
| `ListPolicyPrincipalsResponse` | `src/AmazonIotCore/Models/ListPolicyPrincipalsResponse.cs` |
| `ListPolicyPrincipalsError` | `src/AmazonIotCore/Errors/ListPolicyPrincipalsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

