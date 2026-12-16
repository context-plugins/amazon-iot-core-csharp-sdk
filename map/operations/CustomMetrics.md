<!-- Generated file — do not edit; regenerated with the SDK. -->

# CustomMetrics — operations

Accessor: `client.CustomMetrics` · Source: `src/AmazonIotCore/Api/CustomMetrics.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListCustomMetrics2

- **Auth**: `options.Sigv4`
- **Signature**: `ListCustomMetrics2(ListCustomMetrics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListCustomMetricsResponse`
- **Result**: `Task<ApiResult<ListCustomMetricsResponse, ListCustomMetrics2Error>> ListCustomMetrics2AsResult(ListCustomMetrics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCustomMetrics2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCustomMetrics2Request` | `src/AmazonIotCore/Requests/CustomMetrics/ListCustomMetrics2Request.cs` |
| `ListCustomMetricsResponse` | `src/AmazonIotCore/Models/ListCustomMetricsResponse.cs` |
| `ListCustomMetrics2Error` | `src/AmazonIotCore/Errors/ListCustomMetrics2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

