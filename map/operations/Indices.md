<!-- Generated file — do not edit; regenerated with the SDK. -->

# Indices — operations

Accessor: `client.Indices` · Source: `src/AmazonIotCore/Api/Indices.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeIndex

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeIndex(DescribeIndexRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IndexName`
- **Returns**: `DescribeIndexResponse`
- **Result**: `Task<ApiResult<DescribeIndexResponse, DescribeIndexError>> DescribeIndexAsResult(DescribeIndexRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeIndexError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeIndexRequest` | `src/AmazonIotCore/Requests/Indices/DescribeIndexRequest.cs` |
| `DescribeIndexResponse` | `src/AmazonIotCore/Models/DescribeIndexResponse.cs` |
| `DescribeIndexError` | `src/AmazonIotCore/Errors/DescribeIndexError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### GetBucketsAggregation

- **Auth**: `options.Sigv4`
- **Signature**: `GetBucketsAggregation(GetBucketsAggregationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetBucketsAggregationResponse`
- **Result**: `Task<ApiResult<GetBucketsAggregationResponse, GetBucketsAggregationError>> GetBucketsAggregationAsResult(GetBucketsAggregationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBucketsAggregationError>` — **Case A (typed)**
- **Error accessors**: `TryGetIndexNotReadyException([NotNullWhen(true)] out IndexNotReadyException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBucketsAggregationRequest` | `src/AmazonIotCore/Requests/Indices/GetBucketsAggregationRequest.cs` |
| `IndicesBucketsRequest` | `src/AmazonIotCore/Models/IndicesBucketsRequest.cs` |
| `GetBucketsAggregationResponse` | `src/AmazonIotCore/Models/GetBucketsAggregationResponse.cs` |
| `GetBucketsAggregationError` | `src/AmazonIotCore/Errors/GetBucketsAggregationError.cs` |
| `IndexNotReadyException` | `src/AmazonIotCore/Models/IndexNotReadyException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### GetCardinality

- **Auth**: `options.Sigv4`
- **Signature**: `GetCardinality(GetCardinalityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetCardinalityResponse`
- **Result**: `Task<ApiResult<GetCardinalityResponse, GetCardinalityError>> GetCardinalityAsResult(GetCardinalityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCardinalityError>` — **Case A (typed)**
- **Error accessors**: `TryGetIndexNotReadyException([NotNullWhen(true)] out IndexNotReadyException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCardinalityRequest` | `src/AmazonIotCore/Requests/Indices/GetCardinalityRequest.cs` |
| `IndicesCardinalityRequest` | `src/AmazonIotCore/Models/IndicesCardinalityRequest.cs` |
| `GetCardinalityResponse` | `src/AmazonIotCore/Models/GetCardinalityResponse.cs` |
| `GetCardinalityError` | `src/AmazonIotCore/Errors/GetCardinalityError.cs` |
| `IndexNotReadyException` | `src/AmazonIotCore/Models/IndexNotReadyException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### GetPercentiles

- **Auth**: `options.Sigv4`
- **Signature**: `GetPercentiles(GetPercentilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetPercentilesResponse`
- **Result**: `Task<ApiResult<GetPercentilesResponse, GetPercentilesError>> GetPercentilesAsResult(GetPercentilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPercentilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetIndexNotReadyException([NotNullWhen(true)] out IndexNotReadyException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPercentilesRequest` | `src/AmazonIotCore/Requests/Indices/GetPercentilesRequest.cs` |
| `IndicesPercentilesRequest` | `src/AmazonIotCore/Models/IndicesPercentilesRequest.cs` |
| `GetPercentilesResponse` | `src/AmazonIotCore/Models/GetPercentilesResponse.cs` |
| `GetPercentilesError` | `src/AmazonIotCore/Errors/GetPercentilesError.cs` |
| `IndexNotReadyException` | `src/AmazonIotCore/Models/IndexNotReadyException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### GetStatistics

- **Auth**: `options.Sigv4`
- **Signature**: `GetStatistics(GetStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetStatisticsResponse`
- **Result**: `Task<ApiResult<GetStatisticsResponse, GetStatisticsError>> GetStatisticsAsResult(GetStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetIndexNotReadyException([NotNullWhen(true)] out IndexNotReadyException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStatisticsRequest` | `src/AmazonIotCore/Requests/Indices/GetStatisticsRequest.cs` |
| `IndicesStatisticsRequest` | `src/AmazonIotCore/Models/IndicesStatisticsRequest.cs` |
| `GetStatisticsResponse` | `src/AmazonIotCore/Models/GetStatisticsResponse.cs` |
| `GetStatisticsError` | `src/AmazonIotCore/Errors/GetStatisticsError.cs` |
| `IndexNotReadyException` | `src/AmazonIotCore/Models/IndexNotReadyException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListIndices

- **Auth**: `options.Sigv4`
- **Signature**: `ListIndices(ListIndicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListIndicesResponse`
- **Result**: `Task<ApiResult<ListIndicesResponse, ListIndicesError>> ListIndicesAsResult(ListIndicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListIndicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIndicesRequest` | `src/AmazonIotCore/Requests/Indices/ListIndicesRequest.cs` |
| `ListIndicesResponse` | `src/AmazonIotCore/Models/ListIndicesResponse.cs` |
| `ListIndicesError` | `src/AmazonIotCore/Errors/ListIndicesError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### SearchIndex

- **Auth**: `options.Sigv4`
- **Signature**: `SearchIndex(SearchIndexRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchIndexResponse`
- **Result**: `Task<ApiResult<SearchIndexResponse, SearchIndexError>> SearchIndexAsResult(SearchIndexRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchIndexError>` — **Case A (typed)**
- **Error accessors**: `TryGetIndexNotReadyException([NotNullWhen(true)] out IndexNotReadyException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchIndexRequest` | `src/AmazonIotCore/Requests/Indices/SearchIndexRequest.cs` |
| `IndicesSearchRequest` | `src/AmazonIotCore/Models/IndicesSearchRequest.cs` |
| `SearchIndexResponse` | `src/AmazonIotCore/Models/SearchIndexResponse.cs` |
| `SearchIndexError` | `src/AmazonIotCore/Errors/SearchIndexError.cs` |
| `IndexNotReadyException` | `src/AmazonIotCore/Models/IndexNotReadyException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

