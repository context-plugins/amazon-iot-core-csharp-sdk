<!-- Generated file — do not edit; regenerated with the SDK. -->

# Commands — operations

Accessor: `client.Commands` · Source: `src/AmazonIotCore/Api/Commands.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCommand

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCommand(CreateCommandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CommandId`
- **Returns**: `CreateCommandResponse`
- **Result**: `Task<ApiResult<CreateCommandResponse, CreateCommandError>> CreateCommandAsResult(CreateCommandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCommandError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCommandRequest` | `src/AmazonIotCore/Requests/Commands/CreateCommandRequest.cs` |
| `CommandsRequest` | `src/AmazonIotCore/Models/CommandsRequest.cs` |
| `CreateCommandResponse` | `src/AmazonIotCore/Models/CreateCommandResponse.cs` |
| `CreateCommandError` | `src/AmazonIotCore/Errors/CreateCommandError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonIotCore/Models/ServiceQuotaExceededException.cs` |
| `ConflictException` | `src/AmazonIotCore/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### DeleteCommand

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCommand(DeleteCommandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CommandId`
- **Returns**: `DeleteCommandResponse`
- **Result**: `Task<ApiResult<DeleteCommandResponse, DeleteCommandError>> DeleteCommandAsResult(DeleteCommandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCommandError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCommandRequest` | `src/AmazonIotCore/Requests/Commands/DeleteCommandRequest.cs` |
| `DeleteCommandResponse` | `src/AmazonIotCore/Models/DeleteCommandResponse.cs` |
| `DeleteCommandError` | `src/AmazonIotCore/Errors/DeleteCommandError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `ConflictException` | `src/AmazonIotCore/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### GetCommand

- **Auth**: `options.Sigv4`
- **Signature**: `GetCommand(GetCommandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CommandId`
- **Returns**: `GetCommandResponse`
- **Result**: `Task<ApiResult<GetCommandResponse, GetCommandError>> GetCommandAsResult(GetCommandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCommandError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCommandRequest` | `src/AmazonIotCore/Requests/Commands/GetCommandRequest.cs` |
| `GetCommandResponse` | `src/AmazonIotCore/Models/GetCommandResponse.cs` |
| `GetCommandError` | `src/AmazonIotCore/Errors/GetCommandError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### ListCommands

- **Auth**: `options.Sigv4`
- **Signature**: `ListCommands(ListCommandsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `namespace` ← `Namespace`, `commandParameterName` ← `CommandParameterName`, `sortOrder` ← `SortOrder`
- **Returns**: `ListCommandsResponse`
- **Result**: `Task<ApiResult<ListCommandsResponse, ListCommandsError>> ListCommandsAsResult(ListCommandsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCommandsError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCommandsRequest` | `src/AmazonIotCore/Requests/Commands/ListCommandsRequest.cs` |
| `NamespaceListCommands` | `src/AmazonIotCore/Models/Enums/NamespaceListCommands.cs` |
| `SortOrderAwsIoTCommandsApi` | `src/AmazonIotCore/Models/Enums/SortOrderAwsIoTCommandsApi.cs` |
| `ListCommandsResponse` | `src/AmazonIotCore/Models/ListCommandsResponse.cs` |
| `ListCommandsError` | `src/AmazonIotCore/Errors/ListCommandsError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### UpdateCommand

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCommand(UpdateCommandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CommandId`
- **Returns**: `UpdateCommandResponse`
- **Result**: `Task<ApiResult<UpdateCommandResponse, UpdateCommandError>> UpdateCommandAsResult(UpdateCommandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCommandError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCommandRequest` | `src/AmazonIotCore/Requests/Commands/UpdateCommandRequest.cs` |
| `CommandsRequestUpdateCommand` | `src/AmazonIotCore/Models/CommandsRequestUpdateCommand.cs` |
| `UpdateCommandResponse` | `src/AmazonIotCore/Models/UpdateCommandResponse.cs` |
| `UpdateCommandError` | `src/AmazonIotCore/Errors/UpdateCommandError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIotCore/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

