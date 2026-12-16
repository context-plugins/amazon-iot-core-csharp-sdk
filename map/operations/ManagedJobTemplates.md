<!-- Generated file — do not edit; regenerated with the SDK. -->

# ManagedJobTemplates — operations

Accessor: `client.ManagedJobTemplates` · Source: `src/AmazonIotCore/Api/ManagedJobTemplates.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeManagedJobTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeManagedJobTemplate(DescribeManagedJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`
- **Query params (wire ← C#)**: `templateVersion` ← `TemplateVersion`
- **Returns**: `DescribeManagedJobTemplateResponse`
- **Result**: `Task<ApiResult<DescribeManagedJobTemplateResponse, DescribeManagedJobTemplateError>> DescribeManagedJobTemplateAsResult(DescribeManagedJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeManagedJobTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeManagedJobTemplateRequest` | `src/AmazonIotCore/Requests/ManagedJobTemplates/DescribeManagedJobTemplateRequest.cs` |
| `DescribeManagedJobTemplateResponse` | `src/AmazonIotCore/Models/DescribeManagedJobTemplateResponse.cs` |
| `DescribeManagedJobTemplateError` | `src/AmazonIotCore/Errors/DescribeManagedJobTemplateError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

### ListManagedJobTemplates

- **Auth**: `options.Sigv4`
- **Signature**: `ListManagedJobTemplates(ListManagedJobTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `templateName` ← `TemplateName`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListManagedJobTemplatesResponse`
- **Result**: `Task<ApiResult<ListManagedJobTemplatesResponse, ListManagedJobTemplatesError>> ListManagedJobTemplatesAsResult(ListManagedJobTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListManagedJobTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListManagedJobTemplatesRequest` | `src/AmazonIotCore/Requests/ManagedJobTemplates/ListManagedJobTemplatesRequest.cs` |
| `ListManagedJobTemplatesResponse` | `src/AmazonIotCore/Models/ListManagedJobTemplatesResponse.cs` |
| `ListManagedJobTemplatesError` | `src/AmazonIotCore/Errors/ListManagedJobTemplatesError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonIotCore/Models/InternalServerException.cs` |

