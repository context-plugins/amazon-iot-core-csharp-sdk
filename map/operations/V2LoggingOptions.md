<!-- Generated file — do not edit; regenerated with the SDK. -->

# V2LoggingOptions — operations

Accessor: `client.V2LoggingOptions` · Source: `src/AmazonIotCore/Api/V2LoggingOptions.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetV2LoggingOptions2

- **Auth**: `options.Sigv4`
- **Signature**: `GetV2LoggingOptions2(GetV2LoggingOptions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `verbose` ← `Verbose`
- **Returns**: `GetV2LoggingOptionsResponse`
- **Result**: `Task<ApiResult<GetV2LoggingOptionsResponse, GetV2LoggingOptions2Error>> GetV2LoggingOptions2AsResult(GetV2LoggingOptions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV2LoggingOptions2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNotConfiguredException([NotNullWhen(true)] out NotConfiguredException? value)` [404] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV2LoggingOptions2Request` | `src/AmazonIotCore/Requests/V2LoggingOptions/GetV2LoggingOptions2Request.cs` |
| `GetV2LoggingOptionsResponse` | `src/AmazonIotCore/Models/GetV2LoggingOptionsResponse.cs` |
| `GetV2LoggingOptions2Error` | `src/AmazonIotCore/Errors/GetV2LoggingOptions2Error.cs` |
| `NotConfiguredException` | `src/AmazonIotCore/Models/NotConfiguredException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### SetV2LoggingOptions2

- **Auth**: `options.Sigv4`
- **Signature**: `SetV2LoggingOptions2(SetV2LoggingOptions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, SetV2LoggingOptions2Error>> SetV2LoggingOptions2AsResult(SetV2LoggingOptions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SetV2LoggingOptions2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetV2LoggingOptions2Request` | `src/AmazonIotCore/Requests/V2LoggingOptions/SetV2LoggingOptions2Request.cs` |
| `V2LoggingOptionsRequest` | `src/AmazonIotCore/Models/V2LoggingOptionsRequest.cs` |
| `SetV2LoggingOptions2Error` | `src/AmazonIotCore/Errors/SetV2LoggingOptions2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

