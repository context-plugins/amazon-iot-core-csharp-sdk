<!-- Generated file — do not edit; regenerated with the SDK. -->

# Audit — operations

Accessor: `client.Audit` · Source: `src/AmazonIotCore/Api/Audit.cs` · 25 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelAuditMitigationActionsTask

- **Auth**: `options.Sigv4`
- **Signature**: `CancelAuditMitigationActionsTask(CancelAuditMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CancelAuditMitigationActionsTaskError>> CancelAuditMitigationActionsTaskAsResult(CancelAuditMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelAuditMitigationActionsTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelAuditMitigationActionsTaskRequest` | `src/AmazonIotCore/Requests/Audit/CancelAuditMitigationActionsTaskRequest.cs` |
| `CancelAuditMitigationActionsTaskError` | `src/AmazonIotCore/Errors/CancelAuditMitigationActionsTaskError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### CancelAuditTask

- **Auth**: `options.Sigv4`
- **Signature**: `CancelAuditTask(CancelAuditTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CancelAuditTaskError>> CancelAuditTaskAsResult(CancelAuditTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelAuditTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelAuditTaskRequest` | `src/AmazonIotCore/Requests/Audit/CancelAuditTaskRequest.cs` |
| `CancelAuditTaskError` | `src/AmazonIotCore/Errors/CancelAuditTaskError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### CreateAuditSuppression

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAuditSuppression(CreateAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CreateAuditSuppressionError>> CreateAuditSuppressionAsResult(CreateAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAuditSuppressionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAuditSuppressionRequest` | `src/AmazonIotCore/Requests/Audit/CreateAuditSuppressionRequest.cs` |
| `AuditSuppressionsCreateRequest` | `src/AmazonIotCore/Models/AuditSuppressionsCreateRequest.cs` |
| `CreateAuditSuppressionError` | `src/AmazonIotCore/Errors/CreateAuditSuppressionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### CreateScheduledAudit

- **Auth**: `options.Sigv4`
- **Signature**: `CreateScheduledAudit(CreateScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScheduledAuditName`
- **Returns**: `CreateScheduledAuditResponse`
- **Result**: `Task<ApiResult<CreateScheduledAuditResponse, CreateScheduledAuditError>> CreateScheduledAuditAsResult(CreateScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateScheduledAuditError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateScheduledAuditRequest` | `src/AmazonIotCore/Requests/Audit/CreateScheduledAuditRequest.cs` |
| `AuditScheduledauditsRequest` | `src/AmazonIotCore/Models/AuditScheduledauditsRequest.cs` |
| `CreateScheduledAuditResponse` | `src/AmazonIotCore/Models/CreateScheduledAuditResponse.cs` |
| `CreateScheduledAuditError` | `src/AmazonIotCore/Errors/CreateScheduledAuditError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DeleteAccountAuditConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAccountAuditConfiguration(DeleteAccountAuditConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `deleteScheduledAudits` ← `DeleteScheduledAudits`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteAccountAuditConfigurationError>> DeleteAccountAuditConfigurationAsResult(DeleteAccountAuditConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAccountAuditConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccountAuditConfigurationRequest` | `src/AmazonIotCore/Requests/Audit/DeleteAccountAuditConfigurationRequest.cs` |
| `DeleteAccountAuditConfigurationError` | `src/AmazonIotCore/Errors/DeleteAccountAuditConfigurationError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DeleteAuditSuppression

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAuditSuppression(DeleteAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteAuditSuppressionError>> DeleteAuditSuppressionAsResult(DeleteAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAuditSuppressionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAuditSuppressionRequest` | `src/AmazonIotCore/Requests/Audit/DeleteAuditSuppressionRequest.cs` |
| `AuditSuppressionsDeleteRequest` | `src/AmazonIotCore/Models/AuditSuppressionsDeleteRequest.cs` |
| `DeleteAuditSuppressionError` | `src/AmazonIotCore/Errors/DeleteAuditSuppressionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DeleteScheduledAudit

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteScheduledAudit(DeleteScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScheduledAuditName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteScheduledAuditError>> DeleteScheduledAuditAsResult(DeleteScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteScheduledAuditError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteScheduledAuditRequest` | `src/AmazonIotCore/Requests/Audit/DeleteScheduledAuditRequest.cs` |
| `DeleteScheduledAuditError` | `src/AmazonIotCore/Errors/DeleteScheduledAuditError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DescribeAccountAuditConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAccountAuditConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeAccountAuditConfigurationResponse`
- **Result**: `Task<ApiResult<DescribeAccountAuditConfigurationResponse, DescribeAccountAuditConfigurationError>> DescribeAccountAuditConfigurationAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAccountAuditConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAccountAuditConfigurationResponse` | `src/AmazonIotCore/Models/DescribeAccountAuditConfigurationResponse.cs` |
| `DescribeAccountAuditConfigurationError` | `src/AmazonIotCore/Errors/DescribeAccountAuditConfigurationError.cs` |
| `ThrottlingException` | `src/AmazonIotCore/Models/ThrottlingException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DescribeAuditFinding

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAuditFinding(DescribeAuditFindingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FindingId`
- **Returns**: `DescribeAuditFindingResponse`
- **Result**: `Task<ApiResult<DescribeAuditFindingResponse, DescribeAuditFindingError>> DescribeAuditFindingAsResult(DescribeAuditFindingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAuditFindingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAuditFindingRequest` | `src/AmazonIotCore/Requests/Audit/DescribeAuditFindingRequest.cs` |
| `DescribeAuditFindingResponse` | `src/AmazonIotCore/Models/DescribeAuditFindingResponse.cs` |
| `DescribeAuditFindingError` | `src/AmazonIotCore/Errors/DescribeAuditFindingError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DescribeAuditMitigationActionsTask

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAuditMitigationActionsTask(DescribeAuditMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `DescribeAuditMitigationActionsTaskResponse`
- **Result**: `Task<ApiResult<DescribeAuditMitigationActionsTaskResponse, DescribeAuditMitigationActionsTaskError>> DescribeAuditMitigationActionsTaskAsResult(DescribeAuditMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAuditMitigationActionsTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAuditMitigationActionsTaskRequest` | `src/AmazonIotCore/Requests/Audit/DescribeAuditMitigationActionsTaskRequest.cs` |
| `DescribeAuditMitigationActionsTaskResponse` | `src/AmazonIotCore/Models/DescribeAuditMitigationActionsTaskResponse.cs` |
| `DescribeAuditMitigationActionsTaskError` | `src/AmazonIotCore/Errors/DescribeAuditMitigationActionsTaskError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DescribeAuditSuppression

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAuditSuppression(DescribeAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeAuditSuppressionResponse`
- **Result**: `Task<ApiResult<DescribeAuditSuppressionResponse, DescribeAuditSuppressionError>> DescribeAuditSuppressionAsResult(DescribeAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAuditSuppressionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAuditSuppressionRequest` | `src/AmazonIotCore/Requests/Audit/DescribeAuditSuppressionRequest.cs` |
| `AuditSuppressionsDescribeRequest` | `src/AmazonIotCore/Models/AuditSuppressionsDescribeRequest.cs` |
| `DescribeAuditSuppressionResponse` | `src/AmazonIotCore/Models/DescribeAuditSuppressionResponse.cs` |
| `DescribeAuditSuppressionError` | `src/AmazonIotCore/Errors/DescribeAuditSuppressionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DescribeAuditTask

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAuditTask(DescribeAuditTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `DescribeAuditTaskResponse`
- **Result**: `Task<ApiResult<DescribeAuditTaskResponse, DescribeAuditTaskError>> DescribeAuditTaskAsResult(DescribeAuditTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAuditTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAuditTaskRequest` | `src/AmazonIotCore/Requests/Audit/DescribeAuditTaskRequest.cs` |
| `DescribeAuditTaskResponse` | `src/AmazonIotCore/Models/DescribeAuditTaskResponse.cs` |
| `DescribeAuditTaskError` | `src/AmazonIotCore/Errors/DescribeAuditTaskError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DescribeScheduledAudit

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeScheduledAudit(DescribeScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScheduledAuditName`
- **Returns**: `DescribeScheduledAuditResponse`
- **Result**: `Task<ApiResult<DescribeScheduledAuditResponse, DescribeScheduledAuditError>> DescribeScheduledAuditAsResult(DescribeScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeScheduledAuditError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeScheduledAuditRequest` | `src/AmazonIotCore/Requests/Audit/DescribeScheduledAuditRequest.cs` |
| `DescribeScheduledAuditResponse` | `src/AmazonIotCore/Models/DescribeScheduledAuditResponse.cs` |
| `DescribeScheduledAuditError` | `src/AmazonIotCore/Errors/DescribeScheduledAuditError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListAuditFindings

- **Auth**: `options.Sigv4`
- **Signature**: `ListAuditFindings(ListAuditFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListAuditFindingsResponse`
- **Result**: `Task<ApiResult<ListAuditFindingsResponse, ListAuditFindingsError>> ListAuditFindingsAsResult(ListAuditFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAuditFindingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAuditFindingsRequest` | `src/AmazonIotCore/Requests/Audit/ListAuditFindingsRequest.cs` |
| `AuditFindingsRequest` | `src/AmazonIotCore/Models/AuditFindingsRequest.cs` |
| `ListAuditFindingsResponse` | `src/AmazonIotCore/Models/ListAuditFindingsResponse.cs` |
| `ListAuditFindingsError` | `src/AmazonIotCore/Errors/ListAuditFindingsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListAuditMitigationActionsExecutions

- **Auth**: `options.Sigv4`
- **Signature**: `ListAuditMitigationActionsExecutions(ListAuditMitigationActionsExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`, `FindingId`
- **Query params (wire ← C#)**: `taskId` ← `TaskId`, `findingId` ← `FindingId`, `actionStatus` ← `ActionStatus`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAuditMitigationActionsExecutionsResponse`
- **Result**: `Task<ApiResult<ListAuditMitigationActionsExecutionsResponse, ListAuditMitigationActionsExecutionsError>> ListAuditMitigationActionsExecutionsAsResult(ListAuditMitigationActionsExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAuditMitigationActionsExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAuditMitigationActionsExecutionsRequest` | `src/AmazonIotCore/Requests/Audit/ListAuditMitigationActionsExecutionsRequest.cs` |
| `ActionStatus` | `src/AmazonIotCore/Models/Enums/ActionStatus.cs` |
| `ListAuditMitigationActionsExecutionsResponse` | `src/AmazonIotCore/Models/ListAuditMitigationActionsExecutionsResponse.cs` |
| `ListAuditMitigationActionsExecutionsError` | `src/AmazonIotCore/Errors/ListAuditMitigationActionsExecutionsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListAuditMitigationActionsTasks

- **Auth**: `options.Sigv4`
- **Signature**: `ListAuditMitigationActionsTasks(ListAuditMitigationActionsTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `startTime` ← `StartTime`, `endTime` ← `EndTime`, `auditTaskId` ← `AuditTaskId`, `findingId` ← `FindingId`, `taskStatus` ← `TaskStatus`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAuditMitigationActionsTasksResponse`
- **Result**: `Task<ApiResult<ListAuditMitigationActionsTasksResponse, ListAuditMitigationActionsTasksError>> ListAuditMitigationActionsTasksAsResult(ListAuditMitigationActionsTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAuditMitigationActionsTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAuditMitigationActionsTasksRequest` | `src/AmazonIotCore/Requests/Audit/ListAuditMitigationActionsTasksRequest.cs` |
| `TaskStatusVariantCkopnp` | `src/AmazonIotCore/Models/Enums/TaskStatusVariantCkopnp.cs` |
| `ListAuditMitigationActionsTasksResponse` | `src/AmazonIotCore/Models/ListAuditMitigationActionsTasksResponse.cs` |
| `ListAuditMitigationActionsTasksError` | `src/AmazonIotCore/Errors/ListAuditMitigationActionsTasksError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListAuditSuppressions

- **Auth**: `options.Sigv4`
- **Signature**: `ListAuditSuppressions(ListAuditSuppressionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListAuditSuppressionsResponse`
- **Result**: `Task<ApiResult<ListAuditSuppressionsResponse, ListAuditSuppressionsError>> ListAuditSuppressionsAsResult(ListAuditSuppressionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAuditSuppressionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAuditSuppressionsRequest` | `src/AmazonIotCore/Requests/Audit/ListAuditSuppressionsRequest.cs` |
| `AuditSuppressionsListRequest` | `src/AmazonIotCore/Models/AuditSuppressionsListRequest.cs` |
| `ListAuditSuppressionsResponse` | `src/AmazonIotCore/Models/ListAuditSuppressionsResponse.cs` |
| `ListAuditSuppressionsError` | `src/AmazonIotCore/Errors/ListAuditSuppressionsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListAuditTasks

- **Auth**: `options.Sigv4`
- **Signature**: `ListAuditTasks(ListAuditTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `startTime` ← `StartTime`, `endTime` ← `EndTime`, `taskType` ← `TaskType`, `taskStatus` ← `TaskStatus`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAuditTasksResponse`
- **Result**: `Task<ApiResult<ListAuditTasksResponse, ListAuditTasksError>> ListAuditTasksAsResult(ListAuditTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAuditTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAuditTasksRequest` | `src/AmazonIotCore/Requests/Audit/ListAuditTasksRequest.cs` |
| `TaskTypeListAuditTasks` | `src/AmazonIotCore/Models/Enums/TaskTypeListAuditTasks.cs` |
| `TaskStatusVariantCkopnp` | `src/AmazonIotCore/Models/Enums/TaskStatusVariantCkopnp.cs` |
| `ListAuditTasksResponse` | `src/AmazonIotCore/Models/ListAuditTasksResponse.cs` |
| `ListAuditTasksError` | `src/AmazonIotCore/Errors/ListAuditTasksError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListRelatedResourcesForAuditFinding

- **Auth**: `options.Sigv4`
- **Signature**: `ListRelatedResourcesForAuditFinding(ListRelatedResourcesForAuditFindingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FindingId`
- **Query params (wire ← C#)**: `findingId` ← `FindingId`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListRelatedResourcesForAuditFindingResponse`
- **Result**: `Task<ApiResult<ListRelatedResourcesForAuditFindingResponse, ListRelatedResourcesForAuditFindingError>> ListRelatedResourcesForAuditFindingAsResult(ListRelatedResourcesForAuditFindingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRelatedResourcesForAuditFindingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRelatedResourcesForAuditFindingRequest` | `src/AmazonIotCore/Requests/Audit/ListRelatedResourcesForAuditFindingRequest.cs` |
| `ListRelatedResourcesForAuditFindingResponse` | `src/AmazonIotCore/Models/ListRelatedResourcesForAuditFindingResponse.cs` |
| `ListRelatedResourcesForAuditFindingError` | `src/AmazonIotCore/Errors/ListRelatedResourcesForAuditFindingError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListScheduledAudits

- **Auth**: `options.Sigv4`
- **Signature**: `ListScheduledAudits(ListScheduledAuditsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListScheduledAuditsResponse`
- **Result**: `Task<ApiResult<ListScheduledAuditsResponse, ListScheduledAuditsError>> ListScheduledAuditsAsResult(ListScheduledAuditsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListScheduledAuditsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListScheduledAuditsRequest` | `src/AmazonIotCore/Requests/Audit/ListScheduledAuditsRequest.cs` |
| `ListScheduledAuditsResponse` | `src/AmazonIotCore/Models/ListScheduledAuditsResponse.cs` |
| `ListScheduledAuditsError` | `src/AmazonIotCore/Errors/ListScheduledAuditsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### StartAuditMitigationActionsTask

- **Auth**: `options.Sigv4`
- **Signature**: `StartAuditMitigationActionsTask(StartAuditMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `StartAuditMitigationActionsTaskResponse`
- **Result**: `Task<ApiResult<StartAuditMitigationActionsTaskResponse, StartAuditMitigationActionsTaskError>> StartAuditMitigationActionsTaskAsResult(StartAuditMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartAuditMitigationActionsTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartAuditMitigationActionsTaskRequest` | `src/AmazonIotCore/Requests/Audit/StartAuditMitigationActionsTaskRequest.cs` |
| `AuditMitigationactionsTasksRequest` | `src/AmazonIotCore/Models/AuditMitigationactionsTasksRequest.cs` |
| `StartAuditMitigationActionsTaskResponse` | `src/AmazonIotCore/Models/StartAuditMitigationActionsTaskResponse.cs` |
| `StartAuditMitigationActionsTaskError` | `src/AmazonIotCore/Errors/StartAuditMitigationActionsTaskError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### StartOnDemandAuditTask

- **Auth**: `options.Sigv4`
- **Signature**: `StartOnDemandAuditTask(StartOnDemandAuditTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartOnDemandAuditTaskResponse`
- **Result**: `Task<ApiResult<StartOnDemandAuditTaskResponse, StartOnDemandAuditTaskError>> StartOnDemandAuditTaskAsResult(StartOnDemandAuditTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartOnDemandAuditTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartOnDemandAuditTaskRequest` | `src/AmazonIotCore/Requests/Audit/StartOnDemandAuditTaskRequest.cs` |
| `AuditTasksRequest` | `src/AmazonIotCore/Models/AuditTasksRequest.cs` |
| `StartOnDemandAuditTaskResponse` | `src/AmazonIotCore/Models/StartOnDemandAuditTaskResponse.cs` |
| `StartOnDemandAuditTaskError` | `src/AmazonIotCore/Errors/StartOnDemandAuditTaskError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### UpdateAccountAuditConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAccountAuditConfiguration(UpdateAccountAuditConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateAccountAuditConfigurationError>> UpdateAccountAuditConfigurationAsResult(UpdateAccountAuditConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAccountAuditConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAccountAuditConfigurationRequest` | `src/AmazonIotCore/Requests/Audit/UpdateAccountAuditConfigurationRequest.cs` |
| `AuditConfigurationRequest` | `src/AmazonIotCore/Models/AuditConfigurationRequest.cs` |
| `UpdateAccountAuditConfigurationError` | `src/AmazonIotCore/Errors/UpdateAccountAuditConfigurationError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### UpdateAuditSuppression

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAuditSuppression(UpdateAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateAuditSuppressionError>> UpdateAuditSuppressionAsResult(UpdateAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAuditSuppressionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAuditSuppressionRequest` | `src/AmazonIotCore/Requests/Audit/UpdateAuditSuppressionRequest.cs` |
| `AuditSuppression` | `src/AmazonIotCore/Models/AuditSuppression.cs` |
| `UpdateAuditSuppressionError` | `src/AmazonIotCore/Errors/UpdateAuditSuppressionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### UpdateScheduledAudit

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateScheduledAudit(UpdateScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScheduledAuditName`
- **Returns**: `UpdateScheduledAuditResponse`
- **Result**: `Task<ApiResult<UpdateScheduledAuditResponse, UpdateScheduledAuditError>> UpdateScheduledAuditAsResult(UpdateScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateScheduledAuditError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateScheduledAuditRequest` | `src/AmazonIotCore/Requests/Audit/UpdateScheduledAuditRequest.cs` |
| `AuditScheduledauditsRequestUpdateScheduledAudit` | `src/AmazonIotCore/Models/AuditScheduledauditsRequestUpdateScheduledAudit.cs` |
| `UpdateScheduledAuditResponse` | `src/AmazonIotCore/Models/UpdateScheduledAuditResponse.cs` |
| `UpdateScheduledAuditError` | `src/AmazonIotCore/Errors/UpdateScheduledAuditError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

