<!-- Generated file — do not edit; regenerated with the SDK. -->

# Suitedefinitions — operations

Accessor: `client.Suitedefinitions` · Source: `src/AmazonIotCore/Api/Suitedefinitions.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSuiteDefinition

- **Server group**: `Quinary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateSuiteDefinition(CreateSuiteDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateSuiteDefinitionResponse`
- **Result**: `Task<ApiResult<CreateSuiteDefinitionResponse, CreateSuiteDefinitionError>> CreateSuiteDefinitionAsResult(CreateSuiteDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSuiteDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotdeviceadvisorValidationException([NotNullWhen(true)] out ApiIotdeviceadvisorValidationException? value)` [400] · `TryGetApiIotdeviceadvisorInternalServerException([NotNullWhen(true)] out ApiIotdeviceadvisorInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSuiteDefinitionRequest` | `src/AmazonIotCore/Requests/Suitedefinitions/CreateSuiteDefinitionRequest.cs` |
| `SuiteDefinitionsRequest` | `src/AmazonIotCore/Models/SuiteDefinitionsRequest.cs` |
| `CreateSuiteDefinitionResponse` | `src/AmazonIotCore/Models/CreateSuiteDefinitionResponse.cs` |
| `CreateSuiteDefinitionError` | `src/AmazonIotCore/Errors/CreateSuiteDefinitionError.cs` |
| `ApiIotdeviceadvisorValidationException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorValidationException.cs` |
| `ApiIotdeviceadvisorInternalServerException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorInternalServerException.cs` |

### DeleteSuiteDefinition

- **Server group**: `Quinary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSuiteDefinition(DeleteSuiteDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SuiteDefinitionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteSuiteDefinitionError>> DeleteSuiteDefinitionAsResult(DeleteSuiteDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSuiteDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotdeviceadvisorValidationException([NotNullWhen(true)] out ApiIotdeviceadvisorValidationException? value)` [400] · `TryGetApiIotdeviceadvisorInternalServerException([NotNullWhen(true)] out ApiIotdeviceadvisorInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSuiteDefinitionRequest` | `src/AmazonIotCore/Requests/Suitedefinitions/DeleteSuiteDefinitionRequest.cs` |
| `DeleteSuiteDefinitionError` | `src/AmazonIotCore/Errors/DeleteSuiteDefinitionError.cs` |
| `ApiIotdeviceadvisorValidationException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorValidationException.cs` |
| `ApiIotdeviceadvisorInternalServerException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorInternalServerException.cs` |

### GetSuiteDefinition

- **Server group**: `Quinary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetSuiteDefinition(GetSuiteDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SuiteDefinitionId`
- **Query params (wire ← C#)**: `suiteDefinitionVersion` ← `SuiteDefinitionVersion`
- **Returns**: `GetSuiteDefinitionResponse`
- **Result**: `Task<ApiResult<GetSuiteDefinitionResponse, GetSuiteDefinitionError>> GetSuiteDefinitionAsResult(GetSuiteDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSuiteDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotdeviceadvisorValidationException([NotNullWhen(true)] out ApiIotdeviceadvisorValidationException? value)` [400] · `TryGetApiIotdeviceadvisorResourceNotFoundException([NotNullWhen(true)] out ApiIotdeviceadvisorResourceNotFoundException? value)` [404] · `TryGetApiIotdeviceadvisorInternalServerException([NotNullWhen(true)] out ApiIotdeviceadvisorInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSuiteDefinitionRequest` | `src/AmazonIotCore/Requests/Suitedefinitions/GetSuiteDefinitionRequest.cs` |
| `GetSuiteDefinitionResponse` | `src/AmazonIotCore/Models/GetSuiteDefinitionResponse.cs` |
| `GetSuiteDefinitionError` | `src/AmazonIotCore/Errors/GetSuiteDefinitionError.cs` |
| `ApiIotdeviceadvisorValidationException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorValidationException.cs` |
| `ApiIotdeviceadvisorResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorResourceNotFoundException.cs` |
| `ApiIotdeviceadvisorInternalServerException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorInternalServerException.cs` |

### ListSuiteDefinitions

- **Server group**: `Quinary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListSuiteDefinitions(ListSuiteDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListSuiteDefinitionsResponse`
- **Result**: `Task<ApiResult<ListSuiteDefinitionsResponse, ListSuiteDefinitionsError>> ListSuiteDefinitionsAsResult(ListSuiteDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSuiteDefinitionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotdeviceadvisorValidationException([NotNullWhen(true)] out ApiIotdeviceadvisorValidationException? value)` [400] · `TryGetApiIotdeviceadvisorInternalServerException([NotNullWhen(true)] out ApiIotdeviceadvisorInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSuiteDefinitionsRequest` | `src/AmazonIotCore/Requests/Suitedefinitions/ListSuiteDefinitionsRequest.cs` |
| `ListSuiteDefinitionsResponse` | `src/AmazonIotCore/Models/ListSuiteDefinitionsResponse.cs` |
| `ListSuiteDefinitionsError` | `src/AmazonIotCore/Errors/ListSuiteDefinitionsError.cs` |
| `ApiIotdeviceadvisorValidationException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorValidationException.cs` |
| `ApiIotdeviceadvisorInternalServerException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorInternalServerException.cs` |

### UpdateSuiteDefinition

- **Server group**: `Quinary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSuiteDefinition(UpdateSuiteDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SuiteDefinitionId`
- **Returns**: `UpdateSuiteDefinitionResponse`
- **Result**: `Task<ApiResult<UpdateSuiteDefinitionResponse, UpdateSuiteDefinitionError>> UpdateSuiteDefinitionAsResult(UpdateSuiteDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSuiteDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotdeviceadvisorValidationException([NotNullWhen(true)] out ApiIotdeviceadvisorValidationException? value)` [400] · `TryGetApiIotdeviceadvisorInternalServerException([NotNullWhen(true)] out ApiIotdeviceadvisorInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSuiteDefinitionRequest` | `src/AmazonIotCore/Requests/Suitedefinitions/UpdateSuiteDefinitionRequest.cs` |
| `SuiteDefinitionsRequestUpdateSuiteDefinition` | `src/AmazonIotCore/Models/SuiteDefinitionsRequestUpdateSuiteDefinition.cs` |
| `UpdateSuiteDefinitionResponse` | `src/AmazonIotCore/Models/UpdateSuiteDefinitionResponse.cs` |
| `UpdateSuiteDefinitionError` | `src/AmazonIotCore/Errors/UpdateSuiteDefinitionError.cs` |
| `ApiIotdeviceadvisorValidationException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorValidationException.cs` |
| `ApiIotdeviceadvisorInternalServerException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorInternalServerException.cs` |

