<!-- Generated file — do not edit; regenerated with the SDK. -->

# JobTemplates — operations

Accessor: `client.JobTemplates` · Source: `src/AmazonIotCore/Api/JobTemplates.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateJobTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `CreateJobTemplate(CreateJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobTemplateId`
- **Returns**: `CreateJobTemplateResponse`
- **Result**: `Task<ApiResult<CreateJobTemplateResponse, CreateJobTemplateError>> CreateJobTemplateAsResult(CreateJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateJobTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateJobTemplateRequest` | `src/AmazonIotCore/Requests/JobTemplates/CreateJobTemplateRequest.cs` |
| `JobTemplatesRequest` | `src/AmazonIotCore/Models/JobTemplatesRequest.cs` |
| `CreateJobTemplateResponse` | `src/AmazonIotCore/Models/CreateJobTemplateResponse.cs` |
| `CreateJobTemplateError` | `src/AmazonIotCore/Errors/CreateJobTemplateError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIotCore/Models/ConflictException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DeleteJobTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteJobTemplate(DeleteJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobTemplateId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteJobTemplateError>> DeleteJobTemplateAsResult(DeleteJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteJobTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteJobTemplateRequest` | `src/AmazonIotCore/Requests/JobTemplates/DeleteJobTemplateRequest.cs` |
| `DeleteJobTemplateError` | `src/AmazonIotCore/Errors/DeleteJobTemplateError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### DescribeJobTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeJobTemplate(DescribeJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobTemplateId`
- **Returns**: `DescribeJobTemplateResponse`
- **Result**: `Task<ApiResult<DescribeJobTemplateResponse, DescribeJobTemplateError>> DescribeJobTemplateAsResult(DescribeJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeJobTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeJobTemplateRequest` | `src/AmazonIotCore/Requests/JobTemplates/DescribeJobTemplateRequest.cs` |
| `DescribeJobTemplateResponse` | `src/AmazonIotCore/Models/DescribeJobTemplateResponse.cs` |
| `DescribeJobTemplateError` | `src/AmazonIotCore/Errors/DescribeJobTemplateError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

### ListJobTemplates

- **Auth**: `options.Sigv4`
- **Signature**: `ListJobTemplates(ListJobTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListJobTemplatesResponse`
- **Result**: `Task<ApiResult<ListJobTemplatesResponse, ListJobTemplatesError>> ListJobTemplatesAsResult(ListJobTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListJobTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListJobTemplatesRequest` | `src/AmazonIotCore/Requests/JobTemplates/ListJobTemplatesRequest.cs` |
| `ListJobTemplatesResponse` | `src/AmazonIotCore/Models/ListJobTemplatesResponse.cs` |
| `ListJobTemplatesError` | `src/AmazonIotCore/Errors/ListJobTemplatesError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

