<!-- Generated file — do not edit; regenerated with the SDK. -->

# CommandExecutions — operations

Accessor: `client.CommandExecutions` · Source: `src/AmazonIotCore/Api/CommandExecutions.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteCommandExecution

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCommandExecution(DeleteCommandExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ExecutionId`, `TargetArn`
- **Query params (wire ← C#)**: `targetArn` ← `TargetArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteCommandExecutionError>> DeleteCommandExecutionAsResult(DeleteCommandExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCommandExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCommandExecutionRequest` | `src/AmazonIotCore/Requests/CommandExecutions/DeleteCommandExecutionRequest.cs` |
| `DeleteCommandExecutionError` | `src/AmazonIotCore/Errors/DeleteCommandExecutionError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `ConflictException` | `src/AmazonIotCore/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### GetCommandExecution

- **Auth**: `options.Sigv4`
- **Signature**: `GetCommandExecution(GetCommandExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ExecutionId`, `TargetArn`
- **Query params (wire ← C#)**: `targetArn` ← `TargetArn`, `includeResult` ← `IncludeResult`
- **Returns**: `GetCommandExecutionResponse`
- **Result**: `Task<ApiResult<GetCommandExecutionResponse, GetCommandExecutionError>> GetCommandExecutionAsResult(GetCommandExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCommandExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCommandExecutionRequest` | `src/AmazonIotCore/Requests/CommandExecutions/GetCommandExecutionRequest.cs` |
| `GetCommandExecutionResponse` | `src/AmazonIotCore/Models/GetCommandExecutionResponse.cs` |
| `GetCommandExecutionError` | `src/AmazonIotCore/Errors/GetCommandExecutionError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### ListCommandExecutions

- **Auth**: `options.Sigv4`
- **Signature**: `ListCommandExecutions(ListCommandExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListCommandExecutionsResponse`
- **Result**: `Task<ApiResult<ListCommandExecutionsResponse, ListCommandExecutionsError>> ListCommandExecutionsAsResult(ListCommandExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCommandExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCommandExecutionsRequest` | `src/AmazonIotCore/Requests/CommandExecutions/ListCommandExecutionsRequest.cs` |
| `CommandExecutionsRequest` | `src/AmazonIotCore/Models/CommandExecutionsRequest.cs` |
| `ListCommandExecutionsResponse` | `src/AmazonIotCore/Models/ListCommandExecutionsResponse.cs` |
| `ListCommandExecutionsError` | `src/AmazonIotCore/Errors/ListCommandExecutionsError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

