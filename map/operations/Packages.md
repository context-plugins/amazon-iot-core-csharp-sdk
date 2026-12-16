<!-- Generated file — do not edit; regenerated with the SDK. -->

# Packages — operations

Accessor: `client.Packages` · Source: `src/AmazonIotCore/Api/Packages.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePackage

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePackage(CreatePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageName`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `CreatePackageResponse`
- **Result**: `Task<ApiResult<CreatePackageResponse, CreatePackageError>> CreatePackageAsResult(CreatePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePackageError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePackageRequest` | `src/AmazonIotCore/Requests/Packages/CreatePackageRequest.cs` |
| `PackagesRequest` | `src/AmazonIotCore/Models/PackagesRequest.cs` |
| `CreatePackageResponse` | `src/AmazonIotCore/Models/CreatePackageResponse.cs` |
| `CreatePackageError` | `src/AmazonIotCore/Errors/CreatePackageError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonIotCore/Models/ServiceQuotaExceededException.cs` |
| `ConflictException` | `src/AmazonIotCore/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### DeletePackage

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePackage(DeletePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageName`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeletePackageError>> DeletePackageAsResult(DeletePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePackageError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePackageRequest` | `src/AmazonIotCore/Requests/Packages/DeletePackageRequest.cs` |
| `DeletePackageError` | `src/AmazonIotCore/Errors/DeletePackageError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### GetPackage

- **Auth**: `options.Sigv4`
- **Signature**: `GetPackage(GetPackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageName`
- **Returns**: `GetPackageResponse`
- **Result**: `Task<ApiResult<GetPackageResponse, GetPackageError>> GetPackageAsResult(GetPackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPackageError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPackageRequest` | `src/AmazonIotCore/Requests/Packages/GetPackageRequest.cs` |
| `GetPackageResponse` | `src/AmazonIotCore/Models/GetPackageResponse.cs` |
| `GetPackageError` | `src/AmazonIotCore/Errors/GetPackageError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### ListPackages

- **Auth**: `options.Sigv4`
- **Signature**: `ListPackages(ListPackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListPackagesResponse`
- **Result**: `Task<ApiResult<ListPackagesResponse, ListPackagesError>> ListPackagesAsResult(ListPackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPackagesError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPackagesRequest` | `src/AmazonIotCore/Requests/Packages/ListPackagesRequest.cs` |
| `ListPackagesResponse` | `src/AmazonIotCore/Models/ListPackagesResponse.cs` |
| `ListPackagesError` | `src/AmazonIotCore/Errors/ListPackagesError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### UpdatePackage

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePackage(UpdatePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageName`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdatePackageError>> UpdatePackageAsResult(UpdatePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePackageError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePackageRequest` | `src/AmazonIotCore/Requests/Packages/UpdatePackageRequest.cs` |
| `PackagesRequestUpdatePackage` | `src/AmazonIotCore/Models/PackagesRequestUpdatePackage.cs` |
| `UpdatePackageError` | `src/AmazonIotCore/Errors/UpdatePackageError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIotCore/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

