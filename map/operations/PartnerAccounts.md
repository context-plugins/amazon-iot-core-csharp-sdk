<!-- Generated file — do not edit; regenerated with the SDK. -->

# PartnerAccounts — operations

Accessor: `client.PartnerAccounts` · Source: `src/AmazonIotCore/Api/PartnerAccounts.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateAwsAccountWithPartnerAccount

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AssociateAwsAccountWithPartnerAccount(AssociateAwsAccountWithPartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AssociateAwsAccountWithPartnerAccountResponse`
- **Result**: `Task<ApiResult<AssociateAwsAccountWithPartnerAccountResponse, AssociateAwsAccountWithPartnerAccountError>> AssociateAwsAccountWithPartnerAccountAsResult(AssociateAwsAccountWithPartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateAwsAccountWithPartnerAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value)` [409] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateAwsAccountWithPartnerAccountRequest` | `src/AmazonIotCore/Requests/PartnerAccounts/AssociateAwsAccountWithPartnerAccountRequest.cs` |
| `PartnerAccountsRequest` | `src/AmazonIotCore/Models/PartnerAccountsRequest.cs` |
| `AssociateAwsAccountWithPartnerAccountResponse` | `src/AmazonIotCore/Models/AssociateAwsAccountWithPartnerAccountResponse.cs` |
| `AssociateAwsAccountWithPartnerAccountError` | `src/AmazonIotCore/Errors/AssociateAwsAccountWithPartnerAccountError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `AccessDeniedException` | `src/AmazonIotCore/Models/AccessDeniedException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessConflictException` | `src/AmazonIotCore/Models/ApiIotwirelessConflictException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### DisassociateAwsAccountFromPartnerAccount

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateAwsAccountFromPartnerAccount(DisassociateAwsAccountFromPartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PartnerAccountId`, `PartnerType`
- **Query params (wire ← C#)**: `partnerType` ← `PartnerType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateAwsAccountFromPartnerAccountError>> DisassociateAwsAccountFromPartnerAccountAsResult(DisassociateAwsAccountFromPartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateAwsAccountFromPartnerAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateAwsAccountFromPartnerAccountRequest` | `src/AmazonIotCore/Requests/PartnerAccounts/DisassociateAwsAccountFromPartnerAccountRequest.cs` |
| `PartnerType` | `src/AmazonIotCore/Models/Enums/PartnerType.cs` |
| `DisassociateAwsAccountFromPartnerAccountError` | `src/AmazonIotCore/Errors/DisassociateAwsAccountFromPartnerAccountError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### GetPartnerAccount

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPartnerAccount(GetPartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PartnerAccountId`, `PartnerType`
- **Query params (wire ← C#)**: `partnerType` ← `PartnerType`
- **Returns**: `GetPartnerAccountResponse`
- **Result**: `Task<ApiResult<GetPartnerAccountResponse, GetPartnerAccountError>> GetPartnerAccountAsResult(GetPartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPartnerAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPartnerAccountRequest` | `src/AmazonIotCore/Requests/PartnerAccounts/GetPartnerAccountRequest.cs` |
| `PartnerType` | `src/AmazonIotCore/Models/Enums/PartnerType.cs` |
| `GetPartnerAccountResponse` | `src/AmazonIotCore/Models/GetPartnerAccountResponse.cs` |
| `GetPartnerAccountError` | `src/AmazonIotCore/Errors/GetPartnerAccountError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### ListPartnerAccounts

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPartnerAccounts(ListPartnerAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListPartnerAccountsResponse`
- **Result**: `Task<ApiResult<ListPartnerAccountsResponse, ListPartnerAccountsError>> ListPartnerAccountsAsResult(ListPartnerAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPartnerAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPartnerAccountsRequest` | `src/AmazonIotCore/Requests/PartnerAccounts/ListPartnerAccountsRequest.cs` |
| `ListPartnerAccountsResponse` | `src/AmazonIotCore/Models/ListPartnerAccountsResponse.cs` |
| `ListPartnerAccountsError` | `src/AmazonIotCore/Errors/ListPartnerAccountsError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

### UpdatePartnerAccount

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePartnerAccount(UpdatePartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PartnerAccountId`, `PartnerType`
- **Query params (wire ← C#)**: `partnerType` ← `PartnerType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdatePartnerAccountError>> UpdatePartnerAccountAsResult(UpdatePartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePartnerAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value)` [400] · `TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value)` [404] · `TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value)` [429] · `TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePartnerAccountRequest` | `src/AmazonIotCore/Requests/PartnerAccounts/UpdatePartnerAccountRequest.cs` |
| `PartnerType` | `src/AmazonIotCore/Models/Enums/PartnerType.cs` |
| `PartnerAccountsRequestUpdatePartnerAccount` | `src/AmazonIotCore/Models/PartnerAccountsRequestUpdatePartnerAccount.cs` |
| `UpdatePartnerAccountError` | `src/AmazonIotCore/Errors/UpdatePartnerAccountError.cs` |
| `ApiIotwirelessValidationException` | `src/AmazonIotCore/Models/ApiIotwirelessValidationException.cs` |
| `ApiIotwirelessResourceNotFoundException` | `src/AmazonIotCore/Models/ApiIotwirelessResourceNotFoundException.cs` |
| `ApiIotwirelessThrottlingException` | `src/AmazonIotCore/Models/ApiIotwirelessThrottlingException.cs` |
| `ApiIotwirelessInternalServerException` | `src/AmazonIotCore/Models/ApiIotwirelessInternalServerException.cs` |

