<!-- Generated file — do not edit; regenerated with the SDK. -->

# Suiteruns — operations

Accessor: `client.Suiteruns` · Source: `src/AmazonIotCore/Api/Suiteruns.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetSuiteRun

- **Server group**: `Quinary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetSuiteRun(GetSuiteRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SuiteDefinitionId`, `SuiteRunId`
- **Returns**: `GetSuiteRunResponse`
- **Result**: `Task<ApiResult<GetSuiteRunResponse, GetSuiteRunError>> GetSuiteRunAsResult(GetSuiteRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSuiteRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotdeviceadvisorValidationException([NotNullWhen(true)] out ApiIotdeviceadvisorValidationException? value)` [400] · `TryGetApiIotdeviceadvisorResourceNotFoundException([NotNullWhen(true)] out ApiIotdeviceadvisorResourceNotFoundException? value)` [404] · `TryGetApiIotdeviceadvisorInternalServerException([NotNullWhen(true)] out ApiIotdeviceadvisorInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSuiteRunRequest` | `src/AmazonIotCore/Requests/Suiteruns/GetSuiteRunRequest.cs` |
| `GetSuiteRunResponse` | `src/AmazonIotCore/Models/GetSuiteRunResponse.cs` |
| `GetSuiteRunError` | `src/AmazonIotCore/Errors/GetSuiteRunError.cs` |
| `ApiIotdeviceadvisorValidationException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorValidationException.cs` |
| `ApiIotdeviceadvisorResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorResourceNotFoundException.cs` |
| `ApiIotdeviceadvisorInternalServerException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorInternalServerException.cs` |

### ListSuiteRuns

- **Server group**: `Quinary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListSuiteRuns(ListSuiteRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `suiteDefinitionId` ← `SuiteDefinitionId`, `suiteDefinitionVersion` ← `SuiteDefinitionVersion`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListSuiteRunsResponse`
- **Result**: `Task<ApiResult<ListSuiteRunsResponse, ListSuiteRunsError>> ListSuiteRunsAsResult(ListSuiteRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSuiteRunsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotdeviceadvisorValidationException([NotNullWhen(true)] out ApiIotdeviceadvisorValidationException? value)` [400] · `TryGetApiIotdeviceadvisorInternalServerException([NotNullWhen(true)] out ApiIotdeviceadvisorInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSuiteRunsRequest` | `src/AmazonIotCore/Requests/Suiteruns/ListSuiteRunsRequest.cs` |
| `ListSuiteRunsResponse` | `src/AmazonIotCore/Models/ListSuiteRunsResponse.cs` |
| `ListSuiteRunsError` | `src/AmazonIotCore/Errors/ListSuiteRunsError.cs` |
| `ApiIotdeviceadvisorValidationException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorValidationException.cs` |
| `ApiIotdeviceadvisorInternalServerException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorInternalServerException.cs` |

### StartSuiteRun

- **Server group**: `Quinary`
- **Auth**: `options.Sigv4`
- **Signature**: `StartSuiteRun(StartSuiteRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SuiteDefinitionId`
- **Returns**: `StartSuiteRunResponse`
- **Result**: `Task<ApiResult<StartSuiteRunResponse, StartSuiteRunError>> StartSuiteRunAsResult(StartSuiteRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartSuiteRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotdeviceadvisorConflictException([NotNullWhen(true)] out ApiIotdeviceadvisorConflictException? value)` [400] · `TryGetApiIotdeviceadvisorInternalServerException([NotNullWhen(true)] out ApiIotdeviceadvisorInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartSuiteRunRequest` | `src/AmazonIotCore/Requests/Suiteruns/StartSuiteRunRequest.cs` |
| `SuiteDefinitionsSuiteRunsRequest` | `src/AmazonIotCore/Models/SuiteDefinitionsSuiteRunsRequest.cs` |
| `StartSuiteRunResponse` | `src/AmazonIotCore/Models/StartSuiteRunResponse.cs` |
| `StartSuiteRunError` | `src/AmazonIotCore/Errors/StartSuiteRunError.cs` |
| `ApiIotdeviceadvisorConflictException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorConflictException.cs` |
| `ApiIotdeviceadvisorInternalServerException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorInternalServerException.cs` |

