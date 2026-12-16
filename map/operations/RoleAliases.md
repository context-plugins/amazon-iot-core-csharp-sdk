<!-- Generated file — do not edit; regenerated with the SDK. -->

# RoleAliases — operations

Accessor: `client.RoleAliases` · Source: `src/AmazonIotCore/Api/RoleAliases.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRoleAlias

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRoleAlias(CreateRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoleAlias`
- **Returns**: `CreateRoleAliasResponse`
- **Result**: `Task<ApiResult<CreateRoleAliasResponse, CreateRoleAliasError>> CreateRoleAliasAsResult(CreateRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateRoleAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRoleAliasRequest` | `src/AmazonIotCore/Requests/RoleAliases/CreateRoleAliasRequest.cs` |
| `RoleAliasesRequest` | `src/AmazonIotCore/Models/RoleAliasesRequest.cs` |
| `CreateRoleAliasResponse` | `src/AmazonIotCore/Models/CreateRoleAliasResponse.cs` |
| `CreateRoleAliasError` | `src/AmazonIotCore/Errors/CreateRoleAliasError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DeleteRoleAlias

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRoleAlias(DeleteRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoleAlias`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteRoleAliasError>> DeleteRoleAliasAsResult(DeleteRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRoleAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDeleteConflictException([NotNullWhen(true)] out DeleteConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRoleAliasRequest` | `src/AmazonIotCore/Requests/RoleAliases/DeleteRoleAliasRequest.cs` |
| `DeleteRoleAliasError` | `src/AmazonIotCore/Errors/DeleteRoleAliasError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `DeleteConflictException` | `src/AmazonIotCore/Models/DeleteConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DescribeRoleAlias

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRoleAlias(DescribeRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoleAlias`
- **Returns**: `DescribeRoleAliasResponse`
- **Result**: `Task<ApiResult<DescribeRoleAliasResponse, DescribeRoleAliasError>> DescribeRoleAliasAsResult(DescribeRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeRoleAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeRoleAliasRequest` | `src/AmazonIotCore/Requests/RoleAliases/DescribeRoleAliasRequest.cs` |
| `DescribeRoleAliasResponse` | `src/AmazonIotCore/Models/DescribeRoleAliasResponse.cs` |
| `DescribeRoleAliasError` | `src/AmazonIotCore/Errors/DescribeRoleAliasError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListRoleAliases

- **Auth**: `options.Sigv4`
- **Signature**: `ListRoleAliases(ListRoleAliasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `pageSize` ← `PageSize`, `marker` ← `Marker`, `isAscendingOrder` ← `IsAscendingOrder`
- **Returns**: `ListRoleAliasesResponse`
- **Result**: `Task<ApiResult<ListRoleAliasesResponse, ListRoleAliasesError>> ListRoleAliasesAsResult(ListRoleAliasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRoleAliasesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRoleAliasesRequest` | `src/AmazonIotCore/Requests/RoleAliases/ListRoleAliasesRequest.cs` |
| `ListRoleAliasesResponse` | `src/AmazonIotCore/Models/ListRoleAliasesResponse.cs` |
| `ListRoleAliasesError` | `src/AmazonIotCore/Errors/ListRoleAliasesError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### UpdateRoleAlias

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRoleAlias(UpdateRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoleAlias`
- **Returns**: `UpdateRoleAliasResponse`
- **Result**: `Task<ApiResult<UpdateRoleAliasResponse, UpdateRoleAliasError>> UpdateRoleAliasAsResult(UpdateRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRoleAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRoleAliasRequest` | `src/AmazonIotCore/Requests/RoleAliases/UpdateRoleAliasRequest.cs` |
| `RoleAliasesRequestUpdateRoleAlias` | `src/AmazonIotCore/Models/RoleAliasesRequestUpdateRoleAlias.cs` |
| `UpdateRoleAliasResponse` | `src/AmazonIotCore/Models/UpdateRoleAliasResponse.cs` |
| `UpdateRoleAliasError` | `src/AmazonIotCore/Errors/UpdateRoleAliasError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

