<!-- Generated file — do not edit; regenerated with the SDK. -->

# SDK map — Amazon Iot Core (.NET)

> A generated table of contents for this SDK. Consult this map and its sub-pages to learn signatures, error types, and server/auth wiring **by lookup**. Model shapes and enum values are *not* duplicated here — the map names the file declaring each type; read the shape there. The compiler is the backstop: a wrong name fails to build.

|  |  |
| --- | --- |
| SDK display name | Amazon Iot Core |
| Root namespace | `AmazonIotCore` |
| Target frameworks | `net10.0`, `netstandard2.0` (C# `LangVersion 14`, `Nullable enable`) |
| API spec version | `2015-05-28` |
| Generator | APIMatic |

Staleness check: the API spec version above changes when the SDK is regenerated from a new spec. If a lookup here fails to compile, trust the compiler and re-read the source file named in the row.

All `Source` paths on this map and its sub-pages are relative to the **SDK root** — the directory holding this file — never to the page that carries them; the project file is `src/AmazonIotCore/AmazonIotCore.csproj`. Open them as-is from the SDK root, from any page; if the SDK sits under a subdirectory of a larger repo, prefix that subdirectory.

---

## Getting a client

```csharp
var httpClient = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
// TODO: configure more client options here
var options = new AmazonIotCoreClientOptions { Sigv4 = "YOUR_API_KEY", Environment = ServerEnvironment.Production };
var client = new AmazonIotCoreClient(httpClient, options);
```

DI alternative (`services.AddAmazonIotCoreClient`):

```csharp
services.AddAmazonIotCoreClient(options =>
{
    options.Sigv4 = "YOUR_API_KEY";
    options.Environment = ServerEnvironment.Production;
    // TODO: configure more client options here
});
```

Every API group is a property on the client (e.g. `client.AcceptCertificateTransfer`). Source: `src/AmazonIotCore/AmazonIotCoreClient.cs`. The only constructor is `AmazonIotCoreClient(HttpClient httpClient, AmazonIotCoreClientOptions options)`.

All `AmazonIotCoreClientOptions` properties (source: `src/AmazonIotCore/AmazonIotCoreClientOptions.cs`):

| Property | Type |
| --- | --- |
| `Environment` | `ServerEnvironment` |
| `Retry` | `RetryOptions` |
| `Logging` | `LoggingOptions` |
| `TimeProvider` | `TimeProvider` |
| `Server` | `ServerOptions` |
| `Timeout` | `TimeSpan` |
| `StreamReadTimeout` | `TimeSpan` |
| `Hooks` | `IReadOnlyList<SdkHook>` |
| `Sigv4` | `string?` |
| `Sigv4Provider` | `CredentialProvider<string>?` |

`ServerEnvironment` (source: `src/AmazonIotCore/Servers/ServerEnvironment.cs`, namespace `AmazonIotCore.Servers`)

`RetryOptions` members (namespace `AmazonIotCore.Core.Configuration` — add `using AmazonIotCore.Core.Configuration;`; source: `src/AmazonIotCore/Core/Configuration/RetryOptions.cs`; every member has a default, so set only what you change, and `RetryOptions.Disabled()` turns retries off):

| Member | Type | Default |
| --- | --- | --- |
| `StatusCodesToRetry` | `IReadOnlyList<HttpStatusCode>` | 408, 425, 429, 500, 502, 503, 504 |
| `IdempotentMethods` | `IReadOnlyList<HttpMethod>` | `GET`, `HEAD`, `PUT`, `DELETE`, `OPTIONS` |
| `MaxRetries` | `int` | 3 |
| `Delay` | `TimeSpan` | 1 s |
| `BackoffFactor` | `double` | 2 |
| `MaxJitter` | `TimeSpan` | 500 ms |

---

## Error-handling model (read once — applies to every operation)

Operations are **throw-based**. On an error status the SDK throws `ApiException<TError>` (`src/AmazonIotCore/Core/Exceptions/ApiException.cs`, namespace `AmazonIotCore.Core.Exceptions`) exposing `.Error` of type `TError` beside the `StatusCode`, `Headers` and `ContentType` of the response. There are two cases:

- **Case A — typed error.** `TError` is a generated `…Error : ApiError` class (namespace `AmazonIotCore.Errors`) with status-specific `TryGet…(out …)` accessors (each returns `true` when that shape is present) plus the inherited `TryGetRawError([NotNullWhen(true)] out RawError? error)` fallback, and an exhaustive `Match` pair — `Match<TResult>(Func<T, TResult> on{Arm}…, Func<RawError, TResult> otherwise)` and its `Action` twin — with one `on…` arm per accessor, in the ordinal order of their names, and a required `otherwise` that receives the `RawError` of a status the operation does not declare. The operation blocks name the exact `TryGet…` methods and the HTTP status each maps to.
- **Case B — raw error.** `TError` is `RawError` (`src/AmazonIotCore/Core/ErrorResponse/RawError.cs`, namespace `AmazonIotCore.Core.ErrorResponse`): `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?`.

⚠ Each of the three lives in its own namespace. `src/AmazonIotCore/Core/` holds several namespaces, so a catch block naming `ApiException<T>`, a typed `{Operation}Error` and `RawError` together needs a `using` for each.

`ApiException<TError>` is one leaf of the `SdkException` family (`src/AmazonIotCore/Core/Exceptions/SdkException.cs`): a request that produced no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match its declared type as `ResponseDeserializationException`, and a required credential that is not configured, or one that could not be applied, as `AuthSchemeException`. Every one of them names the failed call. The full table is in [README → Error Handling](README.md#error-handling).

Core result and error types — public members with their **declared types**, verbatim from source:

| Type | Public members | Source |
| --- | --- | --- |
| `ApiError` — abstract base of the 446 typed error classes in `src/AmazonIotCore/Errors/` | `TryGetRawError([NotNullWhen(true)] out RawError? error): bool` | `src/AmazonIotCore/Core/ErrorResponse/ApiError.cs` |
| `RawError` | `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?` | `src/AmazonIotCore/Core/ErrorResponse/RawError.cs` |
| `ApiResult<TResponse, TError>` — what every `…AsResult` sibling returns (namespace `AmazonIotCore.Core.Models`) | `StatusCode: HttpStatusCode` · `Headers: HttpResponseHeaders` · `ContentType: MediaTypeHeaderValue?` · `TryGetResponse([MaybeNullWhen(false)] out TResponse response): bool` · `TryGetError([MaybeNullWhen(false)] out TError error): bool` · `Match<TResult>(Func<TResponse, TResult> onSuccess, Func<TError, TResult> onFailure): TResult` · `Match(Action<TResponse> onSuccess, Action<TError> onFailure): void` · `Deconstruct(out bool isSuccess, [NotNullWhen(true)] out TResponse? response, [NotNullWhen(false)] out TError? error): void` · `GetResponseOrThrow(): TResponse` | `src/AmazonIotCore/Core/Models/ApiResult.cs` |

Every accessor over a reference-type payload, on a typed error and on a `OneOf`/`AnyOf` union alike, is `[NotNullWhen(true)] out T?`: read the value inside the `if`, where the compiler has narrowed it; a value-type payload (`long`, `JsonElement`) stays a bare `out`.

Typed-error payload shapes (the `out` types in each operation page's error-accessor cells) are ordinary records/unions — no special handling. The operation's **Type sources** table gives the file that declares each one; read field names, declared types, and JSON wire names there, as for any other model.

```csharp
try
{
    var response = await client.AcceptCertificateTransfer.AcceptCertificateTransferInvoke(
        new AcceptCertificateTransferRequest { CertificateId = "some example string" });
}
catch (ApiException<AcceptCertificateTransferError> ex)
{
    // Case A — typed error
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // Handle 400
    }
    else if (ex.Error.TryGetRawError(out var raw))
    {
        // Any other error status
    }
}
catch (ApiException<RawError> ex)
{
    // Case B — raw error
    // ex.Error.StatusCode, ex.Error.ReadAsString(), ex.Error.ReadAsJson<T>()
}
```

**Every operation also has a no-throw sibling, `{Operation}AsResult`.** It takes the same parameters and returns `ApiResult<TResponse, TError>` — `Pageable<ApiResult<{Page}, TError>, {Item}>` for a paged operation — holding the response or the same `TError`, with `StatusCode` and `Headers` on a success as well as on an error. It still throws for everything except an error status. It also throws `ResponseDeserializationException` for an error status whose body does not match its declared type. Read a paged sibling with `.AsPages()`: enumerating its items directly stops at a failed page without surfacing the error.

```csharp
var result = await client.AcceptCertificateTransfer.AcceptCertificateTransferInvokeAsResult(
    new AcceptCertificateTransferRequest { CertificateId = "some example string" });
// result.StatusCode and result.Headers are set on a success and on an error
if (result.TryGetResponse(out var response))
{
    // success
}
else if (result.TryGetError(out var error))
{
    // Case A — typed error
    if (error.TryGetInvalidRequestException(out var payload))
    {
        // Handle 400
    }
    else if (error.TryGetRawError(out var raw))
    {
        // Any other error status
    }
}
```

Of **447 operations**, **446 are Case A (typed)** and **1 is Case B (raw)**.

---

## Operations — by controller (90 groups, 447 operations)

Each links to a sub-page with one row per operation: signature, the request record's required members, query-param wire names (with the serialization style where the spec declares one), return type, the `…AsResult` sibling, error Case A/B, and Case A's typed accessors with their statuses. Each operation also carries a **Type sources** table — every type it names, with the file that declares it — so resolving a body, return, or error payload to its source is a lookup, never a search. `RawError` is excluded there (its members and path are above); an operation with no table names nothing but primitives and `RawError`.

**Each row states what is specific to its operation. Everything below holds for EVERY operation unless that operation's row says otherwise, so a row silent on one of these points is telling you the default here applies — take it and move on rather than opening the source to confirm it.**

| Applies to every operation | Stated where | A row appears only when |
| --- | --- | --- |
| **Two forms** — `Op(…)` returns the response and throws on an error status; `OpAsResult(…)` takes the same parameters and returns `ApiResult<TResponse, TError>` | this page, Error-handling model | never — every operation has both; the block's **Result** line spells the sibling |
| **No SDK paging helper** — the call returns one response, not a `Pageable`, so the SDK never fetches a second page for you. | here; **dotnet-configuration-resilience** § *Pagination* (how to loop pages yourself, and the page cap) | pagination is offered — the block carries a **Pagination** bullet naming the posture (page-, offset-, cursor- or link-based, or the `page`-without-page-size case) |
| **Case B error accessors are always these four** — `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?` | the `RawError` row above | never — a `Case B` label always implies exactly these four; Case A rows list their own typed accessors |
| **Server group `Default`** — base URL per Servers & auth below | here | the operation is on another group — its block carries a **Server group** bullet |
| **Inputs are one request record** — an operation that takes input takes a single request record as its first parameter; build it with an object initializer, using the property names in the record's source (its file is in the operation's **Type sources**). A member the row does not list as required is optional or already carries the spec's default | here | never — it always holds |

**The HTTP verb and route live on the operation itself**, in the source file named at the top of its operations page. This map is method-first: the C# method is the interface you call. When something wire-level needs the route — reproducing a raw request, pointing the client at a mock, reading a provider-side log — read it from that file; do not reconstruct it from memory or infer it from the method name.

**The endpoint's behavioural prose lives there too**, as the XML `<remarks>` on the method. Rows here give you the contract — names, types, shapes, errors. Where an operation's *semantics* decide what you must pass — a parameter whose value changes server-side behaviour, an ordering or exclusivity rule between fields — that is what `<remarks>` settles; read it there rather than filling it in from memory.

| Controller (`client.X`) | Ops | Page |
| --- | --- | --- |
| `AcceptCertificateTransfer` | 1 | [map/operations/AcceptCertificateTransfer.md](map/operations/AcceptCertificateTransfer.md) |
| `ActiveViolations` | 1 | [map/operations/ActiveViolations.md](map/operations/ActiveViolations.md) |
| `AttachedPolicies` | 1 | [map/operations/AttachedPolicies.md](map/operations/AttachedPolicies.md) |
| `Audit` | 25 | [map/operations/Audit.md](map/operations/Audit.md) |
| `Authorizer` | 6 | [map/operations/Authorizer.md](map/operations/Authorizer.md) |
| `Authorizers` | 1 | [map/operations/Authorizers.md](map/operations/Authorizers.md) |
| `BehaviorModelTraining` | 1 | [map/operations/BehaviorModelTraining.md](map/operations/BehaviorModelTraining.md) |
| `BillingGroups` | 8 | [map/operations/BillingGroups.md](map/operations/BillingGroups.md) |
| `CacertificateApi` | 4 | [map/operations/CacertificateApi.md](map/operations/CacertificateApi.md) |
| `Cacertificates` | 5 | [map/operations/Cacertificates.md](map/operations/Cacertificates.md) |
| `CancelCertificateTransfer` | 1 | [map/operations/CancelCertificateTransfer.md](map/operations/CancelCertificateTransfer.md) |
| `CertificateApi` | 2 | [map/operations/CertificateApi.md](map/operations/CertificateApi.md) |
| `CertificateProviders` | 5 | [map/operations/CertificateProviders.md](map/operations/CertificateProviders.md) |
| `Certificates` | 10 | [map/operations/Certificates.md](map/operations/Certificates.md) |
| `CertificatesByCa` | 1 | [map/operations/CertificatesByCa.md](map/operations/CertificatesByCa.md) |
| `CertificatesOutGoing` | 1 | [map/operations/CertificatesOutGoing.md](map/operations/CertificatesOutGoing.md) |
| `CommandExecutions` | 3 | [map/operations/CommandExecutions.md](map/operations/CommandExecutions.md) |
| `Commands` | 5 | [map/operations/Commands.md](map/operations/Commands.md) |
| `Confirmdestination` | 1 | [map/operations/Confirmdestination.md](map/operations/Confirmdestination.md) |
| `CustomMetric` | 5 | [map/operations/CustomMetric.md](map/operations/CustomMetric.md) |
| `CustomMetrics` | 1 | [map/operations/CustomMetrics.md](map/operations/CustomMetrics.md) |
| `Data` | 4 | [map/operations/Data.md](map/operations/Data.md) |
| `DefaultAuthorizer` | 3 | [map/operations/DefaultAuthorizer.md](map/operations/DefaultAuthorizer.md) |
| `Destinations` | 8 | [map/operations/Destinations.md](map/operations/Destinations.md) |
| `Detect` | 5 | [map/operations/Detect.md](map/operations/Detect.md) |
| `DeviceProfiles` | 4 | [map/operations/DeviceProfiles.md](map/operations/DeviceProfiles.md) |
| `Dimensions` | 5 | [map/operations/Dimensions.md](map/operations/Dimensions.md) |
| `DomainConfigurations` | 5 | [map/operations/DomainConfigurations.md](map/operations/DomainConfigurations.md) |
| `DynamicThingGroups` | 3 | [map/operations/DynamicThingGroups.md](map/operations/DynamicThingGroups.md) |
| `EffectivePolicies` | 1 | [map/operations/EffectivePolicies.md](map/operations/EffectivePolicies.md) |
| `Endpoint` | 1 | [map/operations/Endpoint.md](map/operations/Endpoint.md) |
| `EventConfigurations` | 4 | [map/operations/EventConfigurations.md](map/operations/EventConfigurations.md) |
| `FleetMetric` | 5 | [map/operations/FleetMetric.md](map/operations/FleetMetric.md) |
| `FleetMetrics` | 1 | [map/operations/FleetMetrics.md](map/operations/FleetMetrics.md) |
| `FuotaTasks` | 6 | [map/operations/FuotaTasks.md](map/operations/FuotaTasks.md) |
| `Indexing` | 2 | [map/operations/Indexing.md](map/operations/Indexing.md) |
| `Indices` | 7 | [map/operations/Indices.md](map/operations/Indices.md) |
| `JobTemplates` | 4 | [map/operations/JobTemplates.md](map/operations/JobTemplates.md) |
| `Jobs` | 13 | [map/operations/Jobs.md](map/operations/Jobs.md) |
| `KeysAndCertificate` | 1 | [map/operations/KeysAndCertificate.md](map/operations/KeysAndCertificate.md) |
| `LogLevels` | 6 | [map/operations/LogLevels.md](map/operations/LogLevels.md) |
| `LoggingOptionsApi` | 2 | [map/operations/LoggingOptionsApi.md](map/operations/LoggingOptionsApi.md) |
| `ManagedJobTemplates` | 2 | [map/operations/ManagedJobTemplates.md](map/operations/ManagedJobTemplates.md) |
| `MetricValues` | 1 | [map/operations/MetricValues.md](map/operations/MetricValues.md) |
| `Mitigationactions` | 5 | [map/operations/Mitigationactions.md](map/operations/Mitigationactions.md) |
| `MulticastGroups` | 8 | [map/operations/MulticastGroups.md](map/operations/MulticastGroups.md) |
| `NetworkAnalyzerConfigurationsApi` | 5 | [map/operations/NetworkAnalyzerConfigurationsApi.md](map/operations/NetworkAnalyzerConfigurationsApi.md) |
| `Operations` | 52 | [map/operations/Operations.md](map/operations/Operations.md) |
| `OtaUpdates` | 4 | [map/operations/OtaUpdates.md](map/operations/OtaUpdates.md) |
| `Packages` | 5 | [map/operations/Packages.md](map/operations/Packages.md) |
| `PartnerAccounts` | 5 | [map/operations/PartnerAccounts.md](map/operations/PartnerAccounts.md) |
| `Policies` | 9 | [map/operations/Policies.md](map/operations/Policies.md) |
| `PolicyPrincipals` | 1 | [map/operations/PolicyPrincipals.md](map/operations/PolicyPrincipals.md) |
| `PolicyTargets` | 1 | [map/operations/PolicyTargets.md](map/operations/PolicyTargets.md) |
| `PositionConfigurations` | 3 | [map/operations/PositionConfigurations.md](map/operations/PositionConfigurations.md) |
| `PrincipalPolicies` | 3 | [map/operations/PrincipalPolicies.md](map/operations/PrincipalPolicies.md) |
| `Principals` | 5 | [map/operations/Principals.md](map/operations/Principals.md) |
| `ProvisioningTemplates` | 10 | [map/operations/ProvisioningTemplates.md](map/operations/ProvisioningTemplates.md) |
| `Registrationcode` | 2 | [map/operations/Registrationcode.md](map/operations/Registrationcode.md) |
| `RejectCertificateTransfer` | 1 | [map/operations/RejectCertificateTransfer.md](map/operations/RejectCertificateTransfer.md) |
| `RoleAliases` | 5 | [map/operations/RoleAliases.md](map/operations/RoleAliases.md) |
| `Rules` | 7 | [map/operations/Rules.md](map/operations/Rules.md) |
| `SecurityProfileBehaviors` | 1 | [map/operations/SecurityProfileBehaviors.md](map/operations/SecurityProfileBehaviors.md) |
| `SecurityProfiles` | 8 | [map/operations/SecurityProfiles.md](map/operations/SecurityProfiles.md) |
| `SecurityProfilesForTarget` | 1 | [map/operations/SecurityProfilesForTarget.md](map/operations/SecurityProfilesForTarget.md) |
| `ServiceProfiles` | 4 | [map/operations/ServiceProfiles.md](map/operations/ServiceProfiles.md) |
| `Session` | 3 | [map/operations/Session.md](map/operations/Session.md) |
| `Shadows` | 3 | [map/operations/Shadows.md](map/operations/Shadows.md) |
| `Streams` | 5 | [map/operations/Streams.md](map/operations/Streams.md) |
| `Suitedefinitions` | 5 | [map/operations/Suitedefinitions.md](map/operations/Suitedefinitions.md) |
| `Suiteruns` | 3 | [map/operations/Suiteruns.md](map/operations/Suiteruns.md) |
| `Tags` | 7 | [map/operations/Tags.md](map/operations/Tags.md) |
| `TargetPolicies` | 2 | [map/operations/TargetPolicies.md](map/operations/TargetPolicies.md) |
| `Tasks` | 3 | [map/operations/Tasks.md](map/operations/Tasks.md) |
| `TestAuthorization` | 1 | [map/operations/TestAuthorization.md](map/operations/TestAuthorization.md) |
| `ThingGroups` | 10 | [map/operations/ThingGroups.md](map/operations/ThingGroups.md) |
| `ThingRegistrationTasks` | 5 | [map/operations/ThingRegistrationTasks.md](map/operations/ThingRegistrationTasks.md) |
| `ThingTypes` | 6 | [map/operations/ThingTypes.md](map/operations/ThingTypes.md) |
| `Things` | 21 | [map/operations/Things.md](map/operations/Things.md) |
| `TransferCertificate` | 1 | [map/operations/TransferCertificate.md](map/operations/TransferCertificate.md) |
| `Untag` | 1 | [map/operations/Untag.md](map/operations/Untag.md) |
| `V2LoggingLevel` | 3 | [map/operations/V2LoggingLevel.md](map/operations/V2LoggingLevel.md) |
| `V2LoggingOptions` | 2 | [map/operations/V2LoggingOptions.md](map/operations/V2LoggingOptions.md) |
| `Versions` | 14 | [map/operations/Versions.md](map/operations/Versions.md) |
| `ViolationEvents` | 1 | [map/operations/ViolationEvents.md](map/operations/ViolationEvents.md) |
| `Violations` | 1 | [map/operations/Violations.md](map/operations/Violations.md) |
| `WirelessDeviceImportTaskApi` | 6 | [map/operations/WirelessDeviceImportTaskApi.md](map/operations/WirelessDeviceImportTaskApi.md) |
| `WirelessDevices` | 9 | [map/operations/WirelessDevices.md](map/operations/WirelessDevices.md) |
| `WirelessGatewayTaskDefinitions` | 4 | [map/operations/WirelessGatewayTaskDefinitions.md](map/operations/WirelessGatewayTaskDefinitions.md) |
| `WirelessGateways` | 5 | [map/operations/WirelessGateways.md](map/operations/WirelessGateways.md) |

---

## Models — where they live, how to build them

**Shapes live only in the source.** Every file under `src/AmazonIotCore/Models/`, `src/AmazonIotCore/Errors/` and `src/AmazonIotCore/Requests/` declares exactly one public type, named after the file, and no two share a name — so a type name *is* its path. Take it from the operation's **Type sources** table, or build it from the kind's directory below. Never grep for a type.

| Group | Count | Directory (file = `<TypeName>.cs`) |
| --- | --- | --- |
| Records (plain `record` data models) | 901 | `src/AmazonIotCore/Models/` |
| Enums (`OpenStringEnum<T>` / `OpenIntEnum<T>`) — C# member names + wire values | 239 | `src/AmazonIotCore/Models/Enums/` |
| Typed error classes (`: ApiError`, one per Case A operation) | 446 | `src/AmazonIotCore/Errors/` |
| Request records (one per operation that takes input; never serialized) | 433 | `src/AmazonIotCore/Requests/` — a controller's records sit in a folder named after it (an operation with several tags is filed under the first tag it declares) |

Conventions: records are immutable, `init`-only; `required` properties must be set in the object initializer; `T?` is optional. A field's wire name is its `[JsonPropertyName]` and often differs from the C# name (`AmountInCents` ↔ `amount_in_cents`) — read it off the property, don't derive it. `OneOf`/`AnyOf` unions wrap `Optional<T>` variants — build via static factory or implicit conversion, read one variant via `TryGet…(out …)` or branch over all of them with the generated `Match`, which takes one `on{Variant}` handler per variant in declaration order and then `otherwise`, which receives the raw `JsonElement` of a value the SDK could not place: unions are open on read, so an unrecognised discriminator value or a body no variant accepts lands in `TryGetUnknown(out JsonElement)` and re-serializes verbatim; pass handlers by name, and treat an added or moved variant as a breaking change; `AllOf` compositions are not unions — every constituent is a `required` property, so set them all, and those constituent properties carry no `[JsonPropertyName]` and have no wire name of their own, because the generated converter flattens each constituent's own fields directly into the one parent JSON object. Enums are **not** C# enums — use the static members, whose names are PascalCase even when the wire value isn't (`CollectionMethod.Invoice`, not `.invoice`); there is no public factory, so resolve a raw value with `TryGetKnownValue` and branch with the generated `Match`, whose `otherwise` arm receives any value the SDK does not declare.

Namespaces by content type (add `using` accordingly):

| Contents | Namespace |
| --- | --- |
| Client & options (root) | `AmazonIotCore` |
| Operation controllers (`src/AmazonIotCore/Api/`) | `AmazonIotCore.Api` |
| Records (`src/AmazonIotCore/Models/`) | `AmazonIotCore.Models` |
| Enums (`src/AmazonIotCore/Models/Enums/`) | `AmazonIotCore.Models.Enums` |
| Error classes (`src/AmazonIotCore/Errors/`) | `AmazonIotCore.Errors` |
| Request records (`src/AmazonIotCore/Requests/`) | `AmazonIotCore.Requests` — plus `.<Controller>` for a controller's records (an operation with several tags is filed under the first tag it declares) |

---

## Servers & auth

**API key (header `Authorization`).** Set `options.Sigv4 = "<api_key>"`, or `options.Sigv4Provider` to a delegate asked on every request; sent as the `Authorization` request header. AWS Signature Version 4. The Authorization header carries an AWS4-HMAC-SHA256 signature over the canonical request, with X-Amz-Date (and X-Amz-Security-Token for temporary credentials). Not a bearer token.

Operation blocks name their credential in an **Auth** bullet; an operation whose spec declares no scheme carries no such bullet.

- `AND` — every credential listed must be configured; the call fails before anything is sent, naming each one that is not.
- `OR` — the first configured credential that applies is sent, in the order listed; a configured one that fails falls through to the next; when none is configured the call fails before anything is sent, naming all of them.
- `OR anonymous` — the operation accepts anonymous callers: it is authenticated when a whole alternative listed before it is configured (every credential in an AND group), and sent without credentials otherwise.
- `(scopes: …)` — the OAuth2 scopes the operation's token is requested with; a client-credentials scheme mints one token per scope set.

A required credential you never configured fails the call with `AuthSchemeException` before anything is sent, so a `401` on an operation that requires a credential means the server rejected the one that was sent. A credential option left `null` is read from an environment variable when the client is constructed; the README's **Credentials from environment variables** table names them. A value set in code always wins, including the placeholder assignments in the **Getting a client** sample; delete the line for any credential you supply through an environment variable.

**Environments.** `options.Environment` selects the target environment (`src/AmazonIotCore/Servers/ServerEnvironment.cs`):

| Environment | Hosting |
| --- | --- |
| `ServerEnvironment.Production` *(default)* | — |

**6 server groups.** Base-URL templates and override points (`options.Server.…`):

| Group | `Production` base URL | Override point |
| --- | --- | --- |
| `Default` | `https://iot.{region}.amazonaws.com` | `options.Server.Default.Production.BaseUrl` |
| `Secondary` | `https://api.iotwireless.{region}.amazonaws.com` | `options.Server.Secondary.Production.BaseUrl` |
| `SecondaryAwsIoTJobsApi` | `https://data.jobs.iot.{region}.amazonaws.com` | `options.Server.SecondaryAwsIoTJobsApi.Production.BaseUrl` |
| `Tertiary` | `https://api.tunneling.iot.{region}.amazonaws.com` | `options.Server.Tertiary.Production.BaseUrl` |
| `Quaternary` | `https://data-ats.iot.{region}.amazonaws.com` | `options.Server.Quaternary.Production.BaseUrl` |
| `Quinary` | `https://api.iotdeviceadvisor.{region}.amazonaws.com` | `options.Server.Quinary.Production.BaseUrl` |

`Default` · `Production` template variables: `{region}` defaults to `"us-east-1"` — override `options.Server.Default.Production.Region`.

`Secondary` · `Production` template variables: `{region}` defaults to `"us-east-1"` — override `options.Server.Secondary.Production.Region`.

`SecondaryAwsIoTJobsApi` · `Production` template variables: `{region}` defaults to `"us-east-1"` — override `options.Server.SecondaryAwsIoTJobsApi.Production.Region`.

`Tertiary` · `Production` template variables: `{region}` defaults to `"us-east-1"` — override `options.Server.Tertiary.Production.Region`.

`Quaternary` · `Production` template variables: `{region}` defaults to `"us-east-1"` — override `options.Server.Quaternary.Production.Region`.

`Quinary` · `Production` template variables: `{region}` defaults to `"us-east-1"` — override `options.Server.Quinary.Production.Region`.

Retry/resilience is configurable via `options.Retry` (`RetryOptions`) and `options.Timeout`, the per-attempt timeout.

