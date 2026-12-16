<!-- Generated file — do not edit; regenerated with the SDK. -->

# BehaviorModelTraining — operations

Accessor: `client.BehaviorModelTraining` · Source: `src/AmazonIotCore/Api/BehaviorModelTraining.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetBehaviorModelTrainingSummaries

- **Auth**: `options.Sigv4`
- **Signature**: `GetBehaviorModelTrainingSummaries(GetBehaviorModelTrainingSummariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `securityProfileName` ← `SecurityProfileName`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetBehaviorModelTrainingSummariesResponse`
- **Result**: `Task<ApiResult<GetBehaviorModelTrainingSummariesResponse, GetBehaviorModelTrainingSummariesError>> GetBehaviorModelTrainingSummariesAsResult(GetBehaviorModelTrainingSummariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBehaviorModelTrainingSummariesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBehaviorModelTrainingSummariesRequest` | `src/AmazonIotCore/Requests/BehaviorModelTraining/GetBehaviorModelTrainingSummariesRequest.cs` |
| `GetBehaviorModelTrainingSummariesResponse` | `src/AmazonIotCore/Models/GetBehaviorModelTrainingSummariesResponse.cs` |
| `GetBehaviorModelTrainingSummariesError` | `src/AmazonIotCore/Errors/GetBehaviorModelTrainingSummariesError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

