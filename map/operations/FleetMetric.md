<!-- Generated file — do not edit; regenerated with the SDK. -->

# FleetMetric — operations

Accessor: `client.FleetMetric` · Source: `src/AmazonIotCore/Api/FleetMetric.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateFleetMetric

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFleetMetric(CreateFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MetricName`
- **Returns**: `CreateFleetMetricResponse`
- **Result**: `Task<ApiResult<CreateFleetMetricResponse, CreateFleetMetricError>> CreateFleetMetricAsResult(CreateFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateFleetMetricError>` — **Case A (typed)**
- **Error accessors**: `TryGetIndexNotReadyException([NotNullWhen(true)] out IndexNotReadyException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFleetMetricRequest` | `src/AmazonIotCore/Requests/FleetMetric/CreateFleetMetricRequest.cs` |
| `FleetMetricRequest` | `src/AmazonIotCore/Models/FleetMetricRequest.cs` |
| `CreateFleetMetricResponse` | `src/AmazonIotCore/Models/CreateFleetMetricResponse.cs` |
| `CreateFleetMetricError` | `src/AmazonIotCore/Errors/CreateFleetMetricError.cs` |
| `IndexNotReadyException` | `src/AmazonIotCore/Models/IndexNotReadyException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DeleteFleetMetric

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFleetMetric(DeleteFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MetricName`
- **Query params (wire ← C#)**: `expectedVersion` ← `ExpectedVersion`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteFleetMetricError>> DeleteFleetMetricAsResult(DeleteFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteFleetMetricError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetVersionConflictException([NotNullWhen(true)] out VersionConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFleetMetricRequest` | `src/AmazonIotCore/Requests/FleetMetric/DeleteFleetMetricRequest.cs` |
| `DeleteFleetMetricError` | `src/AmazonIotCore/Errors/DeleteFleetMetricError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `VersionConflictException` | `src/AmazonIotCore/Models/VersionConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DescribeFleetMetric

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFleetMetric(DescribeFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MetricName`
- **Returns**: `DescribeFleetMetricResponse`
- **Result**: `Task<ApiResult<DescribeFleetMetricResponse, DescribeFleetMetricError>> DescribeFleetMetricAsResult(DescribeFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeFleetMetricError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFleetMetricRequest` | `src/AmazonIotCore/Requests/FleetMetric/DescribeFleetMetricRequest.cs` |
| `DescribeFleetMetricResponse` | `src/AmazonIotCore/Models/DescribeFleetMetricResponse.cs` |
| `DescribeFleetMetricError` | `src/AmazonIotCore/Errors/DescribeFleetMetricError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListFleetMetrics

- **Auth**: `options.Sigv4`
- **Signature**: `ListFleetMetrics(ListFleetMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListFleetMetricsResponse`
- **Result**: `Task<ApiResult<ListFleetMetricsResponse, ListFleetMetricsError>> ListFleetMetricsAsResult(ListFleetMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFleetMetricsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFleetMetricsRequest` | `src/AmazonIotCore/Requests/FleetMetric/ListFleetMetricsRequest.cs` |
| `ListFleetMetricsResponse` | `src/AmazonIotCore/Models/ListFleetMetricsResponse.cs` |
| `ListFleetMetricsError` | `src/AmazonIotCore/Errors/ListFleetMetricsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### UpdateFleetMetric

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFleetMetric(UpdateFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MetricName`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateFleetMetricError>> UpdateFleetMetricAsResult(UpdateFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFleetMetricError>` — **Case A (typed)**
- **Error accessors**: `TryGetIndexNotReadyException([NotNullWhen(true)] out IndexNotReadyException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetVersionConflictException([NotNullWhen(true)] out VersionConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFleetMetricRequest` | `src/AmazonIotCore/Requests/FleetMetric/UpdateFleetMetricRequest.cs` |
| `FleetMetricRequestUpdateFleetMetric` | `src/AmazonIotCore/Models/FleetMetricRequestUpdateFleetMetric.cs` |
| `UpdateFleetMetricError` | `src/AmazonIotCore/Errors/UpdateFleetMetricError.cs` |
| `IndexNotReadyException` | `src/AmazonIotCore/Models/IndexNotReadyException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `VersionConflictException` | `src/AmazonIotCore/Models/VersionConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

