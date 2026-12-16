<!-- Generated file — do not edit; regenerated with the SDK. -->

# CertificateProviders — operations

Accessor: `client.CertificateProviders` · Source: `src/AmazonIotCore/Api/CertificateProviders.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCertificateProvider

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCertificateProvider(CreateCertificateProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateProviderName`
- **Returns**: `CreateCertificateProviderResponse`
- **Result**: `Task<ApiResult<CreateCertificateProviderResponse, CreateCertificateProviderError>> CreateCertificateProviderAsResult(CreateCertificateProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCertificateProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCertificateProviderRequest` | `src/AmazonIotCore/Requests/CertificateProviders/CreateCertificateProviderRequest.cs` |
| `CertificateProvidersRequest` | `src/AmazonIotCore/Models/CertificateProvidersRequest.cs` |
| `CreateCertificateProviderResponse` | `src/AmazonIotCore/Models/CreateCertificateProviderResponse.cs` |
| `CreateCertificateProviderError` | `src/AmazonIotCore/Errors/CreateCertificateProviderError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DeleteCertificateProvider

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCertificateProvider(DeleteCertificateProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateProviderName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteCertificateProviderError>> DeleteCertificateProviderAsResult(DeleteCertificateProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCertificateProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDeleteConflictException([NotNullWhen(true)] out DeleteConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCertificateProviderRequest` | `src/AmazonIotCore/Requests/CertificateProviders/DeleteCertificateProviderRequest.cs` |
| `DeleteCertificateProviderError` | `src/AmazonIotCore/Errors/DeleteCertificateProviderError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `DeleteConflictException` | `src/AmazonIotCore/Models/DeleteConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DescribeCertificateProvider

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCertificateProvider(DescribeCertificateProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateProviderName`
- **Returns**: `DescribeCertificateProviderResponse`
- **Result**: `Task<ApiResult<DescribeCertificateProviderResponse, DescribeCertificateProviderError>> DescribeCertificateProviderAsResult(DescribeCertificateProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCertificateProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCertificateProviderRequest` | `src/AmazonIotCore/Requests/CertificateProviders/DescribeCertificateProviderRequest.cs` |
| `DescribeCertificateProviderResponse` | `src/AmazonIotCore/Models/DescribeCertificateProviderResponse.cs` |
| `DescribeCertificateProviderError` | `src/AmazonIotCore/Errors/DescribeCertificateProviderError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListCertificateProviders

- **Auth**: `options.Sigv4`
- **Signature**: `ListCertificateProviders(ListCertificateProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `isAscendingOrder` ← `IsAscendingOrder`
- **Returns**: `ListCertificateProvidersResponse`
- **Result**: `Task<ApiResult<ListCertificateProvidersResponse, ListCertificateProvidersError>> ListCertificateProvidersAsResult(ListCertificateProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCertificateProvidersError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCertificateProvidersRequest` | `src/AmazonIotCore/Requests/CertificateProviders/ListCertificateProvidersRequest.cs` |
| `ListCertificateProvidersResponse` | `src/AmazonIotCore/Models/ListCertificateProvidersResponse.cs` |
| `ListCertificateProvidersError` | `src/AmazonIotCore/Errors/ListCertificateProvidersError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### UpdateCertificateProvider

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCertificateProvider(UpdateCertificateProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateProviderName`
- **Returns**: `UpdateCertificateProviderResponse`
- **Result**: `Task<ApiResult<UpdateCertificateProviderResponse, UpdateCertificateProviderError>> UpdateCertificateProviderAsResult(UpdateCertificateProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCertificateProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCertificateProviderRequest` | `src/AmazonIotCore/Requests/CertificateProviders/UpdateCertificateProviderRequest.cs` |
| `CertificateProvidersRequestUpdateCertificateProvider` | `src/AmazonIotCore/Models/CertificateProvidersRequestUpdateCertificateProvider.cs` |
| `UpdateCertificateProviderResponse` | `src/AmazonIotCore/Models/UpdateCertificateProviderResponse.cs` |
| `UpdateCertificateProviderError` | `src/AmazonIotCore/Errors/UpdateCertificateProviderError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

