<!-- Generated file — do not edit; regenerated with the SDK. -->

# FleetMetrics — operations

Accessor: `client.FleetMetrics` · Source: `src/AmazonIotCore/Api/FleetMetrics.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListFleetMetrics2

- **Auth**: `options.Sigv4`
- **Signature**: `ListFleetMetrics2(ListFleetMetrics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListFleetMetricsResponse`
- **Result**: `Task<ApiResult<ListFleetMetricsResponse, ListFleetMetrics2Error>> ListFleetMetrics2AsResult(ListFleetMetrics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFleetMetrics2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFleetMetrics2Request` | `src/AmazonIotCore/Requests/FleetMetrics/ListFleetMetrics2Request.cs` |
| `ListFleetMetricsResponse` | `src/AmazonIotCore/Models/ListFleetMetricsResponse.cs` |
| `ListFleetMetrics2Error` | `src/AmazonIotCore/Errors/ListFleetMetrics2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

