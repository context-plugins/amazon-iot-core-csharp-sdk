<!-- Generated file — do not edit; regenerated with the SDK. -->

# Mitigationactions — operations

Accessor: `client.Mitigationactions` · Source: `src/AmazonIotCore/Api/Mitigationactions.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMitigationAction

- **Auth**: `options.Sigv4`
- **Signature**: `CreateMitigationAction(CreateMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ActionName`
- **Returns**: `CreateMitigationActionResponse`
- **Result**: `Task<ApiResult<CreateMitigationActionResponse, CreateMitigationActionError>> CreateMitigationActionAsResult(CreateMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateMitigationActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMitigationActionRequest` | `src/AmazonIotCore/Requests/Mitigationactions/CreateMitigationActionRequest.cs` |
| `MitigationactionsActionsRequest` | `src/AmazonIotCore/Models/MitigationactionsActionsRequest.cs` |
| `CreateMitigationActionResponse` | `src/AmazonIotCore/Models/CreateMitigationActionResponse.cs` |
| `CreateMitigationActionError` | `src/AmazonIotCore/Errors/CreateMitigationActionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DeleteMitigationAction

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMitigationAction(DeleteMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ActionName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteMitigationActionError>> DeleteMitigationActionAsResult(DeleteMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteMitigationActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMitigationActionRequest` | `src/AmazonIotCore/Requests/Mitigationactions/DeleteMitigationActionRequest.cs` |
| `DeleteMitigationActionError` | `src/AmazonIotCore/Errors/DeleteMitigationActionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DescribeMitigationAction

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMitigationAction(DescribeMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ActionName`
- **Returns**: `DescribeMitigationActionResponse`
- **Result**: `Task<ApiResult<DescribeMitigationActionResponse, DescribeMitigationActionError>> DescribeMitigationActionAsResult(DescribeMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeMitigationActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMitigationActionRequest` | `src/AmazonIotCore/Requests/Mitigationactions/DescribeMitigationActionRequest.cs` |
| `DescribeMitigationActionResponse` | `src/AmazonIotCore/Models/DescribeMitigationActionResponse.cs` |
| `DescribeMitigationActionError` | `src/AmazonIotCore/Errors/DescribeMitigationActionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListMitigationActions

- **Auth**: `options.Sigv4`
- **Signature**: `ListMitigationActions(ListMitigationActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `actionType` ← `ActionType`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListMitigationActionsResponse`
- **Result**: `Task<ApiResult<ListMitigationActionsResponse, ListMitigationActionsError>> ListMitigationActionsAsResult(ListMitigationActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMitigationActionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMitigationActionsRequest` | `src/AmazonIotCore/Requests/Mitigationactions/ListMitigationActionsRequest.cs` |
| `ActionTypeListMitigationActions` | `src/AmazonIotCore/Models/Enums/ActionTypeListMitigationActions.cs` |
| `ListMitigationActionsResponse` | `src/AmazonIotCore/Models/ListMitigationActionsResponse.cs` |
| `ListMitigationActionsError` | `src/AmazonIotCore/Errors/ListMitigationActionsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### UpdateMitigationAction

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateMitigationAction(UpdateMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ActionName`
- **Returns**: `UpdateMitigationActionResponse`
- **Result**: `Task<ApiResult<UpdateMitigationActionResponse, UpdateMitigationActionError>> UpdateMitigationActionAsResult(UpdateMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateMitigationActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMitigationActionRequest` | `src/AmazonIotCore/Requests/Mitigationactions/UpdateMitigationActionRequest.cs` |
| `MitigationactionsActionsRequestUpdateMitigationAction` | `src/AmazonIotCore/Models/MitigationactionsActionsRequestUpdateMitigationAction.cs` |
| `UpdateMitigationActionResponse` | `src/AmazonIotCore/Models/UpdateMitigationActionResponse.cs` |
| `UpdateMitigationActionError` | `src/AmazonIotCore/Errors/UpdateMitigationActionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

