<!-- Generated file — do not edit; regenerated with the SDK. -->

# ActiveViolations — operations

Accessor: `client.ActiveViolations` · Source: `src/AmazonIotCore/Api/ActiveViolations.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListActiveViolations

- **Auth**: `options.Sigv4`
- **Signature**: `ListActiveViolations(ListActiveViolationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `thingName` ← `ThingName`, `securityProfileName` ← `SecurityProfileName`, `behaviorCriteriaType` ← `BehaviorCriteriaType`, `listSuppressedAlerts` ← `ListSuppressedAlerts`, `verificationState` ← `VerificationState`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListActiveViolationsResponse`
- **Result**: `Task<ApiResult<ListActiveViolationsResponse, ListActiveViolationsError>> ListActiveViolationsAsResult(ListActiveViolationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListActiveViolationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListActiveViolationsRequest` | `src/AmazonIotCore/Requests/ActiveViolations/ListActiveViolationsRequest.cs` |
| `BehaviorCriteriaType` | `src/AmazonIotCore/Models/Enums/BehaviorCriteriaType.cs` |
| `VerificationStateListActiveViolations` | `src/AmazonIotCore/Models/Enums/VerificationStateListActiveViolations.cs` |
| `ListActiveViolationsResponse` | `src/AmazonIotCore/Models/ListActiveViolationsResponse.cs` |
| `ListActiveViolationsError` | `src/AmazonIotCore/Errors/ListActiveViolationsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

