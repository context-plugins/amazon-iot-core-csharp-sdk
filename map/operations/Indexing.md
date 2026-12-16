<!-- Generated file — do not edit; regenerated with the SDK. -->

# Indexing — operations

Accessor: `client.Indexing` · Source: `src/AmazonIotCore/Api/Indexing.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetIndexingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetIndexingConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetIndexingConfigurationResponse`
- **Result**: `Task<ApiResult<GetIndexingConfigurationResponse, GetIndexingConfigurationError>> GetIndexingConfigurationAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetIndexingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIndexingConfigurationResponse` | `src/AmazonIotCore/Models/GetIndexingConfigurationResponse.cs` |
| `GetIndexingConfigurationError` | `src/AmazonIotCore/Errors/GetIndexingConfigurationError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### UpdateIndexingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateIndexingConfiguration(UpdateIndexingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateIndexingConfigurationError>> UpdateIndexingConfigurationAsResult(UpdateIndexingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateIndexingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateIndexingConfigurationRequest` | `src/AmazonIotCore/Requests/Indexing/UpdateIndexingConfigurationRequest.cs` |
| `GetIndexingConfigurationResponse` | `src/AmazonIotCore/Models/GetIndexingConfigurationResponse.cs` |
| `UpdateIndexingConfigurationError` | `src/AmazonIotCore/Errors/UpdateIndexingConfigurationError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

