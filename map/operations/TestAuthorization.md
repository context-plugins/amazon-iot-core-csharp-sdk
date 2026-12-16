<!-- Generated file — do not edit; regenerated with the SDK. -->

# TestAuthorization — operations

Accessor: `client.TestAuthorization` · Source: `src/AmazonIotCore/Api/TestAuthorization.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### TestAuthorizationInvoke

- **Auth**: `options.Sigv4`
- **Signature**: `TestAuthorizationInvoke(TestAuthorizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `clientId` ← `ClientId`
- **Returns**: `TestAuthorizationResponse`
- **Result**: `Task<ApiResult<TestAuthorizationResponse, TestAuthorizationError>> TestAuthorizationInvokeAsResult(TestAuthorizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TestAuthorizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TestAuthorizationOperationRequest` | `src/AmazonIotCore/Requests/TestAuthorization/TestAuthorizationOperationRequest.cs` |
| `TestAuthorizationRequest` | `src/AmazonIotCore/Models/TestAuthorizationRequest.cs` |
| `TestAuthorizationResponse` | `src/AmazonIotCore/Models/TestAuthorizationResponse.cs` |
| `TestAuthorizationError` | `src/AmazonIotCore/Errors/TestAuthorizationError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `LimitExceededException` | `src/AmazonIotCore/Models/LimitExceededException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

