<!-- Generated file — do not edit; regenerated with the SDK. -->

# WirelessGatewayTaskDefinitions — operations

Accessor: `client.WirelessGatewayTaskDefinitions` · Source: `src/AmazonIotCore/Api/WirelessGatewayTaskDefinitions.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWirelessGatewayTaskDefinition

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateWirelessGatewayTaskDefinition(CreateWirelessGatewayTaskDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateWirelessGatewayTaskDefinitionResponse`
- **Result**: `Task<ApiResult<CreateWirelessGatewayTaskDefinitionResponse, CreateWirelessGatewayTaskDefinitionError>> CreateWirelessGatewayTaskDefinitionAsResult(CreateWirelessGatewayTaskDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateWirelessGatewayTaskDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWirelessGatewayTaskDefinitionRequest` | `src/AmazonIotCore/Requests/WirelessGatewayTaskDefinitions/CreateWirelessGatewayTaskDefinitionRequest.cs` |
| `WirelessGatewayTaskDefinitionsRequest` | `src/AmazonIotCore/Models/WirelessGatewayTaskDefinitionsRequest.cs` |
| `CreateWirelessGatewayTaskDefinitionResponse` | `src/AmazonIotCore/Models/CreateWirelessGatewayTaskDefinitionResponse.cs` |
| `CreateWirelessGatewayTaskDefinitionError` | `src/AmazonIotCore/Errors/CreateWirelessGatewayTaskDefinitionError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### DeleteWirelessGatewayTaskDefinition

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteWirelessGatewayTaskDefinition(DeleteWirelessGatewayTaskDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteWirelessGatewayTaskDefinitionError>> DeleteWirelessGatewayTaskDefinitionAsResult(DeleteWirelessGatewayTaskDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteWirelessGatewayTaskDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWirelessGatewayTaskDefinitionRequest` | `src/AmazonIotCore/Requests/WirelessGatewayTaskDefinitions/DeleteWirelessGatewayTaskDefinitionRequest.cs` |
| `DeleteWirelessGatewayTaskDefinitionError` | `src/AmazonIotCore/Errors/DeleteWirelessGatewayTaskDefinitionError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### GetWirelessGatewayTaskDefinition

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetWirelessGatewayTaskDefinition(GetWirelessGatewayTaskDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GetWirelessGatewayTaskDefinitionResponse`
- **Result**: `Task<ApiResult<GetWirelessGatewayTaskDefinitionResponse, GetWirelessGatewayTaskDefinitionError>> GetWirelessGatewayTaskDefinitionAsResult(GetWirelessGatewayTaskDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWirelessGatewayTaskDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWirelessGatewayTaskDefinitionRequest` | `src/AmazonIotCore/Requests/WirelessGatewayTaskDefinitions/GetWirelessGatewayTaskDefinitionRequest.cs` |
| `GetWirelessGatewayTaskDefinitionResponse` | `src/AmazonIotCore/Models/GetWirelessGatewayTaskDefinitionResponse.cs` |
| `GetWirelessGatewayTaskDefinitionError` | `src/AmazonIotCore/Errors/GetWirelessGatewayTaskDefinitionError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### ListWirelessGatewayTaskDefinitions

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListWirelessGatewayTaskDefinitions(ListWirelessGatewayTaskDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `taskDefinitionType` ← `TaskDefinitionType`
- **Returns**: `ListWirelessGatewayTaskDefinitionsResponse`
- **Result**: `Task<ApiResult<ListWirelessGatewayTaskDefinitionsResponse, ListWirelessGatewayTaskDefinitionsError>> ListWirelessGatewayTaskDefinitionsAsResult(ListWirelessGatewayTaskDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWirelessGatewayTaskDefinitionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWirelessGatewayTaskDefinitionsRequest` | `src/AmazonIotCore/Requests/WirelessGatewayTaskDefinitions/ListWirelessGatewayTaskDefinitionsRequest.cs` |
| `TaskDefinitionType` | `src/AmazonIotCore/Models/Enums/TaskDefinitionType.cs` |
| `ListWirelessGatewayTaskDefinitionsResponse` | `src/AmazonIotCore/Models/ListWirelessGatewayTaskDefinitionsResponse.cs` |
| `ListWirelessGatewayTaskDefinitionsError` | `src/AmazonIotCore/Errors/ListWirelessGatewayTaskDefinitionsError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

