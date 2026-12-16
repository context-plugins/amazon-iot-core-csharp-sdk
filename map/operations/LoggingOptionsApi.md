<!-- Generated file — do not edit; regenerated with the SDK. -->

# LoggingOptionsApi — operations

Accessor: `client.LoggingOptionsApi` · Source: `src/AmazonIotCore/Api/LoggingOptionsApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetLoggingOptions

- **Auth**: `options.Sigv4`
- **Signature**: `GetLoggingOptions(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetLoggingOptionsResponse`
- **Result**: `Task<ApiResult<GetLoggingOptionsResponse, GetLoggingOptionsError>> GetLoggingOptionsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLoggingOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLoggingOptionsResponse` | `src/AmazonIotCore/Models/GetLoggingOptionsResponse.cs` |
| `GetLoggingOptionsError` | `src/AmazonIotCore/Errors/GetLoggingOptionsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### SetLoggingOptions

- **Auth**: `options.Sigv4`
- **Signature**: `SetLoggingOptions(SetLoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, SetLoggingOptionsError>> SetLoggingOptionsAsResult(SetLoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SetLoggingOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetLoggingOptionsRequest` | `src/AmazonIotCore/Requests/LoggingOptionsApi/SetLoggingOptionsRequest.cs` |
| `LoggingOptionsPayload` | `src/AmazonIotCore/Models/LoggingOptionsPayload.cs` |
| `SetLoggingOptionsError` | `src/AmazonIotCore/Errors/SetLoggingOptionsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

