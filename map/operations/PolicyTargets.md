<!-- Generated file — do not edit; regenerated with the SDK. -->

# PolicyTargets — operations

Accessor: `client.PolicyTargets` · Source: `src/AmazonIotCore/Api/PolicyTargets.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTargetsForPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `ListTargetsForPolicy(ListTargetsForPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`
- **Query params (wire ← C#)**: `marker` ← `Marker`, `pageSize` ← `PageSize`
- **Returns**: `ListTargetsForPolicyResponse`
- **Result**: `Task<ApiResult<ListTargetsForPolicyResponse, ListTargetsForPolicyError>> ListTargetsForPolicyAsResult(ListTargetsForPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTargetsForPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTargetsForPolicyRequest` | `src/AmazonIotCore/Requests/PolicyTargets/ListTargetsForPolicyRequest.cs` |
| `ListTargetsForPolicyResponse` | `src/AmazonIotCore/Models/ListTargetsForPolicyResponse.cs` |
| `ListTargetsForPolicyError` | `src/AmazonIotCore/Errors/ListTargetsForPolicyError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

