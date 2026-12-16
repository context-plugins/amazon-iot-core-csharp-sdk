<!-- Generated file — do not edit; regenerated with the SDK. -->

# Policies — operations

Accessor: `client.Policies` · Source: `src/AmazonIotCore/Api/Policies.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePolicy(CreatePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`
- **Returns**: `CreatePolicyResponse`
- **Result**: `Task<ApiResult<CreatePolicyResponse, CreatePolicyError>> CreatePolicyAsResult(CreatePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePolicyRequest` | `src/AmazonIotCore/Requests/Policies/CreatePolicyRequest.cs` |
| `PoliciesRequest` | `src/AmazonIotCore/Models/PoliciesRequest.cs` |
| `CreatePolicyResponse` | `src/AmazonIotCore/Models/CreatePolicyResponse.cs` |
| `CreatePolicyError` | `src/AmazonIotCore/Errors/CreatePolicyError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### CreatePolicyVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePolicyVersion(CreatePolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`
- **Query params (wire ← C#)**: `setAsDefault` ← `SetAsDefault`
- **Returns**: `CreatePolicyVersionResponse`
- **Result**: `Task<ApiResult<CreatePolicyVersionResponse, CreatePolicyVersionError>> CreatePolicyVersionAsResult(CreatePolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePolicyVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetVersionsLimitExceededException([NotNullWhen(true)] out VersionsLimitExceededException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePolicyVersionRequest` | `src/AmazonIotCore/Requests/Policies/CreatePolicyVersionRequest.cs` |
| `PoliciesVersionRequest` | `src/AmazonIotCore/Models/PoliciesVersionRequest.cs` |
| `CreatePolicyVersionResponse` | `src/AmazonIotCore/Models/CreatePolicyVersionResponse.cs` |
| `CreatePolicyVersionError` | `src/AmazonIotCore/Errors/CreatePolicyVersionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `VersionsLimitExceededException` | `src/AmazonIotCore/Models/VersionsLimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DeletePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePolicy(DeletePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeletePolicyError>> DeletePolicyAsResult(DeletePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDeleteConflictException([NotNullWhen(true)] out DeleteConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePolicyRequest` | `src/AmazonIotCore/Requests/Policies/DeletePolicyRequest.cs` |
| `DeletePolicyError` | `src/AmazonIotCore/Errors/DeletePolicyError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `DeleteConflictException` | `src/AmazonIotCore/Models/DeleteConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DeletePolicyVersion

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePolicyVersion(DeletePolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`, `PolicyVersionId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeletePolicyVersionError>> DeletePolicyVersionAsResult(DeletePolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePolicyVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDeleteConflictException([NotNullWhen(true)] out DeleteConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePolicyVersionRequest` | `src/AmazonIotCore/Requests/Policies/DeletePolicyVersionRequest.cs` |
| `DeletePolicyVersionError` | `src/AmazonIotCore/Errors/DeletePolicyVersionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `DeleteConflictException` | `src/AmazonIotCore/Models/DeleteConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### GetPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetPolicy(GetPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`
- **Returns**: `GetPolicyResponse`
- **Result**: `Task<ApiResult<GetPolicyResponse, GetPolicyError>> GetPolicyAsResult(GetPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolicyRequest` | `src/AmazonIotCore/Requests/Policies/GetPolicyRequest.cs` |
| `GetPolicyResponse` | `src/AmazonIotCore/Models/GetPolicyResponse.cs` |
| `GetPolicyError` | `src/AmazonIotCore/Errors/GetPolicyError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### GetPolicyVersion

- **Auth**: `options.Sigv4`
- **Signature**: `GetPolicyVersion(GetPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`, `PolicyVersionId`
- **Returns**: `GetPolicyVersionResponse`
- **Result**: `Task<ApiResult<GetPolicyVersionResponse, GetPolicyVersionError>> GetPolicyVersionAsResult(GetPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPolicyVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolicyVersionRequest` | `src/AmazonIotCore/Requests/Policies/GetPolicyVersionRequest.cs` |
| `GetPolicyVersionResponse` | `src/AmazonIotCore/Models/GetPolicyVersionResponse.cs` |
| `GetPolicyVersionError` | `src/AmazonIotCore/Errors/GetPolicyVersionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListPolicies(ListPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `marker` ← `Marker`, `pageSize` ← `PageSize`, `isAscendingOrder` ← `IsAscendingOrder`
- **Returns**: `ListPoliciesResponse`
- **Result**: `Task<ApiResult<ListPoliciesResponse, ListPoliciesError>> ListPoliciesAsResult(ListPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPoliciesRequest` | `src/AmazonIotCore/Requests/Policies/ListPoliciesRequest.cs` |
| `ListPoliciesResponse` | `src/AmazonIotCore/Models/ListPoliciesResponse.cs` |
| `ListPoliciesError` | `src/AmazonIotCore/Errors/ListPoliciesError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListPolicyVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListPolicyVersions(ListPolicyVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`
- **Returns**: `ListPolicyVersionsResponse`
- **Result**: `Task<ApiResult<ListPolicyVersionsResponse, ListPolicyVersionsError>> ListPolicyVersionsAsResult(ListPolicyVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPolicyVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPolicyVersionsRequest` | `src/AmazonIotCore/Requests/Policies/ListPolicyVersionsRequest.cs` |
| `ListPolicyVersionsResponse` | `src/AmazonIotCore/Models/ListPolicyVersionsResponse.cs` |
| `ListPolicyVersionsError` | `src/AmazonIotCore/Errors/ListPolicyVersionsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### SetDefaultPolicyVersion

- **Auth**: `options.Sigv4`
- **Signature**: `SetDefaultPolicyVersion(SetDefaultPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`, `PolicyVersionId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, SetDefaultPolicyVersionError>> SetDefaultPolicyVersionAsResult(SetDefaultPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SetDefaultPolicyVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetDefaultPolicyVersionRequest` | `src/AmazonIotCore/Requests/Policies/SetDefaultPolicyVersionRequest.cs` |
| `SetDefaultPolicyVersionError` | `src/AmazonIotCore/Errors/SetDefaultPolicyVersionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

