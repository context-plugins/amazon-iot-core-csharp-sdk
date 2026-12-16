<!-- Generated file — do not edit; regenerated with the SDK. -->

# EventConfigurations — operations

Accessor: `client.EventConfigurations` · Source: `src/AmazonIotCore/Api/EventConfigurations.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeEventConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEventConfigurations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeEventConfigurationsResponse`
- **Result**: `Task<ApiResult<DescribeEventConfigurationsResponse, DescribeEventConfigurationsError>> DescribeEventConfigurationsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeEventConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEventConfigurationsResponse` | `src/AmazonIotCore/Models/DescribeEventConfigurationsResponse.cs` |
| `DescribeEventConfigurationsError` | `src/AmazonIotCore/Errors/DescribeEventConfigurationsError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### GetResourceEventConfiguration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetResourceEventConfiguration(GetResourceEventConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`, `IdentifierType`
- **Query params (wire ← C#)**: `identifierType` ← `IdentifierType`, `partnerType` ← `PartnerType`
- **Returns**: `GetResourceEventConfigurationResponse`
- **Result**: `Task<ApiResult<GetResourceEventConfigurationResponse, GetResourceEventConfigurationError>> GetResourceEventConfigurationAsResult(GetResourceEventConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetResourceEventConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourceEventConfigurationRequest` | `src/AmazonIotCore/Requests/EventConfigurations/GetResourceEventConfigurationRequest.cs` |
| `IdentifierType` | `src/AmazonIotCore/Models/Enums/IdentifierType.cs` |
| `PartnerType` | `src/AmazonIotCore/Models/Enums/PartnerType.cs` |
| `GetResourceEventConfigurationResponse` | `src/AmazonIotCore/Models/GetResourceEventConfigurationResponse.cs` |
| `GetResourceEventConfigurationError` | `src/AmazonIotCore/Errors/GetResourceEventConfigurationError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### UpdateEventConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEventConfigurations(UpdateEventConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateEventConfigurationsError>> UpdateEventConfigurationsAsResult(UpdateEventConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateEventConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEventConfigurationsRequest` | `src/AmazonIotCore/Requests/EventConfigurations/UpdateEventConfigurationsRequest.cs` |
| `EventConfigurationsRequest` | `src/AmazonIotCore/Models/EventConfigurationsRequest.cs` |
| `UpdateEventConfigurationsError` | `src/AmazonIotCore/Errors/UpdateEventConfigurationsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### UpdateResourceEventConfiguration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateResourceEventConfiguration(UpdateResourceEventConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identifier`, `IdentifierType`
- **Query params (wire ← C#)**: `identifierType` ← `IdentifierType`, `partnerType` ← `PartnerType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateResourceEventConfigurationError>> UpdateResourceEventConfigurationAsResult(UpdateResourceEventConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateResourceEventConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateResourceEventConfigurationRequest` | `src/AmazonIotCore/Requests/EventConfigurations/UpdateResourceEventConfigurationRequest.cs` |
| `IdentifierType` | `src/AmazonIotCore/Models/Enums/IdentifierType.cs` |
| `PartnerType` | `src/AmazonIotCore/Models/Enums/PartnerType.cs` |
| `GetResourceEventConfigurationResponse` | `src/AmazonIotCore/Models/GetResourceEventConfigurationResponse.cs` |
| `UpdateResourceEventConfigurationError` | `src/AmazonIotCore/Errors/UpdateResourceEventConfigurationError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

