<!-- Generated file — do not edit; regenerated with the SDK. -->

# Principals — operations

Accessor: `client.Principals` · Source: `src/AmazonIotCore/Api/Principals.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachThingPrincipal

- **Auth**: `options.Sigv4`
- **Signature**: `AttachThingPrincipal(AttachThingPrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`, `XAmznPrincipal`
- **Query params (wire ← C#)**: `thingPrincipalType` ← `ThingPrincipalType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AttachThingPrincipalError>> AttachThingPrincipalAsResult(AttachThingPrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AttachThingPrincipalError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachThingPrincipalRequest` | `src/AmazonIotCore/Requests/Principals/AttachThingPrincipalRequest.cs` |
| `ThingPrincipalTypeVariantDzwner` | `src/AmazonIotCore/Models/Enums/ThingPrincipalTypeVariantDzwner.cs` |
| `AttachThingPrincipalError` | `src/AmazonIotCore/Errors/AttachThingPrincipalError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### DetachThingPrincipal

- **Auth**: `options.Sigv4`
- **Signature**: `DetachThingPrincipal(DetachThingPrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`, `XAmznPrincipal`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DetachThingPrincipalError>> DetachThingPrincipalAsResult(DetachThingPrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DetachThingPrincipalError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachThingPrincipalRequest` | `src/AmazonIotCore/Requests/Principals/DetachThingPrincipalRequest.cs` |
| `DetachThingPrincipalError` | `src/AmazonIotCore/Errors/DetachThingPrincipalError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListPrincipalThings

- **Auth**: `options.Sigv4`
- **Signature**: `ListPrincipalThings(ListPrincipalThingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmznPrincipal`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListPrincipalThingsResponse`
- **Result**: `Task<ApiResult<ListPrincipalThingsResponse, ListPrincipalThingsError>> ListPrincipalThingsAsResult(ListPrincipalThingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPrincipalThingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPrincipalThingsRequest` | `src/AmazonIotCore/Requests/Principals/ListPrincipalThingsRequest.cs` |
| `ListPrincipalThingsResponse` | `src/AmazonIotCore/Models/ListPrincipalThingsResponse.cs` |
| `ListPrincipalThingsError` | `src/AmazonIotCore/Errors/ListPrincipalThingsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListPrincipalThingsV2

- **Auth**: `options.Sigv4`
- **Signature**: `ListPrincipalThingsV2(ListPrincipalThingsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmznPrincipal`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `thingPrincipalType` ← `ThingPrincipalType`
- **Returns**: `ListPrincipalThingsV2Response`
- **Result**: `Task<ApiResult<ListPrincipalThingsV2Response, ListPrincipalThingsV2Error>> ListPrincipalThingsV2AsResult(ListPrincipalThingsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPrincipalThingsV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPrincipalThingsV2Request` | `src/AmazonIotCore/Requests/Principals/ListPrincipalThingsV2Request.cs` |
| `ThingPrincipalTypeVariantDzwner` | `src/AmazonIotCore/Models/Enums/ThingPrincipalTypeVariantDzwner.cs` |
| `ListPrincipalThingsV2Response` | `src/AmazonIotCore/Models/ListPrincipalThingsV2Response.cs` |
| `ListPrincipalThingsV2Error` | `src/AmazonIotCore/Errors/ListPrincipalThingsV2Error.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

### ListThingPrincipals

- **Auth**: `options.Sigv4`
- **Signature**: `ListThingPrincipals(ListThingPrincipalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListThingPrincipalsResponse`
- **Result**: `Task<ApiResult<ListThingPrincipalsResponse, ListThingPrincipalsError>> ListThingPrincipalsAsResult(ListThingPrincipalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListThingPrincipalsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingPrincipalsRequest` | `src/AmazonIotCore/Requests/Principals/ListThingPrincipalsRequest.cs` |
| `ListThingPrincipalsResponse` | `src/AmazonIotCore/Models/ListThingPrincipalsResponse.cs` |
| `ListThingPrincipalsError` | `src/AmazonIotCore/Errors/ListThingPrincipalsError.cs` |
| `InvalidRequestException` | `src/AmazonIotCore/Models/InvalidRequestException.cs` |
| `UnauthorizedException` | `src/AmazonIotCore/Models/UnauthorizedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotCore/Models/ResourceNotFoundException.cs` |
| `InternalFailureException` | `src/AmazonIotCore/Models/InternalFailureException.cs` |
| `ServiceUnavailableException` | `src/AmazonIotCore/Models/ServiceUnavailableException.cs` |

