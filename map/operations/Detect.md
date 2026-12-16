<!-- Generated file — do not edit; regenerated with the SDK. -->

# Detect — operations

Accessor: `client.Detect` · Source: `src/AmazonIotCore/Api/Detect.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelDetectMitigationActionsTask

- **Auth**: `options.Sigv4`
- **Signature**: `CancelDetectMitigationActionsTask(CancelDetectMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CancelDetectMitigationActionsTaskError>> CancelDetectMitigationActionsTaskAsResult(CancelDetectMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelDetectMitigationActionsTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelDetectMitigationActionsTaskRequest` | `src/AmazonIotCore/Requests/Detect/CancelDetectMitigationActionsTaskRequest.cs` |
| `CancelDetectMitigationActionsTaskError` | `src/AmazonIotCore/Errors/CancelDetectMitigationActionsTaskError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DescribeDetectMitigationActionsTask

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDetectMitigationActionsTask(DescribeDetectMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `DescribeDetectMitigationActionsTaskResponse`
- **Result**: `Task<ApiResult<DescribeDetectMitigationActionsTaskResponse, DescribeDetectMitigationActionsTaskError>> DescribeDetectMitigationActionsTaskAsResult(DescribeDetectMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDetectMitigationActionsTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDetectMitigationActionsTaskRequest` | `src/AmazonIotCore/Requests/Detect/DescribeDetectMitigationActionsTaskRequest.cs` |
| `DescribeDetectMitigationActionsTaskResponse` | `src/AmazonIotCore/Models/DescribeDetectMitigationActionsTaskResponse.cs` |
| `DescribeDetectMitigationActionsTaskError` | `src/AmazonIotCore/Errors/DescribeDetectMitigationActionsTaskError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListDetectMitigationActionsExecutions

- **Auth**: `options.Sigv4`
- **Signature**: `ListDetectMitigationActionsExecutions(ListDetectMitigationActionsExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `taskId` ← `TaskId`, `violationId` ← `ViolationId`, `thingName` ← `ThingName`, `startTime` ← `StartTime`, `endTime` ← `EndTime`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListDetectMitigationActionsExecutionsResponse`
- **Result**: `Task<ApiResult<ListDetectMitigationActionsExecutionsResponse, ListDetectMitigationActionsExecutionsError>> ListDetectMitigationActionsExecutionsAsResult(ListDetectMitigationActionsExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDetectMitigationActionsExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDetectMitigationActionsExecutionsRequest` | `src/AmazonIotCore/Requests/Detect/ListDetectMitigationActionsExecutionsRequest.cs` |
| `ListDetectMitigationActionsExecutionsResponse` | `src/AmazonIotCore/Models/ListDetectMitigationActionsExecutionsResponse.cs` |
| `ListDetectMitigationActionsExecutionsError` | `src/AmazonIotCore/Errors/ListDetectMitigationActionsExecutionsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListDetectMitigationActionsTasks

- **Auth**: `options.Sigv4`
- **Signature**: `ListDetectMitigationActionsTasks(ListDetectMitigationActionsTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `startTime` ← `StartTime`, `endTime` ← `EndTime`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListDetectMitigationActionsTasksResponse`
- **Result**: `Task<ApiResult<ListDetectMitigationActionsTasksResponse, ListDetectMitigationActionsTasksError>> ListDetectMitigationActionsTasksAsResult(ListDetectMitigationActionsTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDetectMitigationActionsTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDetectMitigationActionsTasksRequest` | `src/AmazonIotCore/Requests/Detect/ListDetectMitigationActionsTasksRequest.cs` |
| `ListDetectMitigationActionsTasksResponse` | `src/AmazonIotCore/Models/ListDetectMitigationActionsTasksResponse.cs` |
| `ListDetectMitigationActionsTasksError` | `src/AmazonIotCore/Errors/ListDetectMitigationActionsTasksError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### StartDetectMitigationActionsTask

- **Auth**: `options.Sigv4`
- **Signature**: `StartDetectMitigationActionsTask(StartDetectMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `StartDetectMitigationActionsTaskResponse`
- **Result**: `Task<ApiResult<StartDetectMitigationActionsTaskResponse, StartDetectMitigationActionsTaskError>> StartDetectMitigationActionsTaskAsResult(StartDetectMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartDetectMitigationActionsTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartDetectMitigationActionsTaskRequest` | `src/AmazonIotCore/Requests/Detect/StartDetectMitigationActionsTaskRequest.cs` |
| `DetectMitigationactionsTasksRequest` | `src/AmazonIotCore/Models/DetectMitigationactionsTasksRequest.cs` |
| `StartDetectMitigationActionsTaskResponse` | `src/AmazonIotCore/Models/StartDetectMitigationActionsTaskResponse.cs` |
| `StartDetectMitigationActionsTaskError` | `src/AmazonIotCore/Errors/StartDetectMitigationActionsTaskError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

