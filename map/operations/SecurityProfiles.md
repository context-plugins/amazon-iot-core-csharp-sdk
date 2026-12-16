<!-- Generated file — do not edit; regenerated with the SDK. -->

# SecurityProfiles — operations

Accessor: `client.SecurityProfiles` · Source: `src/AmazonIotCore/Api/SecurityProfiles.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachSecurityProfile

- **Auth**: `options.Sigv4`
- **Signature**: `AttachSecurityProfile(AttachSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileName`, `SecurityProfileTargetArn`
- **Query params (wire ← C#)**: `securityProfileTargetArn` ← `SecurityProfileTargetArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AttachSecurityProfileError>> AttachSecurityProfileAsResult(AttachSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AttachSecurityProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetVersionConflictException([NotNullWhen(true)] out VersionConflictException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachSecurityProfileRequest` | `src/AmazonIotCore/Requests/SecurityProfiles/AttachSecurityProfileRequest.cs` |
| `AttachSecurityProfileError` | `src/AmazonIotCore/Errors/AttachSecurityProfileError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `VersionConflictException` | `src/AmazonIotCore/Models/VersionConflictException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### CreateSecurityProfile

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSecurityProfile(CreateSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileName`
- **Returns**: `CreateSecurityProfileResponse`
- **Result**: `Task<ApiResult<CreateSecurityProfileResponse, CreateSecurityProfileError>> CreateSecurityProfileAsResult(CreateSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSecurityProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSecurityProfileRequest` | `src/AmazonIotCore/Requests/SecurityProfiles/CreateSecurityProfileRequest.cs` |
| `SecurityProfilesRequest` | `src/AmazonIotCore/Models/SecurityProfilesRequest.cs` |
| `CreateSecurityProfileResponse` | `src/AmazonIotCore/Models/CreateSecurityProfileResponse.cs` |
| `CreateSecurityProfileError` | `src/AmazonIotCore/Errors/CreateSecurityProfileError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DeleteSecurityProfile

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSecurityProfile(DeleteSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileName`
- **Query params (wire ← C#)**: `expectedVersion` ← `ExpectedVersion`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteSecurityProfileError>> DeleteSecurityProfileAsResult(DeleteSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSecurityProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetVersionConflictException([NotNullWhen(true)] out VersionConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSecurityProfileRequest` | `src/AmazonIotCore/Requests/SecurityProfiles/DeleteSecurityProfileRequest.cs` |
| `DeleteSecurityProfileError` | `src/AmazonIotCore/Errors/DeleteSecurityProfileError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `VersionConflictException` | `src/AmazonIotCore/Models/VersionConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DescribeSecurityProfile

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSecurityProfile(DescribeSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileName`
- **Returns**: `DescribeSecurityProfileResponse`
- **Result**: `Task<ApiResult<DescribeSecurityProfileResponse, DescribeSecurityProfileError>> DescribeSecurityProfileAsResult(DescribeSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeSecurityProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSecurityProfileRequest` | `src/AmazonIotCore/Requests/SecurityProfiles/DescribeSecurityProfileRequest.cs` |
| `DescribeSecurityProfileResponse` | `src/AmazonIotCore/Models/DescribeSecurityProfileResponse.cs` |
| `DescribeSecurityProfileError` | `src/AmazonIotCore/Errors/DescribeSecurityProfileError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DetachSecurityProfile

- **Auth**: `options.Sigv4`
- **Signature**: `DetachSecurityProfile(DetachSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileName`, `SecurityProfileTargetArn`
- **Query params (wire ← C#)**: `securityProfileTargetArn` ← `SecurityProfileTargetArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DetachSecurityProfileError>> DetachSecurityProfileAsResult(DetachSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DetachSecurityProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachSecurityProfileRequest` | `src/AmazonIotCore/Requests/SecurityProfiles/DetachSecurityProfileRequest.cs` |
| `DetachSecurityProfileError` | `src/AmazonIotCore/Errors/DetachSecurityProfileError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListSecurityProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `ListSecurityProfiles(ListSecurityProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `dimensionName` ← `DimensionName`, `metricName` ← `MetricName`
- **Returns**: `ListSecurityProfilesResponse`
- **Result**: `Task<ApiResult<ListSecurityProfilesResponse, ListSecurityProfilesError>> ListSecurityProfilesAsResult(ListSecurityProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSecurityProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSecurityProfilesRequest` | `src/AmazonIotCore/Requests/SecurityProfiles/ListSecurityProfilesRequest.cs` |
| `ListSecurityProfilesResponse` | `src/AmazonIotCore/Models/ListSecurityProfilesResponse.cs` |
| `ListSecurityProfilesError` | `src/AmazonIotCore/Errors/ListSecurityProfilesError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListTargetsForSecurityProfile

- **Auth**: `options.Sigv4`
- **Signature**: `ListTargetsForSecurityProfile(ListTargetsForSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListTargetsForSecurityProfileResponse`
- **Result**: `Task<ApiResult<ListTargetsForSecurityProfileResponse, ListTargetsForSecurityProfileError>> ListTargetsForSecurityProfileAsResult(ListTargetsForSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTargetsForSecurityProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTargetsForSecurityProfileRequest` | `src/AmazonIotCore/Requests/SecurityProfiles/ListTargetsForSecurityProfileRequest.cs` |
| `ListTargetsForSecurityProfileResponse` | `src/AmazonIotCore/Models/ListTargetsForSecurityProfileResponse.cs` |
| `ListTargetsForSecurityProfileError` | `src/AmazonIotCore/Errors/ListTargetsForSecurityProfileError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### UpdateSecurityProfile

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSecurityProfile(UpdateSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileName`
- **Query params (wire ← C#)**: `expectedVersion` ← `ExpectedVersion`
- **Returns**: `UpdateSecurityProfileResponse`
- **Result**: `Task<ApiResult<UpdateSecurityProfileResponse, UpdateSecurityProfileError>> UpdateSecurityProfileAsResult(UpdateSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSecurityProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetVersionConflictException([NotNullWhen(true)] out VersionConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSecurityProfileRequest` | `src/AmazonIotCore/Requests/SecurityProfiles/UpdateSecurityProfileRequest.cs` |
| `SecurityProfilesRequestUpdateSecurityProfile` | `src/AmazonIotCore/Models/SecurityProfilesRequestUpdateSecurityProfile.cs` |
| `UpdateSecurityProfileResponse` | `src/AmazonIotCore/Models/UpdateSecurityProfileResponse.cs` |
| `UpdateSecurityProfileError` | `src/AmazonIotCore/Errors/UpdateSecurityProfileError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `VersionConflictException` | `src/AmazonIotCore/Models/VersionConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

