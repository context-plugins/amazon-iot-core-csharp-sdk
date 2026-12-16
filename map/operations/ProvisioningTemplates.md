<!-- Generated file — do not edit; regenerated with the SDK. -->

# ProvisioningTemplates — operations

Accessor: `client.ProvisioningTemplates` · Source: `src/AmazonIotCore/Api/ProvisioningTemplates.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateProvisioningClaim

- **Auth**: `options.Sigv4`
- **Signature**: `CreateProvisioningClaim(CreateProvisioningClaimRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`
- **Returns**: `CreateProvisioningClaimResponse`
- **Result**: `Task<ApiResult<CreateProvisioningClaimResponse, CreateProvisioningClaimError>> CreateProvisioningClaimAsResult(CreateProvisioningClaimRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateProvisioningClaimError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProvisioningClaimRequest` | `src/AmazonIotCore/Requests/ProvisioningTemplates/CreateProvisioningClaimRequest.cs` |
| `CreateProvisioningClaimResponse` | `src/AmazonIotCore/Models/CreateProvisioningClaimResponse.cs` |
| `CreateProvisioningClaimError` | `src/AmazonIotCore/Errors/CreateProvisioningClaimError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### CreateProvisioningTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `CreateProvisioningTemplate(CreateProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateProvisioningTemplateResponse`
- **Result**: `Task<ApiResult<CreateProvisioningTemplateResponse, CreateProvisioningTemplateError>> CreateProvisioningTemplateAsResult(CreateProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateProvisioningTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProvisioningTemplateRequest` | `src/AmazonIotCore/Requests/ProvisioningTemplates/CreateProvisioningTemplateRequest.cs` |
| `ProvisioningTemplatesRequest` | `src/AmazonIotCore/Models/ProvisioningTemplatesRequest.cs` |
| `CreateProvisioningTemplateResponse` | `src/AmazonIotCore/Models/CreateProvisioningTemplateResponse.cs` |
| `CreateProvisioningTemplateError` | `src/AmazonIotCore/Errors/CreateProvisioningTemplateError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### CreateProvisioningTemplateVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreateProvisioningTemplateVersion(CreateProvisioningTemplateVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`
- **Query params (wire ← C#)**: `setAsDefault` ← `SetAsDefault`
- **Returns**: `CreateProvisioningTemplateVersionResponse`
- **Result**: `Task<ApiResult<CreateProvisioningTemplateVersionResponse, CreateProvisioningTemplateVersionError>> CreateProvisioningTemplateVersionAsResult(CreateProvisioningTemplateVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateProvisioningTemplateVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingResourceUpdateException([NotNullWhen(true)] out ConflictingResourceUpdateException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProvisioningTemplateVersionRequest` | `src/AmazonIotCore/Requests/ProvisioningTemplates/CreateProvisioningTemplateVersionRequest.cs` |
| `ProvisioningTemplatesVersionsRequest` | `src/AmazonIotCore/Models/ProvisioningTemplatesVersionsRequest.cs` |
| `CreateProvisioningTemplateVersionResponse` | `src/AmazonIotCore/Models/CreateProvisioningTemplateVersionResponse.cs` |
| `CreateProvisioningTemplateVersionError` | `src/AmazonIotCore/Errors/CreateProvisioningTemplateVersionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ConflictingResourceUpdateException` | `src/AmazonIotCore/Models/ConflictingResourceUpdateException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DeleteProvisioningTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteProvisioningTemplate(DeleteProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteProvisioningTemplateError>> DeleteProvisioningTemplateAsResult(DeleteProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteProvisioningTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingResourceUpdateException([NotNullWhen(true)] out ConflictingResourceUpdateException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteProvisioningTemplateRequest` | `src/AmazonIotCore/Requests/ProvisioningTemplates/DeleteProvisioningTemplateRequest.cs` |
| `DeleteProvisioningTemplateError` | `src/AmazonIotCore/Errors/DeleteProvisioningTemplateError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ConflictingResourceUpdateException` | `src/AmazonIotCore/Models/ConflictingResourceUpdateException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DeleteProvisioningTemplateVersion

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteProvisioningTemplateVersion(DeleteProvisioningTemplateVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`, `VersionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteProvisioningTemplateVersionError>> DeleteProvisioningTemplateVersionAsResult(DeleteProvisioningTemplateVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteProvisioningTemplateVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingResourceUpdateException([NotNullWhen(true)] out ConflictingResourceUpdateException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteProvisioningTemplateVersionRequest` | `src/AmazonIotCore/Requests/ProvisioningTemplates/DeleteProvisioningTemplateVersionRequest.cs` |
| `DeleteProvisioningTemplateVersionError` | `src/AmazonIotCore/Errors/DeleteProvisioningTemplateVersionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ConflictingResourceUpdateException` | `src/AmazonIotCore/Models/ConflictingResourceUpdateException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DescribeProvisioningTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeProvisioningTemplate(DescribeProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`
- **Returns**: `DescribeProvisioningTemplateResponse`
- **Result**: `Task<ApiResult<DescribeProvisioningTemplateResponse, DescribeProvisioningTemplateError>> DescribeProvisioningTemplateAsResult(DescribeProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeProvisioningTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeProvisioningTemplateRequest` | `src/AmazonIotCore/Requests/ProvisioningTemplates/DescribeProvisioningTemplateRequest.cs` |
| `DescribeProvisioningTemplateResponse` | `src/AmazonIotCore/Models/DescribeProvisioningTemplateResponse.cs` |
| `DescribeProvisioningTemplateError` | `src/AmazonIotCore/Errors/DescribeProvisioningTemplateError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DescribeProvisioningTemplateVersion

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeProvisioningTemplateVersion(DescribeProvisioningTemplateVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`, `VersionId`
- **Returns**: `DescribeProvisioningTemplateVersionResponse`
- **Result**: `Task<ApiResult<DescribeProvisioningTemplateVersionResponse, DescribeProvisioningTemplateVersionError>> DescribeProvisioningTemplateVersionAsResult(DescribeProvisioningTemplateVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeProvisioningTemplateVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeProvisioningTemplateVersionRequest` | `src/AmazonIotCore/Requests/ProvisioningTemplates/DescribeProvisioningTemplateVersionRequest.cs` |
| `DescribeProvisioningTemplateVersionResponse` | `src/AmazonIotCore/Models/DescribeProvisioningTemplateVersionResponse.cs` |
| `DescribeProvisioningTemplateVersionError` | `src/AmazonIotCore/Errors/DescribeProvisioningTemplateVersionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListProvisioningTemplateVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListProvisioningTemplateVersions(ListProvisioningTemplateVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListProvisioningTemplateVersionsResponse`
- **Result**: `Task<ApiResult<ListProvisioningTemplateVersionsResponse, ListProvisioningTemplateVersionsError>> ListProvisioningTemplateVersionsAsResult(ListProvisioningTemplateVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListProvisioningTemplateVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProvisioningTemplateVersionsRequest` | `src/AmazonIotCore/Requests/ProvisioningTemplates/ListProvisioningTemplateVersionsRequest.cs` |
| `ListProvisioningTemplateVersionsResponse` | `src/AmazonIotCore/Models/ListProvisioningTemplateVersionsResponse.cs` |
| `ListProvisioningTemplateVersionsError` | `src/AmazonIotCore/Errors/ListProvisioningTemplateVersionsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListProvisioningTemplates

- **Auth**: `options.Sigv4`
- **Signature**: `ListProvisioningTemplates(ListProvisioningTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListProvisioningTemplatesResponse`
- **Result**: `Task<ApiResult<ListProvisioningTemplatesResponse, ListProvisioningTemplatesError>> ListProvisioningTemplatesAsResult(ListProvisioningTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListProvisioningTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProvisioningTemplatesRequest` | `src/AmazonIotCore/Requests/ProvisioningTemplates/ListProvisioningTemplatesRequest.cs` |
| `ListProvisioningTemplatesResponse` | `src/AmazonIotCore/Models/ListProvisioningTemplatesResponse.cs` |
| `ListProvisioningTemplatesError` | `src/AmazonIotCore/Errors/ListProvisioningTemplatesError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### UpdateProvisioningTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateProvisioningTemplate(UpdateProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateProvisioningTemplateError>> UpdateProvisioningTemplateAsResult(UpdateProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateProvisioningTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingResourceUpdateException([NotNullWhen(true)] out ConflictingResourceUpdateException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateProvisioningTemplateRequest` | `src/AmazonIotCore/Requests/ProvisioningTemplates/UpdateProvisioningTemplateRequest.cs` |
| `ProvisioningTemplatesRequestUpdateProvisioningTemplate` | `src/AmazonIotCore/Models/ProvisioningTemplatesRequestUpdateProvisioningTemplate.cs` |
| `UpdateProvisioningTemplateError` | `src/AmazonIotCore/Errors/UpdateProvisioningTemplateError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ConflictingResourceUpdateException` | `src/AmazonIotCore/Models/ConflictingResourceUpdateException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

