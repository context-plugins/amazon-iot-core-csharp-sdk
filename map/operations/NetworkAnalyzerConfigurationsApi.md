<!-- Generated file — do not edit; regenerated with the SDK. -->

# NetworkAnalyzerConfigurationsApi — operations

Accessor: `client.NetworkAnalyzerConfigurationsApi` · Source: `src/AmazonIotCore/Api/NetworkAnalyzerConfigurationsApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateNetworkAnalyzerConfiguration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateNetworkAnalyzerConfiguration(CreateNetworkAnalyzerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateNetworkAnalyzerConfigurationResponse`
- **Result**: `Task<ApiResult<CreateNetworkAnalyzerConfigurationResponse, CreateNetworkAnalyzerConfigurationError>> CreateNetworkAnalyzerConfigurationAsResult(CreateNetworkAnalyzerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateNetworkAnalyzerConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateNetworkAnalyzerConfigurationRequest` | `src/AmazonIotCore/Requests/NetworkAnalyzerConfigurationsApi/CreateNetworkAnalyzerConfigurationRequest.cs` |
| `NetworkAnalyzerConfigurationsRequest` | `src/AmazonIotCore/Models/NetworkAnalyzerConfigurationsRequest.cs` |
| `CreateNetworkAnalyzerConfigurationResponse` | `src/AmazonIotCore/Models/CreateNetworkAnalyzerConfigurationResponse.cs` |
| `CreateNetworkAnalyzerConfigurationError` | `src/AmazonIotCore/Errors/CreateNetworkAnalyzerConfigurationError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### DeleteNetworkAnalyzerConfiguration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteNetworkAnalyzerConfiguration(DeleteNetworkAnalyzerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfigurationName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteNetworkAnalyzerConfigurationError>> DeleteNetworkAnalyzerConfigurationAsResult(DeleteNetworkAnalyzerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteNetworkAnalyzerConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteNetworkAnalyzerConfigurationRequest` | `src/AmazonIotCore/Requests/NetworkAnalyzerConfigurationsApi/DeleteNetworkAnalyzerConfigurationRequest.cs` |
| `DeleteNetworkAnalyzerConfigurationError` | `src/AmazonIotCore/Errors/DeleteNetworkAnalyzerConfigurationError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### GetNetworkAnalyzerConfiguration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetNetworkAnalyzerConfiguration(GetNetworkAnalyzerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfigurationName`
- **Returns**: `GetNetworkAnalyzerConfigurationResponse`
- **Result**: `Task<ApiResult<GetNetworkAnalyzerConfigurationResponse, GetNetworkAnalyzerConfigurationError>> GetNetworkAnalyzerConfigurationAsResult(GetNetworkAnalyzerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetNetworkAnalyzerConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNetworkAnalyzerConfigurationRequest` | `src/AmazonIotCore/Requests/NetworkAnalyzerConfigurationsApi/GetNetworkAnalyzerConfigurationRequest.cs` |
| `GetNetworkAnalyzerConfigurationResponse` | `src/AmazonIotCore/Models/GetNetworkAnalyzerConfigurationResponse.cs` |
| `GetNetworkAnalyzerConfigurationError` | `src/AmazonIotCore/Errors/GetNetworkAnalyzerConfigurationError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### ListNetworkAnalyzerConfigurations

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListNetworkAnalyzerConfigurations(ListNetworkAnalyzerConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListNetworkAnalyzerConfigurationsResponse`
- **Result**: `Task<ApiResult<ListNetworkAnalyzerConfigurationsResponse, ListNetworkAnalyzerConfigurationsError>> ListNetworkAnalyzerConfigurationsAsResult(ListNetworkAnalyzerConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNetworkAnalyzerConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNetworkAnalyzerConfigurationsRequest` | `src/AmazonIotCore/Requests/NetworkAnalyzerConfigurationsApi/ListNetworkAnalyzerConfigurationsRequest.cs` |
| `ListNetworkAnalyzerConfigurationsResponse` | `src/AmazonIotCore/Models/ListNetworkAnalyzerConfigurationsResponse.cs` |
| `ListNetworkAnalyzerConfigurationsError` | `src/AmazonIotCore/Errors/ListNetworkAnalyzerConfigurationsError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### UpdateNetworkAnalyzerConfiguration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateNetworkAnalyzerConfiguration(UpdateNetworkAnalyzerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfigurationName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateNetworkAnalyzerConfigurationError>> UpdateNetworkAnalyzerConfigurationAsResult(UpdateNetworkAnalyzerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateNetworkAnalyzerConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateNetworkAnalyzerConfigurationRequest` | `src/AmazonIotCore/Requests/NetworkAnalyzerConfigurationsApi/UpdateNetworkAnalyzerConfigurationRequest.cs` |
| `NetworkAnalyzerConfigurationsRequestUpdateNetworkAnalyzerConfiguration` | `src/AmazonIotCore/Models/NetworkAnalyzerConfigurationsRequestUpdateNetworkAnalyzerConfiguration.cs` |
| `UpdateNetworkAnalyzerConfigurationError` | `src/AmazonIotCore/Errors/UpdateNetworkAnalyzerConfigurationError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

