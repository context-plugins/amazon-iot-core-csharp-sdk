<!-- Generated file — do not edit; regenerated with the SDK. -->

# SecurityProfilesForTarget — operations

Accessor: `client.SecurityProfilesForTarget` · Source: `src/AmazonIotCore/Api/SecurityProfilesForTarget.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListSecurityProfilesForTarget

- **Auth**: `options.Sigv4`
- **Signature**: `ListSecurityProfilesForTarget(ListSecurityProfilesForTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileTargetArn`
- **Query params (wire ← C#)**: `securityProfileTargetArn` ← `SecurityProfileTargetArn`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `recursive` ← `Recursive`
- **Returns**: `ListSecurityProfilesForTargetResponse`
- **Result**: `Task<ApiResult<ListSecurityProfilesForTargetResponse, ListSecurityProfilesForTargetError>> ListSecurityProfilesForTargetAsResult(ListSecurityProfilesForTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSecurityProfilesForTargetError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSecurityProfilesForTargetRequest` | `src/AmazonIotCore/Requests/SecurityProfilesForTarget/ListSecurityProfilesForTargetRequest.cs` |
| `ListSecurityProfilesForTargetResponse` | `src/AmazonIotCore/Models/ListSecurityProfilesForTargetResponse.cs` |
| `ListSecurityProfilesForTargetError` | `src/AmazonIotCore/Errors/ListSecurityProfilesForTargetError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

