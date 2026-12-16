<!-- Generated file — do not edit; regenerated with the SDK. -->

# RejectCertificateTransfer — operations

Accessor: `client.RejectCertificateTransfer` · Source: `src/AmazonIotCore/Api/RejectCertificateTransfer.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### RejectCertificateTransferInvoke

- **Auth**: `options.Sigv4`
- **Signature**: `RejectCertificateTransferInvoke(RejectCertificateTransferOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, RejectCertificateTransferError>> RejectCertificateTransferInvokeAsResult(RejectCertificateTransferOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RejectCertificateTransferError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetTransferAlreadyCompletedException([NotNullWhen(true)] out TransferAlreadyCompletedException? value)` [410] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RejectCertificateTransferOperationRequest` | `src/AmazonIotCore/Requests/RejectCertificateTransfer/RejectCertificateTransferOperationRequest.cs` |
| `RejectCertificateTransferRequest` | `src/AmazonIotCore/Models/RejectCertificateTransferRequest.cs` |
| `RejectCertificateTransferError` | `src/AmazonIotCore/Errors/RejectCertificateTransferError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `TransferAlreadyCompletedException` | `src/AmazonIotCore/Models/TransferAlreadyCompletedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

