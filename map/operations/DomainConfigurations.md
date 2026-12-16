<!-- Generated file — do not edit; regenerated with the SDK. -->

# DomainConfigurations — operations

Accessor: `client.DomainConfigurations` · Source: `src/AmazonIotCore/Api/DomainConfigurations.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDomainConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDomainConfiguration(CreateDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainConfigurationName`
- **Returns**: `CreateDomainConfigurationResponse`
- **Result**: `Task<ApiResult<CreateDomainConfigurationResponse, CreateDomainConfigurationError>> CreateDomainConfigurationAsResult(CreateDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDomainConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetCertificateValidationException([NotNullWhen(true)] out CertificateValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDomainConfigurationRequest` | `src/AmazonIotCore/Requests/DomainConfigurations/CreateDomainConfigurationRequest.cs` |
| `DomainConfigurationsRequest` | `src/AmazonIotCore/Models/DomainConfigurationsRequest.cs` |
| `CreateDomainConfigurationResponse` | `src/AmazonIotCore/Models/CreateDomainConfigurationResponse.cs` |
| `CreateDomainConfigurationError` | `src/AmazonIotCore/Errors/CreateDomainConfigurationError.cs` |
| `CertificateValidationException` | `src/AmazonIotCore/Models/CertificateValidationException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DeleteDomainConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDomainConfiguration(DeleteDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainConfigurationName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteDomainConfigurationError>> DeleteDomainConfigurationAsResult(DeleteDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDomainConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDomainConfigurationRequest` | `src/AmazonIotCore/Requests/DomainConfigurations/DeleteDomainConfigurationRequest.cs` |
| `DeleteDomainConfigurationError` | `src/AmazonIotCore/Errors/DeleteDomainConfigurationError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DescribeDomainConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDomainConfiguration(DescribeDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainConfigurationName`
- **Returns**: `DescribeDomainConfigurationResponse`
- **Result**: `Task<ApiResult<DescribeDomainConfigurationResponse, DescribeDomainConfigurationError>> DescribeDomainConfigurationAsResult(DescribeDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDomainConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDomainConfigurationRequest` | `src/AmazonIotCore/Requests/DomainConfigurations/DescribeDomainConfigurationRequest.cs` |
| `DescribeDomainConfigurationResponse` | `src/AmazonIotCore/Models/DescribeDomainConfigurationResponse.cs` |
| `DescribeDomainConfigurationError` | `src/AmazonIotCore/Errors/DescribeDomainConfigurationError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListDomainConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `ListDomainConfigurations(ListDomainConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `marker` ← `Marker`, `pageSize` ← `PageSize`, `serviceType` ← `ServiceType`
- **Returns**: `ListDomainConfigurationsResponse`
- **Result**: `Task<ApiResult<ListDomainConfigurationsResponse, ListDomainConfigurationsError>> ListDomainConfigurationsAsResult(ListDomainConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDomainConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDomainConfigurationsRequest` | `src/AmazonIotCore/Requests/DomainConfigurations/ListDomainConfigurationsRequest.cs` |
| `ServiceTypeListDomainConfigurations` | `src/AmazonIotCore/Models/Enums/ServiceTypeListDomainConfigurations.cs` |
| `ListDomainConfigurationsResponse` | `src/AmazonIotCore/Models/ListDomainConfigurationsResponse.cs` |
| `ListDomainConfigurationsError` | `src/AmazonIotCore/Errors/ListDomainConfigurationsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### UpdateDomainConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDomainConfiguration(UpdateDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainConfigurationName`
- **Returns**: `UpdateDomainConfigurationResponse`
- **Result**: `Task<ApiResult<UpdateDomainConfigurationResponse, UpdateDomainConfigurationError>> UpdateDomainConfigurationAsResult(UpdateDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDomainConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetCertificateValidationException([NotNullWhen(true)] out CertificateValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDomainConfigurationRequest` | `src/AmazonIotCore/Requests/DomainConfigurations/UpdateDomainConfigurationRequest.cs` |
| `DomainConfigurationsRequestUpdateDomainConfiguration` | `src/AmazonIotCore/Models/DomainConfigurationsRequestUpdateDomainConfiguration.cs` |
| `UpdateDomainConfigurationResponse` | `src/AmazonIotCore/Models/UpdateDomainConfigurationResponse.cs` |
| `UpdateDomainConfigurationError` | `src/AmazonIotCore/Errors/UpdateDomainConfigurationError.cs` |
| `CertificateValidationException` | `src/AmazonIotCore/Models/CertificateValidationException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

