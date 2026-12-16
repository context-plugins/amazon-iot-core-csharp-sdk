<!-- Generated file — do not edit; regenerated with the SDK. -->

# ViolationEvents — operations

Accessor: `client.ViolationEvents` · Source: `src/AmazonIotCore/Api/ViolationEvents.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListViolationEvents

- **Auth**: `options.Sigv4`
- **Signature**: `ListViolationEvents(ListViolationEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `startTime` ← `StartTime`, `endTime` ← `EndTime`, `thingName` ← `ThingName`, `securityProfileName` ← `SecurityProfileName`, `behaviorCriteriaType` ← `BehaviorCriteriaType`, `listSuppressedAlerts` ← `ListSuppressedAlerts`, `verificationState` ← `VerificationState`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListViolationEventsResponse`
- **Result**: `Task<ApiResult<ListViolationEventsResponse, ListViolationEventsError>> ListViolationEventsAsResult(ListViolationEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListViolationEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListViolationEventsRequest` | `src/AmazonIotCore/Requests/ViolationEvents/ListViolationEventsRequest.cs` |
| `BehaviorCriteriaType` | `src/AmazonIotCore/Models/Enums/BehaviorCriteriaType.cs` |
| `VerificationStateListViolationEvents` | `src/AmazonIotCore/Models/Enums/VerificationStateListViolationEvents.cs` |
| `ListViolationEventsResponse` | `src/AmazonIotCore/Models/ListViolationEventsResponse.cs` |
| `ListViolationEventsError` | `src/AmazonIotCore/Errors/ListViolationEventsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

