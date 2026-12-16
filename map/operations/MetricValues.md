<!-- Generated file — do not edit; regenerated with the SDK. -->

# MetricValues — operations

Accessor: `client.MetricValues` · Source: `src/AmazonIotCore/Api/MetricValues.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListMetricValues

- **Auth**: `options.Sigv4`
- **Signature**: `ListMetricValues(ListMetricValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`, `MetricName`, `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `thingName` ← `ThingName`, `metricName` ← `MetricName`, `startTime` ← `StartTime`, `endTime` ← `EndTime`, `dimensionName` ← `DimensionName`, `dimensionValueOperator` ← `DimensionValueOperator`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListMetricValuesResponse`
- **Result**: `Task<ApiResult<ListMetricValuesResponse, ListMetricValuesError>> ListMetricValuesAsResult(ListMetricValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMetricValuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMetricValuesRequest` | `src/AmazonIotCore/Requests/MetricValues/ListMetricValuesRequest.cs` |
| `DimensionValueOperator` | `src/AmazonIotCore/Models/Enums/DimensionValueOperator.cs` |
| `ListMetricValuesResponse` | `src/AmazonIotCore/Models/ListMetricValuesResponse.cs` |
| `ListMetricValuesError` | `src/AmazonIotCore/Errors/ListMetricValuesError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

