<!-- Generated file — do not edit; regenerated with the SDK. -->

# Endpoint — operations

Accessor: `client.Endpoint` · Source: `src/AmazonIotCore/Api/Endpoint.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEndpoint(DescribeEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `endpointType` ← `EndpointType`
- **Returns**: `DescribeEndpointResponse`
- **Result**: `Task<ApiResult<DescribeEndpointResponse, DescribeEndpointError>> DescribeEndpointAsResult(DescribeEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEndpointRequest` | `src/AmazonIotCore/Requests/Endpoint/DescribeEndpointRequest.cs` |
| `DescribeEndpointResponse` | `src/AmazonIotCore/Models/DescribeEndpointResponse.cs` |
| `DescribeEndpointError` | `src/AmazonIotCore/Errors/DescribeEndpointError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |

