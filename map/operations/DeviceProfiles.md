<!-- Generated file — do not edit; regenerated with the SDK. -->

# DeviceProfiles — operations

Accessor: `client.DeviceProfiles` · Source: `src/AmazonIotCore/Api/DeviceProfiles.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDeviceProfile

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateDeviceProfile(CreateDeviceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateDeviceProfileResponse`
- **Result**: `Task<ApiResult<CreateDeviceProfileResponse, CreateDeviceProfileError>> CreateDeviceProfileAsResult(CreateDeviceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDeviceProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDeviceProfileRequest` | `src/AmazonIotCore/Requests/DeviceProfiles/CreateDeviceProfileRequest.cs` |
| `DeviceProfilesRequest` | `src/AmazonIotCore/Models/DeviceProfilesRequest.cs` |
| `CreateDeviceProfileResponse` | `src/AmazonIotCore/Models/CreateDeviceProfileResponse.cs` |
| `CreateDeviceProfileError` | `src/AmazonIotCore/Errors/CreateDeviceProfileError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### DeleteDeviceProfile

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDeviceProfile(DeleteDeviceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteDeviceProfileError>> DeleteDeviceProfileAsResult(DeleteDeviceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDeviceProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDeviceProfileRequest` | `src/AmazonIotCore/Requests/DeviceProfiles/DeleteDeviceProfileRequest.cs` |
| `DeleteDeviceProfileError` | `src/AmazonIotCore/Errors/DeleteDeviceProfileError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### GetDeviceProfile

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDeviceProfile(GetDeviceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GetDeviceProfileResponse`
- **Result**: `Task<ApiResult<GetDeviceProfileResponse, GetDeviceProfileError>> GetDeviceProfileAsResult(GetDeviceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDeviceProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeviceProfileRequest` | `src/AmazonIotCore/Requests/DeviceProfiles/GetDeviceProfileRequest.cs` |
| `GetDeviceProfileResponse` | `src/AmazonIotCore/Models/GetDeviceProfileResponse.cs` |
| `GetDeviceProfileError` | `src/AmazonIotCore/Errors/GetDeviceProfileError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### ListDeviceProfiles

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDeviceProfiles(ListDeviceProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `deviceProfileType` ← `DeviceProfileType`
- **Returns**: `ListDeviceProfilesResponse`
- **Result**: `Task<ApiResult<ListDeviceProfilesResponse, ListDeviceProfilesError>> ListDeviceProfilesAsResult(ListDeviceProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDeviceProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDeviceProfilesRequest` | `src/AmazonIotCore/Requests/DeviceProfiles/ListDeviceProfilesRequest.cs` |
| `DeviceProfileType` | `src/AmazonIotCore/Models/Enums/DeviceProfileType.cs` |
| `ListDeviceProfilesResponse` | `src/AmazonIotCore/Models/ListDeviceProfilesResponse.cs` |
| `ListDeviceProfilesError` | `src/AmazonIotCore/Errors/ListDeviceProfilesError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

