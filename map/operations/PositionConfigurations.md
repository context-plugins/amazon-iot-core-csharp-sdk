<!-- Generated file — do not edit; regenerated with the SDK. -->

# PositionConfigurations — operations

Accessor: `client.PositionConfigurations` · Source: `src/AmazonIotCore/Api/PositionConfigurations.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetPositionConfiguration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPositionConfiguration(GetPositionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceIdentifier`, `ResourceType`
- **Query params (wire ← C#)**: `resourceType` ← `ResourceType`
- **Returns**: `GetPositionConfigurationResponse`
- **Result**: `Task<ApiResult<GetPositionConfigurationResponse, GetPositionConfigurationError>> GetPositionConfigurationAsResult(GetPositionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPositionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPositionConfigurationRequest` | `src/AmazonIotCore/Requests/PositionConfigurations/GetPositionConfigurationRequest.cs` |
| `ResourceTypeVariantUnjwsy` | `src/AmazonIotCore/Models/Enums/ResourceTypeVariantUnjwsy.cs` |
| `GetPositionConfigurationResponse` | `src/AmazonIotCore/Models/GetPositionConfigurationResponse.cs` |
| `GetPositionConfigurationError` | `src/AmazonIotCore/Errors/GetPositionConfigurationError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### ListPositionConfigurations

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPositionConfigurations(ListPositionConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `resourceType` ← `ResourceType`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListPositionConfigurationsResponse`
- **Result**: `Task<ApiResult<ListPositionConfigurationsResponse, ListPositionConfigurationsError>> ListPositionConfigurationsAsResult(ListPositionConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPositionConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPositionConfigurationsRequest` | `src/AmazonIotCore/Requests/PositionConfigurations/ListPositionConfigurationsRequest.cs` |
| `ResourceTypeVariantUnjwsy` | `src/AmazonIotCore/Models/Enums/ResourceTypeVariantUnjwsy.cs` |
| `ListPositionConfigurationsResponse` | `src/AmazonIotCore/Models/ListPositionConfigurationsResponse.cs` |
| `ListPositionConfigurationsError` | `src/AmazonIotCore/Errors/ListPositionConfigurationsError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### PutPositionConfiguration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `PutPositionConfiguration(PutPositionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceIdentifier`, `ResourceType`
- **Query params (wire ← C#)**: `resourceType` ← `ResourceType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, PutPositionConfigurationError>> PutPositionConfigurationAsResult(PutPositionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutPositionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutPositionConfigurationRequest` | `src/AmazonIotCore/Requests/PositionConfigurations/PutPositionConfigurationRequest.cs` |
| `ResourceTypeVariantUnjwsy` | `src/AmazonIotCore/Models/Enums/ResourceTypeVariantUnjwsy.cs` |
| `PositionConfigurationsRequest` | `src/AmazonIotCore/Models/PositionConfigurationsRequest.cs` |
| `PutPositionConfigurationError` | `src/AmazonIotCore/Errors/PutPositionConfigurationError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

