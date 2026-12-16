<!-- Generated file — do not edit; regenerated with the SDK. -->

# Rules — operations

Accessor: `client.Rules` · Source: `src/AmazonIotCore/Api/Rules.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTopicRule

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTopicRule(CreateTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RuleName`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, CreateTopicRuleError>> CreateTopicRuleAsResult(CreateTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateTopicRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetConflictingResourceUpdateException([NotNullWhen(true)] out ConflictingResourceUpdateException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTopicRuleRequest` | `src/AmazonIotCore/Requests/Rules/CreateTopicRuleRequest.cs` |
| `TopicRulePayload` | `src/AmazonIotCore/Models/TopicRulePayload.cs` |
| `CreateTopicRuleError` | `src/AmazonIotCore/Errors/CreateTopicRuleError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ConflictingResourceUpdateException` | `src/AmazonIotCore/Models/ConflictingResourceUpdateException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DeleteTopicRule

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTopicRule(DeleteTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RuleName`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteTopicRuleError>> DeleteTopicRuleAsResult(DeleteTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteTopicRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetConflictingResourceUpdateException([NotNullWhen(true)] out ConflictingResourceUpdateException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTopicRuleRequest` | `src/AmazonIotCore/Requests/Rules/DeleteTopicRuleRequest.cs` |
| `DeleteTopicRuleError` | `src/AmazonIotCore/Errors/DeleteTopicRuleError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ConflictingResourceUpdateException` | `src/AmazonIotCore/Models/ConflictingResourceUpdateException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DisableTopicRule

- **Auth**: `options.Sigv4`
- **Signature**: `DisableTopicRule(DisableTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RuleName`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DisableTopicRuleError>> DisableTopicRuleAsResult(DisableTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableTopicRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetConflictingResourceUpdateException([NotNullWhen(true)] out ConflictingResourceUpdateException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableTopicRuleRequest` | `src/AmazonIotCore/Requests/Rules/DisableTopicRuleRequest.cs` |
| `DisableTopicRuleError` | `src/AmazonIotCore/Errors/DisableTopicRuleError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ConflictingResourceUpdateException` | `src/AmazonIotCore/Models/ConflictingResourceUpdateException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### EnableTopicRule

- **Auth**: `options.Sigv4`
- **Signature**: `EnableTopicRule(EnableTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RuleName`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, EnableTopicRuleError>> EnableTopicRuleAsResult(EnableTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnableTopicRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetConflictingResourceUpdateException([NotNullWhen(true)] out ConflictingResourceUpdateException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableTopicRuleRequest` | `src/AmazonIotCore/Requests/Rules/EnableTopicRuleRequest.cs` |
| `EnableTopicRuleError` | `src/AmazonIotCore/Errors/EnableTopicRuleError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ConflictingResourceUpdateException` | `src/AmazonIotCore/Models/ConflictingResourceUpdateException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### GetTopicRule

- **Auth**: `options.Sigv4`
- **Signature**: `GetTopicRule(GetTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RuleName`
- **Returns**: `GetTopicRuleResponse`
- **Result**: `Task<ApiResult<GetTopicRuleResponse, GetTopicRuleError>> GetTopicRuleAsResult(GetTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTopicRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTopicRuleRequest` | `src/AmazonIotCore/Requests/Rules/GetTopicRuleRequest.cs` |
| `GetTopicRuleResponse` | `src/AmazonIotCore/Models/GetTopicRuleResponse.cs` |
| `GetTopicRuleError` | `src/AmazonIotCore/Errors/GetTopicRuleError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListTopicRules

- **Auth**: `options.Sigv4`
- **Signature**: `ListTopicRules(ListTopicRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `topic` ← `Topic`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `ruleDisabled` ← `RuleDisabled`
- **Returns**: `ListTopicRulesResponse`
- **Result**: `Task<ApiResult<ListTopicRulesResponse, ListTopicRulesError>> ListTopicRulesAsResult(ListTopicRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTopicRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTopicRulesRequest` | `src/AmazonIotCore/Requests/Rules/ListTopicRulesRequest.cs` |
| `ListTopicRulesResponse` | `src/AmazonIotCore/Models/ListTopicRulesResponse.cs` |
| `ListTopicRulesError` | `src/AmazonIotCore/Errors/ListTopicRulesError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ReplaceTopicRule

- **Auth**: `options.Sigv4`
- **Signature**: `ReplaceTopicRule(ReplaceTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RuleName`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, ReplaceTopicRuleError>> ReplaceTopicRuleAsResult(ReplaceTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReplaceTopicRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetConflictingResourceUpdateException([NotNullWhen(true)] out ConflictingResourceUpdateException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReplaceTopicRuleRequest` | `src/AmazonIotCore/Requests/Rules/ReplaceTopicRuleRequest.cs` |
| `TopicRulePayload` | `src/AmazonIotCore/Models/TopicRulePayload.cs` |
| `ReplaceTopicRuleError` | `src/AmazonIotCore/Errors/ReplaceTopicRuleError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ConflictingResourceUpdateException` | `src/AmazonIotCore/Models/ConflictingResourceUpdateException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

