<!-- Generated file — do not edit; regenerated with the SDK. -->

# Jobs — operations

Accessor: `client.Jobs` · Source: `src/AmazonIotCore/Api/Jobs.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateTargetsWithJob

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateTargetsWithJob(AssociateTargetsWithJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Query params (wire ← C#)**: `namespaceId` ← `NamespaceId`
- **Returns**: `AssociateTargetsWithJobResponse`
- **Result**: `Task<ApiResult<AssociateTargetsWithJobResponse, AssociateTargetsWithJobError>> AssociateTargetsWithJobAsResult(AssociateTargetsWithJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateTargetsWithJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateTargetsWithJobRequest` | `src/AmazonIotCore/Requests/Jobs/AssociateTargetsWithJobRequest.cs` |
| `JobsTargetsRequest` | `src/AmazonIotCore/Models/JobsTargetsRequest.cs` |
| `AssociateTargetsWithJobResponse` | `src/AmazonIotCore/Models/AssociateTargetsWithJobResponse.cs` |
| `AssociateTargetsWithJobError` | `src/AmazonIotCore/Errors/AssociateTargetsWithJobError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### CancelJob

- **Auth**: `options.Sigv4`
- **Signature**: `CancelJob(CancelJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Query params (wire ← C#)**: `force` ← `Force`
- **Returns**: `CancelJobResponse`
- **Result**: `Task<ApiResult<CancelJobResponse, CancelJobError>> CancelJobAsResult(CancelJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelJobRequest` | `src/AmazonIotCore/Requests/Jobs/CancelJobRequest.cs` |
| `JobsCancelRequest` | `src/AmazonIotCore/Models/JobsCancelRequest.cs` |
| `CancelJobResponse` | `src/AmazonIotCore/Models/CancelJobResponse.cs` |
| `CancelJobError` | `src/AmazonIotCore/Errors/CancelJobError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### CreateJob

- **Auth**: `options.Sigv4`
- **Signature**: `CreateJob(CreateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Returns**: `CreateJobResponse`
- **Result**: `Task<ApiResult<CreateJobResponse, CreateJobError>> CreateJobAsResult(CreateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateJobRequest` | `src/AmazonIotCore/Requests/Jobs/CreateJobRequest.cs` |
| `JobsRequest` | `src/AmazonIotCore/Models/JobsRequest.cs` |
| `CreateJobResponse` | `src/AmazonIotCore/Models/CreateJobResponse.cs` |
| `CreateJobError` | `src/AmazonIotCore/Errors/CreateJobError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ResourceAlreadyExistsException` | `src/AmazonIotCore/Models/ResourceAlreadyExistsException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DeleteJob

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteJob(DeleteJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Query params (wire ← C#)**: `force` ← `Force`, `namespaceId` ← `NamespaceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteJobError>> DeleteJobAsResult(DeleteJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInvalidStateTransitionException([NotNullWhen(true)] out InvalidStateTransitionException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteJobRequest` | `src/AmazonIotCore/Requests/Jobs/DeleteJobRequest.cs` |
| `DeleteJobError` | `src/AmazonIotCore/Errors/DeleteJobError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InvalidStateTransitionException` | `src/AmazonIotCore/Models/InvalidStateTransitionException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DescribeJob

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeJob(DescribeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Query params (wire ← C#)**: `beforeSubstitution` ← `BeforeSubstitution`
- **Returns**: `DescribeJobResponse`
- **Result**: `Task<ApiResult<DescribeJobResponse, DescribeJobError>> DescribeJobAsResult(DescribeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeJobRequest` | `src/AmazonIotCore/Requests/Jobs/DescribeJobRequest.cs` |
| `DescribeJobResponse` | `src/AmazonIotCore/Models/DescribeJobResponse.cs` |
| `DescribeJobError` | `src/AmazonIotCore/Errors/DescribeJobError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DescribeJobExecution

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeJobExecution(DescribeJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`, `ThingName`
- **Query params (wire ← C#)**: `executionNumber` ← `ExecutionNumber`
- **Returns**: `DescribeJobExecutionResponse`
- **Result**: `Task<ApiResult<DescribeJobExecutionResponse, DescribeJobExecutionError>> DescribeJobExecutionAsResult(DescribeJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeJobExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeJobExecutionRequest` | `src/AmazonIotCore/Requests/Jobs/DescribeJobExecutionRequest.cs` |
| `DescribeJobExecutionResponse` | `src/AmazonIotCore/Models/DescribeJobExecutionResponse.cs` |
| `DescribeJobExecutionError` | `src/AmazonIotCore/Errors/DescribeJobExecutionError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### GetJobDocument

- **Auth**: `options.Sigv4`
- **Signature**: `GetJobDocument(GetJobDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Query params (wire ← C#)**: `beforeSubstitution` ← `BeforeSubstitution`
- **Returns**: `GetJobDocumentResponse`
- **Result**: `Task<ApiResult<GetJobDocumentResponse, GetJobDocumentError>> GetJobDocumentAsResult(GetJobDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetJobDocumentError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetJobDocumentRequest` | `src/AmazonIotCore/Requests/Jobs/GetJobDocumentRequest.cs` |
| `GetJobDocumentResponse` | `src/AmazonIotCore/Models/GetJobDocumentResponse.cs` |
| `GetJobDocumentError` | `src/AmazonIotCore/Errors/GetJobDocumentError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListJobExecutionsForJob

- **Auth**: `options.Sigv4`
- **Signature**: `ListJobExecutionsForJob(ListJobExecutionsForJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Query params (wire ← C#)**: `status` ← `Status`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListJobExecutionsForJobResponse`
- **Result**: `Task<ApiResult<ListJobExecutionsForJobResponse, ListJobExecutionsForJobError>> ListJobExecutionsForJobAsResult(ListJobExecutionsForJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListJobExecutionsForJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListJobExecutionsForJobRequest` | `src/AmazonIotCore/Requests/Jobs/ListJobExecutionsForJobRequest.cs` |
| `StatusVariantKeydvk` | `src/AmazonIotCore/Models/Enums/StatusVariantKeydvk.cs` |
| `ListJobExecutionsForJobResponse` | `src/AmazonIotCore/Models/ListJobExecutionsForJobResponse.cs` |
| `ListJobExecutionsForJobError` | `src/AmazonIotCore/Errors/ListJobExecutionsForJobError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListJobExecutionsForThing

- **Auth**: `options.Sigv4`
- **Signature**: `ListJobExecutionsForThing(ListJobExecutionsForThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Query params (wire ← C#)**: `status` ← `Status`, `namespaceId` ← `NamespaceId`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `jobId` ← `JobId`
- **Returns**: `ListJobExecutionsForThingResponse`
- **Result**: `Task<ApiResult<ListJobExecutionsForThingResponse, ListJobExecutionsForThingError>> ListJobExecutionsForThingAsResult(ListJobExecutionsForThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListJobExecutionsForThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListJobExecutionsForThingRequest` | `src/AmazonIotCore/Requests/Jobs/ListJobExecutionsForThingRequest.cs` |
| `StatusVariantKeydvk` | `src/AmazonIotCore/Models/Enums/StatusVariantKeydvk.cs` |
| `ListJobExecutionsForThingResponse` | `src/AmazonIotCore/Models/ListJobExecutionsForThingResponse.cs` |
| `ListJobExecutionsForThingError` | `src/AmazonIotCore/Errors/ListJobExecutionsForThingError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListJobs

- **Auth**: `options.Sigv4`
- **Signature**: `ListJobs(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `status` ← `Status`, `targetSelection` ← `TargetSelection`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `thingGroupName` ← `ThingGroupName`, `thingGroupId` ← `ThingGroupId`, `namespaceId` ← `NamespaceId`
- **Returns**: `ListJobsResponse`
- **Result**: `Task<ApiResult<ListJobsResponse, ListJobsError>> ListJobsAsResult(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListJobsRequest` | `src/AmazonIotCore/Requests/Jobs/ListJobsRequest.cs` |
| `StatusListJobs` | `src/AmazonIotCore/Models/Enums/StatusListJobs.cs` |
| `TargetSelectionListJobs` | `src/AmazonIotCore/Models/Enums/TargetSelectionListJobs.cs` |
| `ListJobsResponse` | `src/AmazonIotCore/Models/ListJobsResponse.cs` |
| `ListJobsError` | `src/AmazonIotCore/Errors/ListJobsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### StartNextPendingJobExecution

- **Server group**: `SecondaryAwsIoTJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartNextPendingJobExecution(StartNextPendingJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Returns**: `StartNextPendingJobExecutionResponse`
- **Result**: `Task<ApiResult<StartNextPendingJobExecutionResponse, StartNextPendingJobExecutionError>> StartNextPendingJobExecutionAsResult(StartNextPendingJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartNextPendingJobExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetCertificateValidationException([NotNullWhen(true)] out CertificateValidationException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDataJobsIotThrottlingException([NotNullWhen(true)] out DataJobsIotThrottlingException? value)` [429] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartNextPendingJobExecutionRequest` | `src/AmazonIotCore/Requests/Jobs/StartNextPendingJobExecutionRequest.cs` |
| `ThingsJobsNextRequest` | `src/AmazonIotCore/Models/ThingsJobsNextRequest.cs` |
| `StartNextPendingJobExecutionResponse` | `src/AmazonIotCore/Models/StartNextPendingJobExecutionResponse.cs` |
| `StartNextPendingJobExecutionError` | `src/AmazonIotCore/Errors/StartNextPendingJobExecutionError.cs` |
| `CertificateValidationException` | `src/AmazonIotCore/Models/CertificateValidationException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `DataJobsIotThrottlingException` | `src/AmazonIotCore/Models/DataJobsIotThrottlingException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### UpdateJob

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateJob(UpdateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Query params (wire ← C#)**: `namespaceId` ← `NamespaceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateJobError>> UpdateJobAsResult(UpdateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateJobRequest` | `src/AmazonIotCore/Requests/Jobs/UpdateJobRequest.cs` |
| `JobsRequestUpdateJob` | `src/AmazonIotCore/Models/JobsRequestUpdateJob.cs` |
| `UpdateJobError` | `src/AmazonIotCore/Errors/UpdateJobError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### UpdateJobExecution

- **Server group**: `SecondaryAwsIoTJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateJobExecution(UpdateJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`, `ThingName`
- **Returns**: `UpdateJobExecutionResponse`
- **Result**: `Task<ApiResult<UpdateJobExecutionResponse, UpdateJobExecutionError>> UpdateJobExecutionAsResult(UpdateJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateJobExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetCertificateValidationException([NotNullWhen(true)] out CertificateValidationException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetDataJobsIotInvalidStateTransitionException([NotNullWhen(true)] out DataJobsIotInvalidStateTransitionException? value)` [409] · `TryGetDataJobsIotThrottlingException([NotNullWhen(true)] out DataJobsIotThrottlingException? value)` [429] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateJobExecutionRequest` | `src/AmazonIotCore/Requests/Jobs/UpdateJobExecutionRequest.cs` |
| `ThingsJobsRequest` | `src/AmazonIotCore/Models/ThingsJobsRequest.cs` |
| `UpdateJobExecutionResponse` | `src/AmazonIotCore/Models/UpdateJobExecutionResponse.cs` |
| `UpdateJobExecutionError` | `src/AmazonIotCore/Errors/UpdateJobExecutionError.cs` |
| `CertificateValidationException` | `src/AmazonIotCore/Models/CertificateValidationException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `DataJobsIotInvalidStateTransitionException` | `src/AmazonIotCore/Models/DataJobsIotInvalidStateTransitionException.cs` |
| `DataJobsIotThrottlingException` | `src/AmazonIotCore/Models/DataJobsIotThrottlingException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

