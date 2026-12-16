<!-- Generated file — do not edit; regenerated with the SDK. -->

# TransferCertificate — operations

Accessor: `client.TransferCertificate` · Source: `src/AmazonIotCore/Api/TransferCertificate.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### TransferCertificateInvoke

- **Auth**: `options.Sigv4`
- **Signature**: `TransferCertificateInvoke(TransferCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateId`, `TargetAwsAccount`
- **Query params (wire ← C#)**: `targetAwsAccount` ← `TargetAwsAccount`
- **Returns**: `TransferCertificateResponse`
- **Result**: `Task<ApiResult<TransferCertificateResponse, TransferCertificateError>> TransferCertificateInvokeAsResult(TransferCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TransferCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetCertificateStateException([NotNullWhen(true)] out CertificateStateException? value)` [406] · `TryGetTransferConflictException([NotNullWhen(true)] out TransferConflictException? value)` [409] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TransferCertificateOperationRequest` | `src/AmazonIotCore/Requests/TransferCertificate/TransferCertificateOperationRequest.cs` |
| `TransferCertificateRequest` | `src/AmazonIotCore/Models/TransferCertificateRequest.cs` |
| `TransferCertificateResponse` | `src/AmazonIotCore/Models/TransferCertificateResponse.cs` |
| `TransferCertificateError` | `src/AmazonIotCore/Errors/TransferCertificateError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `CertificateStateException` | `src/AmazonIotCore/Models/CertificateStateException.cs` |
| `TransferConflictException` | `src/AmazonIotCore/Models/TransferConflictException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

