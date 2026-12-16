<!-- Generated file — do not edit; regenerated with the SDK. -->

# AttachedPolicies — operations

Accessor: `client.AttachedPolicies` · Source: `src/AmazonIotCore/Api/AttachedPolicies.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListAttachedPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListAttachedPolicies(ListAttachedPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Target`
- **Query params (wire ← C#)**: `recursive` ← `Recursive`, `marker` ← `Marker`, `pageSize` ← `PageSize`
- **Returns**: `ListAttachedPoliciesResponse`
- **Result**: `Task<ApiResult<ListAttachedPoliciesResponse, ListAttachedPoliciesError>> ListAttachedPoliciesAsResult(ListAttachedPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAttachedPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAttachedPoliciesRequest` | `src/AmazonIotCore/Requests/AttachedPolicies/ListAttachedPoliciesRequest.cs` |
| `ListAttachedPoliciesResponse` | `src/AmazonIotCore/Models/ListAttachedPoliciesResponse.cs` |
| `ListAttachedPoliciesError` | `src/AmazonIotCore/Errors/ListAttachedPoliciesError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

