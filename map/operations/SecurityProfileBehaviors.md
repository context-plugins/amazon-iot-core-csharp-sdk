<!-- Generated file — do not edit; regenerated with the SDK. -->

# SecurityProfileBehaviors — operations

Accessor: `client.SecurityProfileBehaviors` · Source: `src/AmazonIotCore/Api/SecurityProfileBehaviors.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ValidateSecurityProfileBehaviors

- **Auth**: `options.Sigv4`
- **Signature**: `ValidateSecurityProfileBehaviors(ValidateSecurityProfileBehaviorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ValidateSecurityProfileBehaviorsResponse`
- **Result**: `Task<ApiResult<ValidateSecurityProfileBehaviorsResponse, ValidateSecurityProfileBehaviorsError>> ValidateSecurityProfileBehaviorsAsResult(ValidateSecurityProfileBehaviorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ValidateSecurityProfileBehaviorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ValidateSecurityProfileBehaviorsRequest` | `src/AmazonIotCore/Requests/SecurityProfileBehaviors/ValidateSecurityProfileBehaviorsRequest.cs` |
| `SecurityProfileBehaviorsValidateRequest` | `src/AmazonIotCore/Models/SecurityProfileBehaviorsValidateRequest.cs` |
| `ValidateSecurityProfileBehaviorsResponse` | `src/AmazonIotCore/Models/ValidateSecurityProfileBehaviorsResponse.cs` |
| `ValidateSecurityProfileBehaviorsError` | `src/AmazonIotCore/Errors/ValidateSecurityProfileBehaviorsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

