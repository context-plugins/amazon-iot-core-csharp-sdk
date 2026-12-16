<!-- Generated file — do not edit; regenerated with the SDK. -->

# Confirmdestination — operations

Accessor: `client.Confirmdestination` · Source: `src/AmazonIotCore/Api/Confirmdestination.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ConfirmTopicRuleDestination

- **Auth**: `options.Sigv4`
- **Signature**: `ConfirmTopicRuleDestination(ConfirmTopicRuleDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfirmationToken`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, ConfirmTopicRuleDestinationError>> ConfirmTopicRuleDestinationAsResult(ConfirmTopicRuleDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ConfirmTopicRuleDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetConflictingResourceUpdateException([NotNullWhen(true)] out ConflictingResourceUpdateException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmTopicRuleDestinationRequest` | `src/AmazonIotCore/Requests/Confirmdestination/ConfirmTopicRuleDestinationRequest.cs` |
| `ConfirmTopicRuleDestinationError` | `src/AmazonIotCore/Errors/ConfirmTopicRuleDestinationError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ConflictingResourceUpdateException` | `src/AmazonIotCore/Models/ConflictingResourceUpdateException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

