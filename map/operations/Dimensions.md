<!-- Generated file — do not edit; regenerated with the SDK. -->

# Dimensions — operations

Accessor: `client.Dimensions` · Source: `src/AmazonIotCore/Api/Dimensions.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDimension

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDimension(CreateDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `CreateDimensionResponse`
- **Result**: `Task<ApiResult<CreateDimensionResponse, CreateDimensionError>> CreateDimensionAsResult(CreateDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDimensionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDimensionRequest` | `src/AmazonIotCore/Requests/Dimensions/CreateDimensionRequest.cs` |
| `DimensionsRequest` | `src/AmazonIotCore/Models/DimensionsRequest.cs` |
| `CreateDimensionResponse` | `src/AmazonIotCore/Models/CreateDimensionResponse.cs` |
| `CreateDimensionError` | `src/AmazonIotCore/Errors/CreateDimensionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DeleteDimension

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDimension(DeleteDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteDimensionError>> DeleteDimensionAsResult(DeleteDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDimensionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDimensionRequest` | `src/AmazonIotCore/Requests/Dimensions/DeleteDimensionRequest.cs` |
| `DeleteDimensionError` | `src/AmazonIotCore/Errors/DeleteDimensionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DescribeDimension

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDimension(DescribeDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `DescribeDimensionResponse`
- **Result**: `Task<ApiResult<DescribeDimensionResponse, DescribeDimensionError>> DescribeDimensionAsResult(DescribeDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDimensionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDimensionRequest` | `src/AmazonIotCore/Requests/Dimensions/DescribeDimensionRequest.cs` |
| `DescribeDimensionResponse` | `src/AmazonIotCore/Models/DescribeDimensionResponse.cs` |
| `DescribeDimensionError` | `src/AmazonIotCore/Errors/DescribeDimensionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListDimensions

- **Auth**: `options.Sigv4`
- **Signature**: `ListDimensions(ListDimensionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDimensionsResponse`
- **Result**: `Task<ApiResult<ListDimensionsResponse, ListDimensionsError>> ListDimensionsAsResult(ListDimensionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDimensionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDimensionsRequest` | `src/AmazonIotCore/Requests/Dimensions/ListDimensionsRequest.cs` |
| `ListDimensionsResponse` | `src/AmazonIotCore/Models/ListDimensionsResponse.cs` |
| `ListDimensionsError` | `src/AmazonIotCore/Errors/ListDimensionsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### UpdateDimension

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDimension(UpdateDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `UpdateDimensionResponse`
- **Result**: `Task<ApiResult<UpdateDimensionResponse, UpdateDimensionError>> UpdateDimensionAsResult(UpdateDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDimensionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDimensionRequest` | `src/AmazonIotCore/Requests/Dimensions/UpdateDimensionRequest.cs` |
| `DimensionsRequestUpdateDimension` | `src/AmazonIotCore/Models/DimensionsRequestUpdateDimension.cs` |
| `UpdateDimensionResponse` | `src/AmazonIotCore/Models/UpdateDimensionResponse.cs` |
| `UpdateDimensionError` | `src/AmazonIotCore/Errors/UpdateDimensionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

