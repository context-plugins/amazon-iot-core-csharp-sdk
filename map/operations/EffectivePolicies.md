<!-- Generated file — do not edit; regenerated with the SDK. -->

# EffectivePolicies — operations

Accessor: `client.EffectivePolicies` · Source: `src/AmazonIotCore/Api/EffectivePolicies.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetEffectivePolicies

- **Auth**: `options.Sigv4`
- **Signature**: `GetEffectivePolicies(GetEffectivePoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `thingName` ← `ThingName`
- **Returns**: `GetEffectivePoliciesResponse`
- **Result**: `Task<ApiResult<GetEffectivePoliciesResponse, GetEffectivePoliciesError>> GetEffectivePoliciesAsResult(GetEffectivePoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEffectivePoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEffectivePoliciesRequest` | `src/AmazonIotCore/Requests/EffectivePolicies/GetEffectivePoliciesRequest.cs` |
| `EffectivePoliciesRequest` | `src/AmazonIotCore/Models/EffectivePoliciesRequest.cs` |
| `GetEffectivePoliciesResponse` | `src/AmazonIotCore/Models/GetEffectivePoliciesResponse.cs` |
| `GetEffectivePoliciesError` | `src/AmazonIotCore/Errors/GetEffectivePoliciesError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

