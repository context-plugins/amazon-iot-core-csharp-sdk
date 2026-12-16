<!-- Generated file — do not edit; regenerated with the SDK. -->

# ThingRegistrationTasks — operations

Accessor: `client.ThingRegistrationTasks` · Source: `src/AmazonIotCore/Api/ThingRegistrationTasks.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeThingRegistrationTask

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeThingRegistrationTask(DescribeThingRegistrationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `DescribeThingRegistrationTaskResponse`
- **Result**: `Task<ApiResult<DescribeThingRegistrationTaskResponse, DescribeThingRegistrationTaskError>> DescribeThingRegistrationTaskAsResult(DescribeThingRegistrationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeThingRegistrationTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeThingRegistrationTaskRequest` | `src/AmazonIotCore/Requests/ThingRegistrationTasks/DescribeThingRegistrationTaskRequest.cs` |
| `DescribeThingRegistrationTaskResponse` | `src/AmazonIotCore/Models/DescribeThingRegistrationTaskResponse.cs` |
| `DescribeThingRegistrationTaskError` | `src/AmazonIotCore/Errors/DescribeThingRegistrationTaskError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListThingRegistrationTaskReports

- **Auth**: `options.Sigv4`
- **Signature**: `ListThingRegistrationTaskReports(ListThingRegistrationTaskReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`, `ReportType`
- **Query params (wire ← C#)**: `reportType` ← `ReportType`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListThingRegistrationTaskReportsResponse`
- **Result**: `Task<ApiResult<ListThingRegistrationTaskReportsResponse, ListThingRegistrationTaskReportsError>> ListThingRegistrationTaskReportsAsResult(ListThingRegistrationTaskReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListThingRegistrationTaskReportsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingRegistrationTaskReportsRequest` | `src/AmazonIotCore/Requests/ThingRegistrationTasks/ListThingRegistrationTaskReportsRequest.cs` |
| `ReportTypeListThingRegistrationTaskReports` | `src/AmazonIotCore/Models/Enums/ReportTypeListThingRegistrationTaskReports.cs` |
| `ListThingRegistrationTaskReportsResponse` | `src/AmazonIotCore/Models/ListThingRegistrationTaskReportsResponse.cs` |
| `ListThingRegistrationTaskReportsError` | `src/AmazonIotCore/Errors/ListThingRegistrationTaskReportsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListThingRegistrationTasks

- **Auth**: `options.Sigv4`
- **Signature**: `ListThingRegistrationTasks(ListThingRegistrationTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `status` ← `Status`
- **Returns**: `ListThingRegistrationTasksResponse`
- **Result**: `Task<ApiResult<ListThingRegistrationTasksResponse, ListThingRegistrationTasksError>> ListThingRegistrationTasksAsResult(ListThingRegistrationTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListThingRegistrationTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingRegistrationTasksRequest` | `src/AmazonIotCore/Requests/ThingRegistrationTasks/ListThingRegistrationTasksRequest.cs` |
| `StatusListThingRegistrationTasks` | `src/AmazonIotCore/Models/Enums/StatusListThingRegistrationTasks.cs` |
| `ListThingRegistrationTasksResponse` | `src/AmazonIotCore/Models/ListThingRegistrationTasksResponse.cs` |
| `ListThingRegistrationTasksError` | `src/AmazonIotCore/Errors/ListThingRegistrationTasksError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### StartThingRegistrationTask

- **Auth**: `options.Sigv4`
- **Signature**: `StartThingRegistrationTask(StartThingRegistrationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartThingRegistrationTaskResponse`
- **Result**: `Task<ApiResult<StartThingRegistrationTaskResponse, StartThingRegistrationTaskError>> StartThingRegistrationTaskAsResult(StartThingRegistrationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartThingRegistrationTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartThingRegistrationTaskRequest` | `src/AmazonIotCore/Requests/ThingRegistrationTasks/StartThingRegistrationTaskRequest.cs` |
| `ThingRegistrationTasksRequest` | `src/AmazonIotCore/Models/ThingRegistrationTasksRequest.cs` |
| `StartThingRegistrationTaskResponse` | `src/AmazonIotCore/Models/StartThingRegistrationTaskResponse.cs` |
| `StartThingRegistrationTaskError` | `src/AmazonIotCore/Errors/StartThingRegistrationTaskError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### StopThingRegistrationTask

- **Auth**: `options.Sigv4`
- **Signature**: `StopThingRegistrationTask(StopThingRegistrationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopThingRegistrationTaskError>> StopThingRegistrationTaskAsResult(StopThingRegistrationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopThingRegistrationTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopThingRegistrationTaskRequest` | `src/AmazonIotCore/Requests/ThingRegistrationTasks/StopThingRegistrationTaskRequest.cs` |
| `StopThingRegistrationTaskError` | `src/AmazonIotCore/Errors/StopThingRegistrationTaskError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

