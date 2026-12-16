<!-- Generated file — do not edit; regenerated with the SDK. -->

# Streams — operations

Accessor: `client.Streams` · Source: `src/AmazonIotCore/Api/Streams.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateStream

- **Auth**: `options.Sigv4`
- **Signature**: `CreateStream(CreateStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StreamId`
- **Returns**: `CreateStreamResponse`
- **Result**: `Task<ApiResult<CreateStreamResponse, CreateStreamError>> CreateStreamAsResult(CreateStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStreamRequest` | `src/AmazonIotCore/Requests/Streams/CreateStreamRequest.cs` |
| `StreamsRequest` | `src/AmazonIotCore/Models/StreamsRequest.cs` |
| `CreateStreamResponse` | `src/AmazonIotCore/Models/CreateStreamResponse.cs` |
| `CreateStreamError` | `src/AmazonIotCore/Errors/CreateStreamError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DeleteStream

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteStream(DeleteStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StreamId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteStreamError>> DeleteStreamAsResult(DeleteStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDeleteConflictException([NotNullWhen(true)] out DeleteConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteStreamRequest` | `src/AmazonIotCore/Requests/Streams/DeleteStreamRequest.cs` |
| `DeleteStreamError` | `src/AmazonIotCore/Errors/DeleteStreamError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `DeleteConflictException` | `src/AmazonIotCore/Models/DeleteConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DescribeStream

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeStream(DescribeStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StreamId`
- **Returns**: `DescribeStreamResponse`
- **Result**: `Task<ApiResult<DescribeStreamResponse, DescribeStreamError>> DescribeStreamAsResult(DescribeStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeStreamRequest` | `src/AmazonIotCore/Requests/Streams/DescribeStreamRequest.cs` |
| `DescribeStreamResponse` | `src/AmazonIotCore/Models/DescribeStreamResponse.cs` |
| `DescribeStreamError` | `src/AmazonIotCore/Errors/DescribeStreamError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListStreams

- **Auth**: `options.Sigv4`
- **Signature**: `ListStreams(ListStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `isAscendingOrder` ← `IsAscendingOrder`
- **Returns**: `ListStreamsResponse`
- **Result**: `Task<ApiResult<ListStreamsResponse, ListStreamsError>> ListStreamsAsResult(ListStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListStreamsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStreamsRequest` | `src/AmazonIotCore/Requests/Streams/ListStreamsRequest.cs` |
| `ListStreamsResponse` | `src/AmazonIotCore/Models/ListStreamsResponse.cs` |
| `ListStreamsError` | `src/AmazonIotCore/Errors/ListStreamsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### UpdateStream

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateStream(UpdateStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StreamId`
- **Returns**: `UpdateStreamResponse`
- **Result**: `Task<ApiResult<UpdateStreamResponse, UpdateStreamError>> UpdateStreamAsResult(UpdateStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateStreamRequest` | `src/AmazonIotCore/Requests/Streams/UpdateStreamRequest.cs` |
| `StreamsRequestUpdateStream` | `src/AmazonIotCore/Models/StreamsRequestUpdateStream.cs` |
| `UpdateStreamResponse` | `src/AmazonIotCore/Models/UpdateStreamResponse.cs` |
| `UpdateStreamError` | `src/AmazonIotCore/Errors/UpdateStreamError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

