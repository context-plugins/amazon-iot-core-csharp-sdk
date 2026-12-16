<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonIotCore/Api/Tags.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Query params (wire ← C#)**: `resourceArn` ← `ResourceArn`, `nextToken` ← `NextToken`
- **Returns**: `ListTagsForResourceResponse`
- **Result**: `Task<ApiResult<ListTagsForResourceResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonIotCore/Requests/Tags/ListTagsForResourceOperationRequest.cs` |
| `ListTagsForResourceResponse` | `src/AmazonIotCore/Models/ListTagsForResourceResponse.cs` |
| `ListTagsForResourceError` | `src/AmazonIotCore/Errors/ListTagsForResourceError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListTagsForResourceAwsIoTTagsApi

- **Server group**: `Quinary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResourceAwsIoTTagsApi(ListTagsForResourceAwsIoTTagsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ApiIotdeviceadvisorListTagsForResourceResponse`
- **Result**: `Task<ApiResult<ApiIotdeviceadvisorListTagsForResourceResponse, ListTagsForResourceAwsIoTTagsApiError>> ListTagsForResourceAwsIoTTagsApiAsResult(ListTagsForResourceAwsIoTTagsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceAwsIoTTagsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotdeviceadvisorValidationException([NotNullWhen(true)] out ApiIotdeviceadvisorValidationException? value)` [400] · `TryGetApiIotdeviceadvisorResourceNotFoundException([NotNullWhen(true)] out ApiIotdeviceadvisorResourceNotFoundException? value)` [404] · `TryGetApiIotdeviceadvisorInternalServerException([NotNullWhen(true)] out ApiIotdeviceadvisorInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceAwsIoTTagsApiRequest` | `src/AmazonIotCore/Requests/Tags/ListTagsForResourceAwsIoTTagsApiRequest.cs` |
| `ApiIotdeviceadvisorListTagsForResourceResponse` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorListTagsForResourceResponse.cs` |
| `ListTagsForResourceAwsIoTTagsApiError` | `src/AmazonIotCore/Errors/ListTagsForResourceAwsIoTTagsApiError.cs` |
| `ApiIotdeviceadvisorValidationException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorValidationException.cs` |
| `ApiIotdeviceadvisorResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorResourceNotFoundException.cs` |
| `ApiIotdeviceadvisorInternalServerException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorInternalServerException.cs` |

### ListTagsForResourceAwsIoTTagsApiPost

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResourceAwsIoTTagsApiPost(ListTagsForResourceAwsIoTTagsApiPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsForResourceAwsIoTTagsApiPostError>> ListTagsForResourceAwsIoTTagsApiPostAsResult(ListTagsForResourceAwsIoTTagsApiPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceAwsIoTTagsApiPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceAwsIoTTagsApiPostRequest` | `src/AmazonIotCore/Requests/Tags/ListTagsForResourceAwsIoTTagsApiPostRequest.cs` |
| `XAmzTargetAwsIoTTagsApi` | `src/AmazonIotCore/Models/Enums/XAmzTargetAwsIoTTagsApi.cs` |
| `ListTagsForResourceAwsIoTTagsApiPostError` | `src/AmazonIotCore/Errors/ListTagsForResourceAwsIoTTagsApiPostError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, TagResourceError>> TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonIotCore/Requests/Tags/TagResourceRequest.cs` |
| `TagsRequest` | `src/AmazonIotCore/Models/TagsRequest.cs` |
| `TagResourceError` | `src/AmazonIotCore/Errors/TagResourceError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### TagResourceAwsIoTTagsApi

- **Server group**: `Quinary`
- **Auth**: `options.Sigv4`
- **Signature**: `TagResourceAwsIoTTagsApi(TagResourceAwsIoTTagsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, TagResourceAwsIoTTagsApiError>> TagResourceAwsIoTTagsApiAsResult(TagResourceAwsIoTTagsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceAwsIoTTagsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotdeviceadvisorValidationException([NotNullWhen(true)] out ApiIotdeviceadvisorValidationException? value)` [400] · `TryGetApiIotdeviceadvisorResourceNotFoundException([NotNullWhen(true)] out ApiIotdeviceadvisorResourceNotFoundException? value)` [404] · `TryGetApiIotdeviceadvisorInternalServerException([NotNullWhen(true)] out ApiIotdeviceadvisorInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceAwsIoTTagsApiRequest` | `src/AmazonIotCore/Requests/Tags/TagResourceAwsIoTTagsApiRequest.cs` |
| `TagsRequestTagResource` | `src/AmazonIotCore/Models/TagsRequestTagResource.cs` |
| `TagResourceAwsIoTTagsApiError` | `src/AmazonIotCore/Errors/TagResourceAwsIoTTagsApiError.cs` |
| `ApiIotdeviceadvisorValidationException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorValidationException.cs` |
| `ApiIotdeviceadvisorResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorResourceNotFoundException.cs` |
| `ApiIotdeviceadvisorInternalServerException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorInternalServerException.cs` |

### UntagResource

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `resourceArn` ← `ResourceArn`, `tagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UntagResourceError>> UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonIotCore/Requests/Tags/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonIotCore/Errors/UntagResourceError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### UntagResource1

- **Server group**: `Quinary`
- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource1(UntagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UntagResource1Error>> UntagResource1AsResult(UntagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResource1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotdeviceadvisorValidationException([NotNullWhen(true)] out ApiIotdeviceadvisorValidationException? value)` [400] · `TryGetApiIotdeviceadvisorResourceNotFoundException([NotNullWhen(true)] out ApiIotdeviceadvisorResourceNotFoundException? value)` [404] · `TryGetApiIotdeviceadvisorInternalServerException([NotNullWhen(true)] out ApiIotdeviceadvisorInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResource1Request` | `src/AmazonIotCore/Requests/Tags/UntagResource1Request.cs` |
| `UntagResource1Error` | `src/AmazonIotCore/Errors/UntagResource1Error.cs` |
| `ApiIotdeviceadvisorValidationException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorValidationException.cs` |
| `ApiIotdeviceadvisorResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorResourceNotFoundException.cs` |
| `ApiIotdeviceadvisorInternalServerException` | `src/AmazonIotCore/Models/ApiIotdeviceadvisorInternalServerException.cs` |

