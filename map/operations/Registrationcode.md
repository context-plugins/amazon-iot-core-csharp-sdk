<!-- Generated file — do not edit; regenerated with the SDK. -->

# Registrationcode — operations

Accessor: `client.Registrationcode` · Source: `src/AmazonIotCore/Api/Registrationcode.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteRegistrationCode

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRegistrationCode(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteRegistrationCodeError>> DeleteRegistrationCodeAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRegistrationCodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRegistrationCodeError` | `src/AmazonIotCore/Errors/DeleteRegistrationCodeError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### GetRegistrationCode

- **Auth**: `options.Sigv4`
- **Signature**: `GetRegistrationCode(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetRegistrationCodeResponse`
- **Result**: `Task<ApiResult<GetRegistrationCodeResponse, GetRegistrationCodeError>> GetRegistrationCodeAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRegistrationCodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRegistrationCodeResponse` | `src/AmazonIotCore/Models/GetRegistrationCodeResponse.cs` |
| `GetRegistrationCodeError` | `src/AmazonIotCore/Errors/GetRegistrationCodeError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

