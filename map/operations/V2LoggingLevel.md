<!-- Generated file — do not edit; regenerated with the SDK. -->

# V2LoggingLevel — operations

Accessor: `client.V2LoggingLevel` · Source: `src/AmazonIotCore/Api/V2LoggingLevel.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteV2LoggingLevel2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteV2LoggingLevel2(DeleteV2LoggingLevel2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TargetType`, `TargetName`
- **Query params (wire ← C#)**: `targetType` ← `TargetType`, `targetName` ← `TargetName`
- **Returns**: `string`
- **Error**: `ApiException<DeleteV2LoggingLevel2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteV2LoggingLevel2Request` | `src/AmazonIotCore/Requests/V2LoggingLevel/DeleteV2LoggingLevel2Request.cs` |
| `TargetTypeVariantQipmwb` | `src/AmazonIotCore/Models/Enums/TargetTypeVariantQipmwb.cs` |
| `DeleteV2LoggingLevel2Error` | `src/AmazonIotCore/Errors/DeleteV2LoggingLevel2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListV2LoggingLevels2

- **Auth**: `options.Sigv4`
- **Signature**: `ListV2LoggingLevels2(ListV2LoggingLevels2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `targetType` ← `TargetType`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListV2LoggingLevelsResponse`
- **Error**: `ApiException<ListV2LoggingLevels2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetNotConfiguredException([NotNullWhen(true)] out NotConfiguredException? value)` [404] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListV2LoggingLevels2Request` | `src/AmazonIotCore/Requests/V2LoggingLevel/ListV2LoggingLevels2Request.cs` |
| `TargetTypeVariantQipmwb` | `src/AmazonIotCore/Models/Enums/TargetTypeVariantQipmwb.cs` |
| `ListV2LoggingLevelsResponse` | `src/AmazonIotCore/Models/ListV2LoggingLevelsResponse.cs` |
| `ListV2LoggingLevels2Error` | `src/AmazonIotCore/Errors/ListV2LoggingLevels2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `NotConfiguredException` | `src/AmazonIotCore/Models/NotConfiguredException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### SetV2LoggingLevel2

- **Auth**: `options.Sigv4`
- **Signature**: `SetV2LoggingLevel2(SetV2LoggingLevel2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Error**: `ApiException<SetV2LoggingLevel2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetNotConfiguredException([NotNullWhen(true)] out NotConfiguredException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetV2LoggingLevel2Request` | `src/AmazonIotCore/Requests/V2LoggingLevel/SetV2LoggingLevel2Request.cs` |
| `V2LoggingLevelRequest` | `src/AmazonIotCore/Models/V2LoggingLevelRequest.cs` |
| `SetV2LoggingLevel2Error` | `src/AmazonIotCore/Errors/SetV2LoggingLevel2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `NotConfiguredException` | `src/AmazonIotCore/Models/NotConfiguredException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalException` | `src/AmazonIotCore/Models/InternalException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

