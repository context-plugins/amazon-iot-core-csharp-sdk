<!-- Generated file — do not edit; regenerated with the SDK. -->

# CustomMetric — operations

Accessor: `client.CustomMetric` · Source: `src/AmazonIotCore/Api/CustomMetric.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCustomMetric

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCustomMetric(CreateCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MetricName`
- **Returns**: `CreateCustomMetricResponse`
- **Result**: `Task<ApiResult<CreateCustomMetricResponse, CreateCustomMetricError>> CreateCustomMetricAsResult(CreateCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCustomMetricError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCustomMetricRequest` | `src/AmazonIotCore/Requests/CustomMetric/CreateCustomMetricRequest.cs` |
| `CustomMetricRequest` | `src/AmazonIotCore/Models/CustomMetricRequest.cs` |
| `CreateCustomMetricResponse` | `src/AmazonIotCore/Models/CreateCustomMetricResponse.cs` |
| `CreateCustomMetricError` | `src/AmazonIotCore/Errors/CreateCustomMetricError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DeleteCustomMetric

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCustomMetric(DeleteCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MetricName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteCustomMetricError>> DeleteCustomMetricAsResult(DeleteCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCustomMetricError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCustomMetricRequest` | `src/AmazonIotCore/Requests/CustomMetric/DeleteCustomMetricRequest.cs` |
| `DeleteCustomMetricError` | `src/AmazonIotCore/Errors/DeleteCustomMetricError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DescribeCustomMetric

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCustomMetric(DescribeCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MetricName`
- **Returns**: `DescribeCustomMetricResponse`
- **Result**: `Task<ApiResult<DescribeCustomMetricResponse, DescribeCustomMetricError>> DescribeCustomMetricAsResult(DescribeCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCustomMetricError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCustomMetricRequest` | `src/AmazonIotCore/Requests/CustomMetric/DescribeCustomMetricRequest.cs` |
| `DescribeCustomMetricResponse` | `src/AmazonIotCore/Models/DescribeCustomMetricResponse.cs` |
| `DescribeCustomMetricError` | `src/AmazonIotCore/Errors/DescribeCustomMetricError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListCustomMetrics

- **Auth**: `options.Sigv4`
- **Signature**: `ListCustomMetrics(ListCustomMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListCustomMetricsResponse`
- **Result**: `Task<ApiResult<ListCustomMetricsResponse, ListCustomMetricsError>> ListCustomMetricsAsResult(ListCustomMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCustomMetricsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCustomMetricsRequest` | `src/AmazonIotCore/Requests/CustomMetric/ListCustomMetricsRequest.cs` |
| `ListCustomMetricsResponse` | `src/AmazonIotCore/Models/ListCustomMetricsResponse.cs` |
| `ListCustomMetricsError` | `src/AmazonIotCore/Errors/ListCustomMetricsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### UpdateCustomMetric

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCustomMetric(UpdateCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MetricName`
- **Returns**: `UpdateCustomMetricResponse`
- **Result**: `Task<ApiResult<UpdateCustomMetricResponse, UpdateCustomMetricError>> UpdateCustomMetricAsResult(UpdateCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCustomMetricError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCustomMetricRequest` | `src/AmazonIotCore/Requests/CustomMetric/UpdateCustomMetricRequest.cs` |
| `CustomMetricRequestUpdateCustomMetric` | `src/AmazonIotCore/Models/CustomMetricRequestUpdateCustomMetric.cs` |
| `UpdateCustomMetricResponse` | `src/AmazonIotCore/Models/UpdateCustomMetricResponse.cs` |
| `UpdateCustomMetricError` | `src/AmazonIotCore/Errors/UpdateCustomMetricError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

