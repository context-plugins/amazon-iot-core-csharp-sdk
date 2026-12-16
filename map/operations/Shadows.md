<!-- Generated file — do not edit; regenerated with the SDK. -->

# Shadows — operations

Accessor: `client.Shadows` · Source: `src/AmazonIotCore/Api/Shadows.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteThingShadow

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteThingShadow(DeleteThingShadowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Query params (wire ← C#)**: `name` ← `Name`
- **Returns**: `DeleteThingShadowResponse`
- **Result**: `Task<ApiResult<DeleteThingShadowResponse, DeleteThingShadowError>> DeleteThingShadowAsResult(DeleteThingShadowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteThingShadowError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetMethodNotAllowedException([NotNullWhen(true)] out MethodNotAllowedException? value)` [405] · `TryGetUnsupportedDocumentEncodingException([NotNullWhen(true)] out UnsupportedDocumentEncodingException? value)` [415] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteThingShadowRequest` | `src/AmazonIotCore/Requests/Shadows/DeleteThingShadowRequest.cs` |
| `DeleteThingShadowResponse` | `src/AmazonIotCore/Models/DeleteThingShadowResponse.cs` |
| `DeleteThingShadowError` | `src/AmazonIotCore/Errors/DeleteThingShadowError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `MethodNotAllowedException` | `src/AmazonIotCore/Models/MethodNotAllowedException.cs` |
| `UnsupportedDocumentEncodingException` | `src/AmazonIotCore/Models/UnsupportedDocumentEncodingException.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### GetThingShadow

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetThingShadow(GetThingShadowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Query params (wire ← C#)**: `name` ← `Name`
- **Returns**: `GetThingShadowResponse`
- **Result**: `Task<ApiResult<GetThingShadowResponse, GetThingShadowError>> GetThingShadowAsResult(GetThingShadowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetThingShadowError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetMethodNotAllowedException([NotNullWhen(true)] out MethodNotAllowedException? value)` [405] · `TryGetUnsupportedDocumentEncodingException([NotNullWhen(true)] out UnsupportedDocumentEncodingException? value)` [415] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetThingShadowRequest` | `src/AmazonIotCore/Requests/Shadows/GetThingShadowRequest.cs` |
| `GetThingShadowResponse` | `src/AmazonIotCore/Models/GetThingShadowResponse.cs` |
| `GetThingShadowError` | `src/AmazonIotCore/Errors/GetThingShadowError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `MethodNotAllowedException` | `src/AmazonIotCore/Models/MethodNotAllowedException.cs` |
| `UnsupportedDocumentEncodingException` | `src/AmazonIotCore/Models/UnsupportedDocumentEncodingException.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### UpdateThingShadow

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateThingShadow(UpdateThingShadowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Query params (wire ← C#)**: `name` ← `Name`
- **Returns**: `UpdateThingShadowResponse`
- **Result**: `Task<ApiResult<UpdateThingShadowResponse, UpdateThingShadowError>> UpdateThingShadowAsResult(UpdateThingShadowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateThingShadowError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetMethodNotAllowedException([NotNullWhen(true)] out MethodNotAllowedException? value)` [405] · `TryGetDataAtsIotConflictException([NotNullWhen(true)] out DataAtsIotConflictException? value)` [409] · `TryGetRequestEntityTooLargeException([NotNullWhen(true)] out RequestEntityTooLargeException? value)` [413] · `TryGetUnsupportedDocumentEncodingException([NotNullWhen(true)] out UnsupportedDocumentEncodingException? value)` [415] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateThingShadowRequest` | `src/AmazonIotCore/Requests/Shadows/UpdateThingShadowRequest.cs` |
| `UpdateThingShadowResponse` | `src/AmazonIotCore/Models/UpdateThingShadowResponse.cs` |
| `UpdateThingShadowError` | `src/AmazonIotCore/Errors/UpdateThingShadowError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `MethodNotAllowedException` | `src/AmazonIotCore/Models/MethodNotAllowedException.cs` |
| `DataAtsIotConflictException` | `src/AmazonIotCore/Models/DataAtsIotConflictException.cs` |
| `RequestEntityTooLargeException` | `src/AmazonIotCore/Models/RequestEntityTooLargeException.cs` |
| `UnsupportedDocumentEncodingException` | `src/AmazonIotCore/Models/UnsupportedDocumentEncodingException.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

