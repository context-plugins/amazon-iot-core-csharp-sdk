<!-- Generated file — do not edit; regenerated with the SDK. -->

# Authorizer — operations

Accessor: `client.Authorizer` · Source: `src/AmazonIotCore/Api/Authorizer.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAuthorizer

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAuthorizer(CreateAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorizerName`
- **Returns**: `CreateAuthorizerResponse`
- **Result**: `Task<ApiResult<CreateAuthorizerResponse, CreateAuthorizerError>> CreateAuthorizerAsResult(CreateAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAuthorizerError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAuthorizerRequest` | `src/AmazonIotCore/Requests/Authorizer/CreateAuthorizerRequest.cs` |
| `AuthorizerRequest` | `src/AmazonIotCore/Models/AuthorizerRequest.cs` |
| `CreateAuthorizerResponse` | `src/AmazonIotCore/Models/CreateAuthorizerResponse.cs` |
| `CreateAuthorizerError` | `src/AmazonIotCore/Errors/CreateAuthorizerError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DeleteAuthorizer

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAuthorizer(DeleteAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorizerName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteAuthorizerError>> DeleteAuthorizerAsResult(DeleteAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAuthorizerError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDeleteConflictException([NotNullWhen(true)] out DeleteConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAuthorizerRequest` | `src/AmazonIotCore/Requests/Authorizer/DeleteAuthorizerRequest.cs` |
| `DeleteAuthorizerError` | `src/AmazonIotCore/Errors/DeleteAuthorizerError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `DeleteConflictException` | `src/AmazonIotCore/Models/DeleteConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DescribeAuthorizer

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAuthorizer(DescribeAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorizerName`
- **Returns**: `DescribeAuthorizerResponse`
- **Result**: `Task<ApiResult<DescribeAuthorizerResponse, DescribeAuthorizerError>> DescribeAuthorizerAsResult(DescribeAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAuthorizerError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAuthorizerRequest` | `src/AmazonIotCore/Requests/Authorizer/DescribeAuthorizerRequest.cs` |
| `DescribeAuthorizerResponse` | `src/AmazonIotCore/Models/DescribeAuthorizerResponse.cs` |
| `DescribeAuthorizerError` | `src/AmazonIotCore/Errors/DescribeAuthorizerError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListAuthorizers

- **Auth**: `options.Sigv4`
- **Signature**: `ListAuthorizers(ListAuthorizersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `pageSize` ← `PageSize`, `marker` ← `Marker`, `isAscendingOrder` ← `IsAscendingOrder`, `status` ← `Status`
- **Returns**: `ListAuthorizersResponse`
- **Result**: `Task<ApiResult<ListAuthorizersResponse, ListAuthorizersError>> ListAuthorizersAsResult(ListAuthorizersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAuthorizersError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAuthorizersRequest` | `src/AmazonIotCore/Requests/Authorizer/ListAuthorizersRequest.cs` |
| `StatusListAuthorizers` | `src/AmazonIotCore/Models/Enums/StatusListAuthorizers.cs` |
| `ListAuthorizersResponse` | `src/AmazonIotCore/Models/ListAuthorizersResponse.cs` |
| `ListAuthorizersError` | `src/AmazonIotCore/Errors/ListAuthorizersError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### TestInvokeAuthorizer

- **Auth**: `options.Sigv4`
- **Signature**: `TestInvokeAuthorizer(TestInvokeAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorizerName`
- **Returns**: `TestInvokeAuthorizerResponse`
- **Result**: `Task<ApiResult<TestInvokeAuthorizerResponse, TestInvokeAuthorizerError>> TestInvokeAuthorizerAsResult(TestInvokeAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TestInvokeAuthorizerError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TestInvokeAuthorizerRequest` | `src/AmazonIotCore/Requests/Authorizer/TestInvokeAuthorizerRequest.cs` |
| `AuthorizerTestRequest` | `src/AmazonIotCore/Models/AuthorizerTestRequest.cs` |
| `TestInvokeAuthorizerResponse` | `src/AmazonIotCore/Models/TestInvokeAuthorizerResponse.cs` |
| `TestInvokeAuthorizerError` | `src/AmazonIotCore/Errors/TestInvokeAuthorizerError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### UpdateAuthorizer

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAuthorizer(UpdateAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorizerName`
- **Returns**: `UpdateAuthorizerResponse`
- **Result**: `Task<ApiResult<UpdateAuthorizerResponse, UpdateAuthorizerError>> UpdateAuthorizerAsResult(UpdateAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAuthorizerError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAuthorizerRequest` | `src/AmazonIotCore/Requests/Authorizer/UpdateAuthorizerRequest.cs` |
| `AuthorizerRequestUpdateAuthorizer` | `src/AmazonIotCore/Models/AuthorizerRequestUpdateAuthorizer.cs` |
| `UpdateAuthorizerResponse` | `src/AmazonIotCore/Models/UpdateAuthorizerResponse.cs` |
| `UpdateAuthorizerError` | `src/AmazonIotCore/Errors/UpdateAuthorizerError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

