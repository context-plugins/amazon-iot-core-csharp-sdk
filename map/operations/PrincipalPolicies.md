<!-- Generated file — do not edit; regenerated with the SDK. -->

# PrincipalPolicies — operations

Accessor: `client.PrincipalPolicies` · Source: `src/AmazonIotCore/Api/PrincipalPolicies.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachPrincipalPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `AttachPrincipalPolicy(AttachPrincipalPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`, `XAmznIotPrincipal`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, AttachPrincipalPolicyError>> AttachPrincipalPolicyAsResult(AttachPrincipalPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AttachPrincipalPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachPrincipalPolicyRequest` | `src/AmazonIotCore/Requests/PrincipalPolicies/AttachPrincipalPolicyRequest.cs` |
| `AttachPrincipalPolicyError` | `src/AmazonIotCore/Errors/AttachPrincipalPolicyError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DetachPrincipalPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DetachPrincipalPolicy(DetachPrincipalPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`, `XAmznIotPrincipal`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DetachPrincipalPolicyError>> DetachPrincipalPolicyAsResult(DetachPrincipalPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DetachPrincipalPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachPrincipalPolicyRequest` | `src/AmazonIotCore/Requests/PrincipalPolicies/DetachPrincipalPolicyRequest.cs` |
| `DetachPrincipalPolicyError` | `src/AmazonIotCore/Errors/DetachPrincipalPolicyError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListPrincipalPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListPrincipalPolicies(ListPrincipalPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmznIotPrincipal`
- **Query params (wire ← C#)**: `marker` ← `Marker`, `pageSize` ← `PageSize`, `isAscendingOrder` ← `IsAscendingOrder`
- **Returns**: `ListPrincipalPoliciesResponse`
- **Result**: `Task<ApiResult<ListPrincipalPoliciesResponse, ListPrincipalPoliciesError>> ListPrincipalPoliciesAsResult(ListPrincipalPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPrincipalPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPrincipalPoliciesRequest` | `src/AmazonIotCore/Requests/PrincipalPolicies/ListPrincipalPoliciesRequest.cs` |
| `ListPrincipalPoliciesResponse` | `src/AmazonIotCore/Models/ListPrincipalPoliciesResponse.cs` |
| `ListPrincipalPoliciesError` | `src/AmazonIotCore/Errors/ListPrincipalPoliciesError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

