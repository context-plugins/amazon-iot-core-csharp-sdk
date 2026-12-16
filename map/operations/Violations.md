<!-- Generated file — do not edit; regenerated with the SDK. -->

# Violations — operations

Accessor: `client.Violations` · Source: `src/AmazonIotCore/Api/Violations.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### PutVerificationStateOnViolation

- **Auth**: `options.Sigv4`
- **Signature**: `PutVerificationStateOnViolation(PutVerificationStateOnViolationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ViolationId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, PutVerificationStateOnViolationError>> PutVerificationStateOnViolationAsResult(PutVerificationStateOnViolationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutVerificationStateOnViolationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutVerificationStateOnViolationRequest` | `src/AmazonIotCore/Requests/Violations/PutVerificationStateOnViolationRequest.cs` |
| `ViolationsVerificationStateRequest` | `src/AmazonIotCore/Models/ViolationsVerificationStateRequest.cs` |
| `PutVerificationStateOnViolationError` | `src/AmazonIotCore/Errors/PutVerificationStateOnViolationError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

