<!-- Generated file — do not edit; regenerated with the SDK. -->

# Versions — operations

Accessor: `client.Versions` · Source: `src/AmazonIotCore/Api/Versions.cs` · 14 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePackageVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePackageVersion(CreatePackageVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageName`, `VersionName`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `CreatePackageVersionResponse`
- **Result**: `Task<ApiResult<CreatePackageVersionResponse, CreatePackageVersionError>> CreatePackageVersionAsResult(CreatePackageVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePackageVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePackageVersionRequest` | `src/AmazonIotCore/Requests/Versions/CreatePackageVersionRequest.cs` |
| `PackagesVersionsRequest` | `src/AmazonIotCore/Models/PackagesVersionsRequest.cs` |
| `CreatePackageVersionResponse` | `src/AmazonIotCore/Models/CreatePackageVersionResponse.cs` |
| `CreatePackageVersionError` | `src/AmazonIotCore/Errors/CreatePackageVersionError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonIotCore/Models/ServiceQuotaExceededException.cs` |
| `ConflictException` | `src/AmazonIotCore/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### CreatePolicyVersion2

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePolicyVersion2(CreatePolicyVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`
- **Query params (wire ← C#)**: `setAsDefault` ← `SetAsDefault`
- **Returns**: `CreatePolicyVersionResponse`
- **Result**: `Task<ApiResult<CreatePolicyVersionResponse, CreatePolicyVersion2Error>> CreatePolicyVersion2AsResult(CreatePolicyVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePolicyVersion2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetVersionsLimitExceededException([NotNullWhen(true)] out VersionsLimitExceededException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePolicyVersion2Request` | `src/AmazonIotCore/Requests/Versions/CreatePolicyVersion2Request.cs` |
| `PoliciesVersionRequest` | `src/AmazonIotCore/Models/PoliciesVersionRequest.cs` |
| `CreatePolicyVersionResponse` | `src/AmazonIotCore/Models/CreatePolicyVersionResponse.cs` |
| `CreatePolicyVersion2Error` | `src/AmazonIotCore/Errors/CreatePolicyVersion2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `VersionsLimitExceededException` | `src/AmazonIotCore/Models/VersionsLimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### CreateProvisioningTemplateVersion2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateProvisioningTemplateVersion2(CreateProvisioningTemplateVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`
- **Query params (wire ← C#)**: `setAsDefault` ← `SetAsDefault`
- **Returns**: `CreateProvisioningTemplateVersionResponse`
- **Result**: `Task<ApiResult<CreateProvisioningTemplateVersionResponse, CreateProvisioningTemplateVersion2Error>> CreateProvisioningTemplateVersion2AsResult(CreateProvisioningTemplateVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateProvisioningTemplateVersion2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingResourceUpdateException([NotNullWhen(true)] out ConflictingResourceUpdateException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProvisioningTemplateVersion2Request` | `src/AmazonIotCore/Requests/Versions/CreateProvisioningTemplateVersion2Request.cs` |
| `ProvisioningTemplatesVersionsRequest` | `src/AmazonIotCore/Models/ProvisioningTemplatesVersionsRequest.cs` |
| `CreateProvisioningTemplateVersionResponse` | `src/AmazonIotCore/Models/CreateProvisioningTemplateVersionResponse.cs` |
| `CreateProvisioningTemplateVersion2Error` | `src/AmazonIotCore/Errors/CreateProvisioningTemplateVersion2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ConflictingResourceUpdateException` | `src/AmazonIotCore/Models/ConflictingResourceUpdateException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DeletePackageVersion

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePackageVersion(DeletePackageVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageName`, `VersionName`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeletePackageVersionError>> DeletePackageVersionAsResult(DeletePackageVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePackageVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePackageVersionRequest` | `src/AmazonIotCore/Requests/Versions/DeletePackageVersionRequest.cs` |
| `DeletePackageVersionError` | `src/AmazonIotCore/Errors/DeletePackageVersionError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### DeletePolicyVersion2

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePolicyVersion2(DeletePolicyVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`, `PolicyVersionId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeletePolicyVersion2Error>> DeletePolicyVersion2AsResult(DeletePolicyVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePolicyVersion2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDeleteConflictException([NotNullWhen(true)] out DeleteConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePolicyVersion2Request` | `src/AmazonIotCore/Requests/Versions/DeletePolicyVersion2Request.cs` |
| `DeletePolicyVersion2Error` | `src/AmazonIotCore/Errors/DeletePolicyVersion2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `DeleteConflictException` | `src/AmazonIotCore/Models/DeleteConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DeleteProvisioningTemplateVersion2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteProvisioningTemplateVersion2(DeleteProvisioningTemplateVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`, `VersionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteProvisioningTemplateVersion2Error>> DeleteProvisioningTemplateVersion2AsResult(DeleteProvisioningTemplateVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteProvisioningTemplateVersion2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictingResourceUpdateException([NotNullWhen(true)] out ConflictingResourceUpdateException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteProvisioningTemplateVersion2Request` | `src/AmazonIotCore/Requests/Versions/DeleteProvisioningTemplateVersion2Request.cs` |
| `DeleteProvisioningTemplateVersion2Error` | `src/AmazonIotCore/Errors/DeleteProvisioningTemplateVersion2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ConflictingResourceUpdateException` | `src/AmazonIotCore/Models/ConflictingResourceUpdateException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DescribeProvisioningTemplateVersion2

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeProvisioningTemplateVersion2(DescribeProvisioningTemplateVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`, `VersionId`
- **Returns**: `DescribeProvisioningTemplateVersionResponse`
- **Result**: `Task<ApiResult<DescribeProvisioningTemplateVersionResponse, DescribeProvisioningTemplateVersion2Error>> DescribeProvisioningTemplateVersion2AsResult(DescribeProvisioningTemplateVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeProvisioningTemplateVersion2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeProvisioningTemplateVersion2Request` | `src/AmazonIotCore/Requests/Versions/DescribeProvisioningTemplateVersion2Request.cs` |
| `DescribeProvisioningTemplateVersionResponse` | `src/AmazonIotCore/Models/DescribeProvisioningTemplateVersionResponse.cs` |
| `DescribeProvisioningTemplateVersion2Error` | `src/AmazonIotCore/Errors/DescribeProvisioningTemplateVersion2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### GetPackageVersion

- **Auth**: `options.Sigv4`
- **Signature**: `GetPackageVersion(GetPackageVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageName`, `VersionName`
- **Returns**: `GetPackageVersionResponse`
- **Result**: `Task<ApiResult<GetPackageVersionResponse, GetPackageVersionError>> GetPackageVersionAsResult(GetPackageVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPackageVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPackageVersionRequest` | `src/AmazonIotCore/Requests/Versions/GetPackageVersionRequest.cs` |
| `GetPackageVersionResponse` | `src/AmazonIotCore/Models/GetPackageVersionResponse.cs` |
| `GetPackageVersionError` | `src/AmazonIotCore/Errors/GetPackageVersionError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### GetPolicyVersion2

- **Auth**: `options.Sigv4`
- **Signature**: `GetPolicyVersion2(GetPolicyVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`, `PolicyVersionId`
- **Returns**: `GetPolicyVersionResponse`
- **Result**: `Task<ApiResult<GetPolicyVersionResponse, GetPolicyVersion2Error>> GetPolicyVersion2AsResult(GetPolicyVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPolicyVersion2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolicyVersion2Request` | `src/AmazonIotCore/Requests/Versions/GetPolicyVersion2Request.cs` |
| `GetPolicyVersionResponse` | `src/AmazonIotCore/Models/GetPolicyVersionResponse.cs` |
| `GetPolicyVersion2Error` | `src/AmazonIotCore/Errors/GetPolicyVersion2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListPackageVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListPackageVersions(ListPackageVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageName`
- **Query params (wire ← C#)**: `status` ← `Status`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListPackageVersionsResponse`
- **Result**: `Task<ApiResult<ListPackageVersionsResponse, ListPackageVersionsError>> ListPackageVersionsAsResult(ListPackageVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPackageVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPackageVersionsRequest` | `src/AmazonIotCore/Requests/Versions/ListPackageVersionsRequest.cs` |
| `StatusListPackageVersions` | `src/AmazonIotCore/Models/Enums/StatusListPackageVersions.cs` |
| `ListPackageVersionsResponse` | `src/AmazonIotCore/Models/ListPackageVersionsResponse.cs` |
| `ListPackageVersionsError` | `src/AmazonIotCore/Errors/ListPackageVersionsError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### ListPolicyVersions2

- **Auth**: `options.Sigv4`
- **Signature**: `ListPolicyVersions2(ListPolicyVersions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`
- **Returns**: `ListPolicyVersionsResponse`
- **Result**: `Task<ApiResult<ListPolicyVersionsResponse, ListPolicyVersions2Error>> ListPolicyVersions2AsResult(ListPolicyVersions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPolicyVersions2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPolicyVersions2Request` | `src/AmazonIotCore/Requests/Versions/ListPolicyVersions2Request.cs` |
| `ListPolicyVersionsResponse` | `src/AmazonIotCore/Models/ListPolicyVersionsResponse.cs` |
| `ListPolicyVersions2Error` | `src/AmazonIotCore/Errors/ListPolicyVersions2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListProvisioningTemplateVersions2

- **Auth**: `options.Sigv4`
- **Signature**: `ListProvisioningTemplateVersions2(ListProvisioningTemplateVersions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListProvisioningTemplateVersionsResponse`
- **Result**: `Task<ApiResult<ListProvisioningTemplateVersionsResponse, ListProvisioningTemplateVersions2Error>> ListProvisioningTemplateVersions2AsResult(ListProvisioningTemplateVersions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListProvisioningTemplateVersions2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProvisioningTemplateVersions2Request` | `src/AmazonIotCore/Requests/Versions/ListProvisioningTemplateVersions2Request.cs` |
| `ListProvisioningTemplateVersionsResponse` | `src/AmazonIotCore/Models/ListProvisioningTemplateVersionsResponse.cs` |
| `ListProvisioningTemplateVersions2Error` | `src/AmazonIotCore/Errors/ListProvisioningTemplateVersions2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### SetDefaultPolicyVersion2

- **Auth**: `options.Sigv4`
- **Signature**: `SetDefaultPolicyVersion2(SetDefaultPolicyVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`, `PolicyVersionId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, SetDefaultPolicyVersion2Error>> SetDefaultPolicyVersion2AsResult(SetDefaultPolicyVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SetDefaultPolicyVersion2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetDefaultPolicyVersion2Request` | `src/AmazonIotCore/Requests/Versions/SetDefaultPolicyVersion2Request.cs` |
| `SetDefaultPolicyVersion2Error` | `src/AmazonIotCore/Errors/SetDefaultPolicyVersion2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### UpdatePackageVersion

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePackageVersion(UpdatePackageVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageName`, `VersionName`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdatePackageVersionError>> UpdatePackageVersionAsResult(UpdatePackageVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePackageVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePackageVersionRequest` | `src/AmazonIotCore/Requests/Versions/UpdatePackageVersionRequest.cs` |
| `PackagesVersionsRequestUpdatePackageVersion` | `src/AmazonIotCore/Models/PackagesVersionsRequestUpdatePackageVersion.cs` |
| `UpdatePackageVersionError` | `src/AmazonIotCore/Errors/UpdatePackageVersionError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIotCore/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

