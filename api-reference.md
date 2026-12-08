# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonIotCoreClient](src/AmazonIotCore/AmazonIotCoreClient.cs)

## AcceptCertificateTransfer

> Source: [AcceptCertificateTransfer](src/AmazonIotCore/Api/AcceptCertificateTransfer.cs)

<details>
<summary><code>Task&lt;string&gt; AcceptCertificateTransferInvoke(AcceptCertificateTransferRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts a pending certificate transfer. The default state of the certificate is INACTIVE. To check for pending certificate transfers, call ListCertificates to enumerate your certificates. Requires permission to access the AcceptCertificateTransfer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AcceptCertificateTransfer.AcceptCertificateTransferInvoke(
        new AcceptCertificateTransferRequest { CertificateId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<AcceptCertificateTransferError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptCertificateTransferRequest](src/AmazonIotCore/Requests/AcceptCertificateTransfer/AcceptCertificateTransferRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AcceptCertificateTransferError](src/AmazonIotCore/Errors/AcceptCertificateTransferError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ActiveViolations

> Source: [ActiveViolations](src/AmazonIotCore/Api/ActiveViolations.cs)

<details>
<summary><code>Task&lt;ListActiveViolationsResponse&gt; ListActiveViolations(ListActiveViolationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Lists the active violations for a given Device Defender security profile. Requires permission to access the ListActiveViolations action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ActiveViolations.ListActiveViolations(new ListActiveViolationsRequest());
    // TODO: Handle 'response' of type ListActiveViolationsResponse
}
catch (ApiException<ListActiveViolationsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListActiveViolationsRequest](src/AmazonIotCore/Requests/ActiveViolations/ListActiveViolationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListActiveViolationsResponse](src/AmazonIotCore/Models/ListActiveViolationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListActiveViolationsError](src/AmazonIotCore/Errors/ListActiveViolationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AttachedPolicies

> Source: [AttachedPolicies](src/AmazonIotCore/Api/AttachedPolicies.cs)

<details>
<summary><code>Task&lt;ListAttachedPoliciesResponse&gt; ListAttachedPolicies(ListAttachedPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the policies attached to the specified thing group. Requires permission to access the ListAttachedPolicies action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AttachedPolicies.ListAttachedPolicies(new ListAttachedPoliciesRequest
    {
        Target = "some example string",
    });
    // TODO: Handle 'response' of type ListAttachedPoliciesResponse
}
catch (ApiException<ListAttachedPoliciesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAttachedPoliciesRequest](src/AmazonIotCore/Requests/AttachedPolicies/ListAttachedPoliciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAttachedPoliciesResponse](src/AmazonIotCore/Models/ListAttachedPoliciesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListAttachedPoliciesError](src/AmazonIotCore/Errors/ListAttachedPoliciesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Audit

> Source: [Audit](src/AmazonIotCore/Api/Audit.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CancelAuditMitigationActionsTask(CancelAuditMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a mitigation action task that is in progress. If the task is not in progress, an InvalidRequestException occurs. Requires permission to access the CancelAuditMitigationActionsTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.CancelAuditMitigationActionsTask(new CancelAuditMitigationActionsTaskRequest
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CancelAuditMitigationActionsTaskError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelAuditMitigationActionsTaskRequest](src/AmazonIotCore/Requests/Audit/CancelAuditMitigationActionsTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CancelAuditMitigationActionsTaskError](src/AmazonIotCore/Errors/CancelAuditMitigationActionsTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CancelAuditTask(CancelAuditTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels an audit that is in progress. The audit can be either scheduled or on demand. If the audit isn't in progress, an "InvalidRequestException" occurs. Requires permission to access the CancelAuditTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.CancelAuditTask(new CancelAuditTaskRequest { TaskId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CancelAuditTaskError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelAuditTaskRequest](src/AmazonIotCore/Requests/Audit/CancelAuditTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CancelAuditTaskError](src/AmazonIotCore/Errors/CancelAuditTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CreateAuditSuppression(CreateAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a Device Defender audit suppression. Requires permission to access the CreateAuditSuppression action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.CreateAuditSuppression(new CreateAuditSuppressionRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CreateAuditSuppressionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAuditSuppressionRequest](src/AmazonIotCore/Requests/Audit/CreateAuditSuppressionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateAuditSuppressionError](src/AmazonIotCore/Errors/CreateAuditSuppressionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateScheduledAuditResponse&gt; CreateScheduledAudit(CreateScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a scheduled audit that is run at a specified time interval. Requires permission to access the CreateScheduledAudit action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.CreateScheduledAudit(new CreateScheduledAuditRequest
    {
        ScheduledAuditName = "some example string",
    });
    // TODO: Handle 'response' of type CreateScheduledAuditResponse
}
catch (ApiException<CreateScheduledAuditError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateScheduledAuditRequest](src/AmazonIotCore/Requests/Audit/CreateScheduledAuditRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateScheduledAuditResponse](src/AmazonIotCore/Models/CreateScheduledAuditResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateScheduledAuditError](src/AmazonIotCore/Errors/CreateScheduledAuditError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAccountAuditConfiguration(DeleteAccountAuditConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Restores the default settings for Device Defender audits for this account. Any configuration data you entered is deleted and all audit checks are reset to disabled. Requires permission to access the DeleteAccountAuditConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.DeleteAccountAuditConfiguration(new DeleteAccountAuditConfigurationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAccountAuditConfigurationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccountAuditConfigurationRequest](src/AmazonIotCore/Requests/Audit/DeleteAccountAuditConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteAccountAuditConfigurationError](src/AmazonIotCore/Errors/DeleteAccountAuditConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAuditSuppression(DeleteAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a Device Defender audit suppression. Requires permission to access the DeleteAuditSuppression action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.DeleteAuditSuppression(new DeleteAuditSuppressionRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAuditSuppressionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAuditSuppressionRequest](src/AmazonIotCore/Requests/Audit/DeleteAuditSuppressionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteAuditSuppressionError](src/AmazonIotCore/Errors/DeleteAuditSuppressionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteScheduledAudit(DeleteScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a scheduled audit. Requires permission to access the DeleteScheduledAudit action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.DeleteScheduledAudit(new DeleteScheduledAuditRequest
    {
        ScheduledAuditName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteScheduledAuditError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteScheduledAuditRequest](src/AmazonIotCore/Requests/Audit/DeleteScheduledAuditRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteScheduledAuditError](src/AmazonIotCore/Errors/DeleteScheduledAuditError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAccountAuditConfigurationResponse&gt; DescribeAccountAuditConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the Device Defender audit settings for this account. Settings include how audit notifications are sent and which audit checks are enabled or disabled. Requires permission to access the DescribeAccountAuditConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.DescribeAccountAuditConfiguration();
    // TODO: Handle 'response' of type DescribeAccountAuditConfigurationResponse
}
catch (ApiException<DescribeAccountAuditConfigurationError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAccountAuditConfigurationResponse](src/AmazonIotCore/Models/DescribeAccountAuditConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeAccountAuditConfigurationError](src/AmazonIotCore/Errors/DescribeAccountAuditConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAuditFindingResponse&gt; DescribeAuditFinding(DescribeAuditFindingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a single audit finding. Properties include the reason for noncompliance, the severity of the issue, and the start time when the audit that returned the finding. Requires permission to access the DescribeAuditFinding action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.DescribeAuditFinding(new DescribeAuditFindingRequest
    {
        FindingId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeAuditFindingResponse
}
catch (ApiException<DescribeAuditFindingError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAuditFindingRequest](src/AmazonIotCore/Requests/Audit/DescribeAuditFindingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAuditFindingResponse](src/AmazonIotCore/Models/DescribeAuditFindingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeAuditFindingError](src/AmazonIotCore/Errors/DescribeAuditFindingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAuditMitigationActionsTaskResponse&gt; DescribeAuditMitigationActionsTask(DescribeAuditMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about an audit mitigation task that is used to apply mitigation actions to a set of audit findings. Properties include the actions being applied, the audit checks to which they're being applied, the task status, and aggregated task statistics.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.DescribeAuditMitigationActionsTask(new DescribeAuditMitigationActionsTaskRequest
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeAuditMitigationActionsTaskResponse
}
catch (ApiException<DescribeAuditMitigationActionsTaskError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAuditMitigationActionsTaskRequest](src/AmazonIotCore/Requests/Audit/DescribeAuditMitigationActionsTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAuditMitigationActionsTaskResponse](src/AmazonIotCore/Models/DescribeAuditMitigationActionsTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeAuditMitigationActionsTaskError](src/AmazonIotCore/Errors/DescribeAuditMitigationActionsTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAuditSuppressionResponse&gt; DescribeAuditSuppression(DescribeAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a Device Defender audit suppression.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.DescribeAuditSuppression(new DescribeAuditSuppressionRequest());
    // TODO: Handle 'response' of type DescribeAuditSuppressionResponse
}
catch (ApiException<DescribeAuditSuppressionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAuditSuppressionRequest](src/AmazonIotCore/Requests/Audit/DescribeAuditSuppressionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAuditSuppressionResponse](src/AmazonIotCore/Models/DescribeAuditSuppressionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeAuditSuppressionError](src/AmazonIotCore/Errors/DescribeAuditSuppressionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAuditTaskResponse&gt; DescribeAuditTask(DescribeAuditTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a Device Defender audit. Requires permission to access the DescribeAuditTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.DescribeAuditTask(new DescribeAuditTaskRequest
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeAuditTaskResponse
}
catch (ApiException<DescribeAuditTaskError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAuditTaskRequest](src/AmazonIotCore/Requests/Audit/DescribeAuditTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAuditTaskResponse](src/AmazonIotCore/Models/DescribeAuditTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeAuditTaskError](src/AmazonIotCore/Errors/DescribeAuditTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeScheduledAuditResponse&gt; DescribeScheduledAudit(DescribeScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a scheduled audit. Requires permission to access the DescribeScheduledAudit action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.DescribeScheduledAudit(new DescribeScheduledAuditRequest
    {
        ScheduledAuditName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeScheduledAuditResponse
}
catch (ApiException<DescribeScheduledAuditError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeScheduledAuditRequest](src/AmazonIotCore/Requests/Audit/DescribeScheduledAuditRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeScheduledAuditResponse](src/AmazonIotCore/Models/DescribeScheduledAuditResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeScheduledAuditError](src/AmazonIotCore/Errors/DescribeScheduledAuditError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAuditFindingsResponse&gt; ListAuditFindings(ListAuditFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the findings (results) of a Device Defender audit or of the audits performed during a specified time period. (Findings are retained for 90 days.) Requires permission to access the ListAuditFindings action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.ListAuditFindings(new ListAuditFindingsRequest());
    // TODO: Handle 'response' of type ListAuditFindingsResponse
}
catch (ApiException<ListAuditFindingsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAuditFindingsRequest](src/AmazonIotCore/Requests/Audit/ListAuditFindingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAuditFindingsResponse](src/AmazonIotCore/Models/ListAuditFindingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListAuditFindingsError](src/AmazonIotCore/Errors/ListAuditFindingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAuditMitigationActionsExecutionsResponse&gt; ListAuditMitigationActionsExecutions(ListAuditMitigationActionsExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the status of audit mitigation action tasks that were executed. Requires permission to access the ListAuditMitigationActionsExecutions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.ListAuditMitigationActionsExecutions(
        new ListAuditMitigationActionsExecutionsRequest
        {
            TaskId = "some example string",
            FindingId = "some example string",
        });
    // TODO: Handle 'response' of type ListAuditMitigationActionsExecutionsResponse
}
catch (ApiException<ListAuditMitigationActionsExecutionsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAuditMitigationActionsExecutionsRequest](src/AmazonIotCore/Requests/Audit/ListAuditMitigationActionsExecutionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAuditMitigationActionsExecutionsResponse](src/AmazonIotCore/Models/ListAuditMitigationActionsExecutionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListAuditMitigationActionsExecutionsError](src/AmazonIotCore/Errors/ListAuditMitigationActionsExecutionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAuditMitigationActionsTasksResponse&gt; ListAuditMitigationActionsTasks(ListAuditMitigationActionsTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of audit mitigation action tasks that match the specified filters. Requires permission to access the ListAuditMitigationActionsTasks action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.ListAuditMitigationActionsTasks(new ListAuditMitigationActionsTasksRequest
    {
        StartTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        EndTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
    });
    // TODO: Handle 'response' of type ListAuditMitigationActionsTasksResponse
}
catch (ApiException<ListAuditMitigationActionsTasksError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAuditMitigationActionsTasksRequest](src/AmazonIotCore/Requests/Audit/ListAuditMitigationActionsTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAuditMitigationActionsTasksResponse](src/AmazonIotCore/Models/ListAuditMitigationActionsTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListAuditMitigationActionsTasksError](src/AmazonIotCore/Errors/ListAuditMitigationActionsTasksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAuditSuppressionsResponse&gt; ListAuditSuppressions(ListAuditSuppressionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists your Device Defender audit listings. Requires permission to access the ListAuditSuppressions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.ListAuditSuppressions(new ListAuditSuppressionsRequest());
    // TODO: Handle 'response' of type ListAuditSuppressionsResponse
}
catch (ApiException<ListAuditSuppressionsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAuditSuppressionsRequest](src/AmazonIotCore/Requests/Audit/ListAuditSuppressionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAuditSuppressionsResponse](src/AmazonIotCore/Models/ListAuditSuppressionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListAuditSuppressionsError](src/AmazonIotCore/Errors/ListAuditSuppressionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAuditTasksResponse&gt; ListAuditTasks(ListAuditTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Device Defender audits that have been performed during a given time period. Requires permission to access the ListAuditTasks action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.ListAuditTasks(new ListAuditTasksRequest
    {
        StartTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        EndTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
    });
    // TODO: Handle 'response' of type ListAuditTasksResponse
}
catch (ApiException<ListAuditTasksError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAuditTasksRequest](src/AmazonIotCore/Requests/Audit/ListAuditTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAuditTasksResponse](src/AmazonIotCore/Models/ListAuditTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListAuditTasksError](src/AmazonIotCore/Errors/ListAuditTasksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRelatedResourcesForAuditFindingResponse&gt; ListRelatedResourcesForAuditFinding(ListRelatedResourcesForAuditFindingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The related resources of an Audit finding. The following resources can be returned from calling this API: DEVICE_CERTIFICATE CA_CERTIFICATE IOT_POLICY COGNITO_IDENTITY_POOL CLIENT_ID ACCOUNT_SETTINGS ROLE_ALIAS IAM_ROLE ISSUER_CERTIFICATE This API is similar to DescribeAuditFinding's RelatedResources but provides pagination and is not limited to 10 resources. When calling DescribeAuditFinding for the intermediate CA revoked for active device certificates check, RelatedResources will not be populated. You must use this API, ListRelatedResourcesForAuditFinding, to list the certificates.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.ListRelatedResourcesForAuditFinding(new ListRelatedResourcesForAuditFindingRequest
    {
        FindingId = "some example string",
    });
    // TODO: Handle 'response' of type ListRelatedResourcesForAuditFindingResponse
}
catch (ApiException<ListRelatedResourcesForAuditFindingError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRelatedResourcesForAuditFindingRequest](src/AmazonIotCore/Requests/Audit/ListRelatedResourcesForAuditFindingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRelatedResourcesForAuditFindingResponse](src/AmazonIotCore/Models/ListRelatedResourcesForAuditFindingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListRelatedResourcesForAuditFindingError](src/AmazonIotCore/Errors/ListRelatedResourcesForAuditFindingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListScheduledAuditsResponse&gt; ListScheduledAudits(ListScheduledAuditsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of your scheduled audits. Requires permission to access the ListScheduledAudits action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.ListScheduledAudits(new ListScheduledAuditsRequest());
    // TODO: Handle 'response' of type ListScheduledAuditsResponse
}
catch (ApiException<ListScheduledAuditsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListScheduledAuditsRequest](src/AmazonIotCore/Requests/Audit/ListScheduledAuditsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListScheduledAuditsResponse](src/AmazonIotCore/Models/ListScheduledAuditsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListScheduledAuditsError](src/AmazonIotCore/Errors/ListScheduledAuditsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartAuditMitigationActionsTaskResponse&gt; StartAuditMitigationActionsTask(StartAuditMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a task that applies a set of mitigation actions to the specified target. Requires permission to access the StartAuditMitigationActionsTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.StartAuditMitigationActionsTask(new StartAuditMitigationActionsTaskRequest
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type StartAuditMitigationActionsTaskResponse
}
catch (ApiException<StartAuditMitigationActionsTaskError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartAuditMitigationActionsTaskRequest](src/AmazonIotCore/Requests/Audit/StartAuditMitigationActionsTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartAuditMitigationActionsTaskResponse](src/AmazonIotCore/Models/StartAuditMitigationActionsTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[StartAuditMitigationActionsTaskError](src/AmazonIotCore/Errors/StartAuditMitigationActionsTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartOnDemandAuditTaskResponse&gt; StartOnDemandAuditTask(StartOnDemandAuditTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an on-demand Device Defender audit. Requires permission to access the StartOnDemandAuditTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.StartOnDemandAuditTask(new StartOnDemandAuditTaskRequest());
    // TODO: Handle 'response' of type StartOnDemandAuditTaskResponse
}
catch (ApiException<StartOnDemandAuditTaskError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartOnDemandAuditTaskRequest](src/AmazonIotCore/Requests/Audit/StartOnDemandAuditTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartOnDemandAuditTaskResponse](src/AmazonIotCore/Models/StartOnDemandAuditTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[StartOnDemandAuditTaskError](src/AmazonIotCore/Errors/StartOnDemandAuditTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateAccountAuditConfiguration(UpdateAccountAuditConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures or reconfigures the Device Defender audit settings for this account. Settings include how audit notifications are sent and which audit checks are enabled or disabled. Requires permission to access the UpdateAccountAuditConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.UpdateAccountAuditConfiguration(new UpdateAccountAuditConfigurationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateAccountAuditConfigurationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAccountAuditConfigurationRequest](src/AmazonIotCore/Requests/Audit/UpdateAccountAuditConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateAccountAuditConfigurationError](src/AmazonIotCore/Errors/UpdateAccountAuditConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateAuditSuppression(UpdateAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a Device Defender audit suppression.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.UpdateAuditSuppression(new UpdateAuditSuppressionRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateAuditSuppressionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAuditSuppressionRequest](src/AmazonIotCore/Requests/Audit/UpdateAuditSuppressionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateAuditSuppressionError](src/AmazonIotCore/Errors/UpdateAuditSuppressionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateScheduledAuditResponse&gt; UpdateScheduledAudit(UpdateScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a scheduled audit, including which checks are performed and how often the audit takes place. Requires permission to access the UpdateScheduledAudit action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.UpdateScheduledAudit(new UpdateScheduledAuditRequest
    {
        ScheduledAuditName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateScheduledAuditResponse
}
catch (ApiException<UpdateScheduledAuditError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateScheduledAuditRequest](src/AmazonIotCore/Requests/Audit/UpdateScheduledAuditRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateScheduledAuditResponse](src/AmazonIotCore/Models/UpdateScheduledAuditResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateScheduledAuditError](src/AmazonIotCore/Errors/UpdateScheduledAuditError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Authorizer

> Source: [Authorizer](src/AmazonIotCore/Api/Authorizer.cs)

<details>
<summary><code>Task&lt;CreateAuthorizerResponse&gt; CreateAuthorizer(CreateAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an authorizer. Requires permission to access the CreateAuthorizer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Authorizer.CreateAuthorizer(new CreateAuthorizerRequest
    {
        AuthorizerName = "some example string",
    });
    // TODO: Handle 'response' of type CreateAuthorizerResponse
}
catch (ApiException<CreateAuthorizerError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAuthorizerRequest](src/AmazonIotCore/Requests/Authorizer/CreateAuthorizerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAuthorizerResponse](src/AmazonIotCore/Models/CreateAuthorizerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateAuthorizerError](src/AmazonIotCore/Errors/CreateAuthorizerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAuthorizer(DeleteAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an authorizer. Requires permission to access the DeleteAuthorizer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Authorizer.DeleteAuthorizer(new DeleteAuthorizerRequest
    {
        AuthorizerName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAuthorizerError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAuthorizerRequest](src/AmazonIotCore/Requests/Authorizer/DeleteAuthorizerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteAuthorizerError](src/AmazonIotCore/Errors/DeleteAuthorizerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAuthorizerResponse&gt; DescribeAuthorizer(DescribeAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes an authorizer. Requires permission to access the DescribeAuthorizer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Authorizer.DescribeAuthorizer(new DescribeAuthorizerRequest
    {
        AuthorizerName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeAuthorizerResponse
}
catch (ApiException<DescribeAuthorizerError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAuthorizerRequest](src/AmazonIotCore/Requests/Authorizer/DescribeAuthorizerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAuthorizerResponse](src/AmazonIotCore/Models/DescribeAuthorizerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeAuthorizerError](src/AmazonIotCore/Errors/DescribeAuthorizerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAuthorizersResponse&gt; ListAuthorizers(ListAuthorizersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the authorizers registered in your account. Requires permission to access the ListAuthorizers action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Authorizer.ListAuthorizers(new ListAuthorizersRequest());
    // TODO: Handle 'response' of type ListAuthorizersResponse
}
catch (ApiException<ListAuthorizersError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAuthorizersRequest](src/AmazonIotCore/Requests/Authorizer/ListAuthorizersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAuthorizersResponse](src/AmazonIotCore/Models/ListAuthorizersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListAuthorizersError](src/AmazonIotCore/Errors/ListAuthorizersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TestInvokeAuthorizerResponse&gt; TestInvokeAuthorizer(TestInvokeAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tests a custom authorization behavior by invoking a specified custom authorizer. Use this to test and debug the custom authorization behavior of devices that connect to the IoT device gateway. Requires permission to access the TestInvokeAuthorizer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Authorizer.TestInvokeAuthorizer(new TestInvokeAuthorizerRequest
    {
        AuthorizerName = "some example string",
    });
    // TODO: Handle 'response' of type TestInvokeAuthorizerResponse
}
catch (ApiException<TestInvokeAuthorizerError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TestInvokeAuthorizerRequest](src/AmazonIotCore/Requests/Authorizer/TestInvokeAuthorizerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TestInvokeAuthorizerResponse](src/AmazonIotCore/Models/TestInvokeAuthorizerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[TestInvokeAuthorizerError](src/AmazonIotCore/Errors/TestInvokeAuthorizerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAuthorizerResponse&gt; UpdateAuthorizer(UpdateAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an authorizer. Requires permission to access the UpdateAuthorizer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Authorizer.UpdateAuthorizer(new UpdateAuthorizerRequest
    {
        AuthorizerName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAuthorizerResponse
}
catch (ApiException<UpdateAuthorizerError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAuthorizerRequest](src/AmazonIotCore/Requests/Authorizer/UpdateAuthorizerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAuthorizerResponse](src/AmazonIotCore/Models/UpdateAuthorizerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateAuthorizerError](src/AmazonIotCore/Errors/UpdateAuthorizerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Authorizers

> Source: [Authorizers](src/AmazonIotCore/Api/Authorizers.cs)

<details>
<summary><code>Task&lt;ListAuthorizersResponse&gt; ListAuthorizers2(ListAuthorizers2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the authorizers registered in your account. Requires permission to access the ListAuthorizers action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Authorizers.ListAuthorizers2(new ListAuthorizers2Request());
    // TODO: Handle 'response' of type ListAuthorizersResponse
}
catch (ApiException<ListAuthorizers2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAuthorizers2Request](src/AmazonIotCore/Requests/Authorizers/ListAuthorizers2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAuthorizersResponse](src/AmazonIotCore/Models/ListAuthorizersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListAuthorizers2Error](src/AmazonIotCore/Errors/ListAuthorizers2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## BehaviorModelTraining

> Source: [BehaviorModelTraining](src/AmazonIotCore/Api/BehaviorModelTraining.cs)

<details>
<summary><code>Task&lt;GetBehaviorModelTrainingSummariesResponse&gt; GetBehaviorModelTrainingSummaries(GetBehaviorModelTrainingSummariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Returns a Device Defender's ML Detect Security Profile training model's status. Requires permission to access the GetBehaviorModelTrainingSummaries action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BehaviorModelTraining.GetBehaviorModelTrainingSummaries(
        new GetBehaviorModelTrainingSummariesRequest());
    // TODO: Handle 'response' of type GetBehaviorModelTrainingSummariesResponse
}
catch (ApiException<GetBehaviorModelTrainingSummariesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBehaviorModelTrainingSummariesRequest](src/AmazonIotCore/Requests/BehaviorModelTraining/GetBehaviorModelTrainingSummariesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBehaviorModelTrainingSummariesResponse](src/AmazonIotCore/Models/GetBehaviorModelTrainingSummariesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetBehaviorModelTrainingSummariesError](src/AmazonIotCore/Errors/GetBehaviorModelTrainingSummariesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## BillingGroups

> Source: [BillingGroups](src/AmazonIotCore/Api/BillingGroups.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AddThingToBillingGroup(AddThingToBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a thing to a billing group. Requires permission to access the AddThingToBillingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BillingGroups.AddThingToBillingGroup(new AddThingToBillingGroupRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AddThingToBillingGroupError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddThingToBillingGroupRequest](src/AmazonIotCore/Requests/BillingGroups/AddThingToBillingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AddThingToBillingGroupError](src/AmazonIotCore/Errors/AddThingToBillingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateBillingGroupResponse&gt; CreateBillingGroup(CreateBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a billing group. If this call is made multiple times using the same billing group name and configuration, the call will succeed. If this call is made with the same billing group name but different configuration a ResourceAlreadyExistsException is thrown. Requires permission to access the CreateBillingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BillingGroups.CreateBillingGroup(new CreateBillingGroupRequest
    {
        BillingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type CreateBillingGroupResponse
}
catch (ApiException<CreateBillingGroupError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBillingGroupRequest](src/AmazonIotCore/Requests/BillingGroups/CreateBillingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateBillingGroupResponse](src/AmazonIotCore/Models/CreateBillingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateBillingGroupError](src/AmazonIotCore/Errors/CreateBillingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteBillingGroup(DeleteBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the billing group. Requires permission to access the DeleteBillingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BillingGroups.DeleteBillingGroup(new DeleteBillingGroupRequest
    {
        BillingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteBillingGroupError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBillingGroupRequest](src/AmazonIotCore/Requests/BillingGroups/DeleteBillingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteBillingGroupError](src/AmazonIotCore/Errors/DeleteBillingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeBillingGroupResponse&gt; DescribeBillingGroup(DescribeBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a billing group. Requires permission to access the DescribeBillingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BillingGroups.DescribeBillingGroup(new DescribeBillingGroupRequest
    {
        BillingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeBillingGroupResponse
}
catch (ApiException<DescribeBillingGroupError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeBillingGroupRequest](src/AmazonIotCore/Requests/BillingGroups/DescribeBillingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeBillingGroupResponse](src/AmazonIotCore/Models/DescribeBillingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeBillingGroupError](src/AmazonIotCore/Errors/DescribeBillingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBillingGroupsResponse&gt; ListBillingGroups(ListBillingGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the billing groups you have created. Requires permission to access the ListBillingGroups action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BillingGroups.ListBillingGroups(new ListBillingGroupsRequest());
    // TODO: Handle 'response' of type ListBillingGroupsResponse
}
catch (ApiException<ListBillingGroupsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBillingGroupsRequest](src/AmazonIotCore/Requests/BillingGroups/ListBillingGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBillingGroupsResponse](src/AmazonIotCore/Models/ListBillingGroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListBillingGroupsError](src/AmazonIotCore/Errors/ListBillingGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingsInBillingGroupResponse&gt; ListThingsInBillingGroup(ListThingsInBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the things you have added to the given billing group. Requires permission to access the ListThingsInBillingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BillingGroups.ListThingsInBillingGroup(new ListThingsInBillingGroupRequest
    {
        BillingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type ListThingsInBillingGroupResponse
}
catch (ApiException<ListThingsInBillingGroupError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingsInBillingGroupRequest](src/AmazonIotCore/Requests/BillingGroups/ListThingsInBillingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingsInBillingGroupResponse](src/AmazonIotCore/Models/ListThingsInBillingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListThingsInBillingGroupError](src/AmazonIotCore/Errors/ListThingsInBillingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RemoveThingFromBillingGroup(RemoveThingFromBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the given thing from the billing group. Requires permission to access the RemoveThingFromBillingGroup action. This call is asynchronous. It might take several seconds for the detachment to propagate.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BillingGroups.RemoveThingFromBillingGroup(new RemoveThingFromBillingGroupRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RemoveThingFromBillingGroupError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveThingFromBillingGroupRequest](src/AmazonIotCore/Requests/BillingGroups/RemoveThingFromBillingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[RemoveThingFromBillingGroupError](src/AmazonIotCore/Errors/RemoveThingFromBillingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateBillingGroupResponse&gt; UpdateBillingGroup(UpdateBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates information about the billing group. Requires permission to access the UpdateBillingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BillingGroups.UpdateBillingGroup(new UpdateBillingGroupRequest
    {
        BillingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateBillingGroupResponse
}
catch (ApiException<UpdateBillingGroupError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateBillingGroupRequest](src/AmazonIotCore/Requests/BillingGroups/UpdateBillingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateBillingGroupResponse](src/AmazonIotCore/Models/UpdateBillingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateBillingGroupError](src/AmazonIotCore/Errors/UpdateBillingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CacertificateApi

> Source: [CacertificateApi](src/AmazonIotCore/Api/CacertificateApi.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteCaCertificate(DeleteCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a registered CA certificate. Requires permission to access the DeleteCACertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CacertificateApi.DeleteCaCertificate(new DeleteCaCertificateRequest
    {
        CertificateId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteCaCertificateError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCaCertificateRequest](src/AmazonIotCore/Requests/CacertificateApi/DeleteCaCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteCaCertificateError](src/AmazonIotCore/Errors/DeleteCaCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeCaCertificateResponse&gt; DescribeCaCertificate(DescribeCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a registered CA certificate. Requires permission to access the DescribeCACertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CacertificateApi.DescribeCaCertificate(new DescribeCaCertificateRequest
    {
        CertificateId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeCaCertificateResponse
}
catch (ApiException<DescribeCaCertificateError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCaCertificateRequest](src/AmazonIotCore/Requests/CacertificateApi/DescribeCaCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeCaCertificateResponse](src/AmazonIotCore/Models/DescribeCaCertificateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeCaCertificateError](src/AmazonIotCore/Errors/DescribeCaCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterCaCertificateResponse&gt; RegisterCaCertificate(RegisterCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers a CA certificate with Amazon Web Services IoT Core. There is no limit to the number of CA certificates you can register in your Amazon Web Services account. You can register up to 10 CA certificates with the same CA subject field per Amazon Web Services account. Requires permission to access the RegisterCACertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CacertificateApi.RegisterCaCertificate(new RegisterCaCertificateRequest());
    // TODO: Handle 'response' of type RegisterCaCertificateResponse
}
catch (ApiException<RegisterCaCertificateError> ex)
{
    if (ex.Error.TryGetCertificateValidationException(out var error))
    {
        // TODO: Handle 'error' of type CertificateValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterCaCertificateRequest](src/AmazonIotCore/Requests/CacertificateApi/RegisterCaCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterCaCertificateResponse](src/AmazonIotCore/Models/RegisterCaCertificateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[RegisterCaCertificateError](src/AmazonIotCore/Errors/RegisterCaCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateCaCertificate(UpdateCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a registered CA certificate. Requires permission to access the UpdateCACertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CacertificateApi.UpdateCaCertificate(new UpdateCaCertificateRequest
    {
        CertificateId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateCaCertificateError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCaCertificateRequest](src/AmazonIotCore/Requests/CacertificateApi/UpdateCaCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateCaCertificateError](src/AmazonIotCore/Errors/UpdateCaCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Cacertificates

> Source: [Cacertificates](src/AmazonIotCore/Api/Cacertificates.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteCaCertificate2(DeleteCaCertificate2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a registered CA certificate. Requires permission to access the DeleteCACertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cacertificates.DeleteCaCertificate2(new DeleteCaCertificate2Request
    {
        CertificateId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteCaCertificate2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCaCertificate2Request](src/AmazonIotCore/Requests/Cacertificates/DeleteCaCertificate2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteCaCertificate2Error](src/AmazonIotCore/Errors/DeleteCaCertificate2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeCaCertificateResponse&gt; DescribeCaCertificate2(DescribeCaCertificate2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a registered CA certificate. Requires permission to access the DescribeCACertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cacertificates.DescribeCaCertificate2(new DescribeCaCertificate2Request
    {
        CertificateId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeCaCertificateResponse
}
catch (ApiException<DescribeCaCertificate2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCaCertificate2Request](src/AmazonIotCore/Requests/Cacertificates/DescribeCaCertificate2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeCaCertificateResponse](src/AmazonIotCore/Models/DescribeCaCertificateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeCaCertificate2Error](src/AmazonIotCore/Errors/DescribeCaCertificate2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCaCertificatesResponse&gt; ListCaCertificates(ListCaCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the CA certificates registered for your Amazon Web Services account. The results are paginated with a default page size of 25. You can use the returned marker to retrieve additional results. Requires permission to access the ListCACertificates action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cacertificates.ListCaCertificates(new ListCaCertificatesRequest());
    // TODO: Handle 'response' of type ListCaCertificatesResponse
}
catch (ApiException<ListCaCertificatesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCaCertificatesRequest](src/AmazonIotCore/Requests/Cacertificates/ListCaCertificatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCaCertificatesResponse](src/AmazonIotCore/Models/ListCaCertificatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListCaCertificatesError](src/AmazonIotCore/Errors/ListCaCertificatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterCaCertificateResponse&gt; RegisterCaCertificate2(RegisterCaCertificate2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers a CA certificate with Amazon Web Services IoT Core. There is no limit to the number of CA certificates you can register in your Amazon Web Services account. You can register up to 10 CA certificates with the same CA subject field per Amazon Web Services account. Requires permission to access the RegisterCACertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cacertificates.RegisterCaCertificate2(new RegisterCaCertificate2Request());
    // TODO: Handle 'response' of type RegisterCaCertificateResponse
}
catch (ApiException<RegisterCaCertificate2Error> ex)
{
    if (ex.Error.TryGetCertificateValidationException(out var error))
    {
        // TODO: Handle 'error' of type CertificateValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterCaCertificate2Request](src/AmazonIotCore/Requests/Cacertificates/RegisterCaCertificate2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterCaCertificateResponse](src/AmazonIotCore/Models/RegisterCaCertificateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[RegisterCaCertificate2Error](src/AmazonIotCore/Errors/RegisterCaCertificate2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateCaCertificate2(UpdateCaCertificate2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a registered CA certificate. Requires permission to access the UpdateCACertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cacertificates.UpdateCaCertificate2(new UpdateCaCertificate2Request
    {
        CertificateId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateCaCertificate2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCaCertificate2Request](src/AmazonIotCore/Requests/Cacertificates/UpdateCaCertificate2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateCaCertificate2Error](src/AmazonIotCore/Errors/UpdateCaCertificate2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CancelCertificateTransfer

> Source: [CancelCertificateTransfer](src/AmazonIotCore/Api/CancelCertificateTransfer.cs)

<details>
<summary><code>Task&lt;string&gt; CancelCertificateTransferInvoke(CancelCertificateTransferRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a pending transfer for the specified certificate. Note Only the transfer source account can use this operation to cancel a transfer. (Transfer destinations can use RejectCertificateTransfer instead.) After transfer, IoT returns the certificate to the source account in the INACTIVE state. After the destination account has accepted the transfer, the transfer cannot be cancelled. After a certificate transfer is cancelled, the status of the certificate changes from PENDING_TRANSFER to INACTIVE. Requires permission to access the CancelCertificateTransfer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CancelCertificateTransfer.CancelCertificateTransferInvoke(
        new CancelCertificateTransferRequest { CertificateId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<CancelCertificateTransferError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelCertificateTransferRequest](src/AmazonIotCore/Requests/CancelCertificateTransfer/CancelCertificateTransferRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CancelCertificateTransferError](src/AmazonIotCore/Errors/CancelCertificateTransferError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CertificateApi

> Source: [CertificateApi](src/AmazonIotCore/Api/CertificateApi.cs)

<details>
<summary><code>Task&lt;RegisterCertificateResponse&gt; RegisterCertificate(RegisterCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers a device certificate with IoT in the same certificate mode as the signing CA. If you have more than one CA certificate that has the same subject field, you must specify the CA certificate that was used to sign the device certificate being registered. Requires permission to access the RegisterCertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CertificateApi.RegisterCertificate(new RegisterCertificateRequest());
    // TODO: Handle 'response' of type RegisterCertificateResponse
}
catch (ApiException<RegisterCertificateError> ex)
{
    if (ex.Error.TryGetCertificateValidationException(out var error))
    {
        // TODO: Handle 'error' of type CertificateValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterCertificateRequest](src/AmazonIotCore/Requests/CertificateApi/RegisterCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterCertificateResponse](src/AmazonIotCore/Models/RegisterCertificateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[RegisterCertificateError](src/AmazonIotCore/Errors/RegisterCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterCertificateWithoutCaResponse&gt; RegisterCertificateWithoutCa(RegisterCertificateWithoutCaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Register a certificate that does not have a certificate authority (CA). For supported certificates, consult Certificate signing algorithms supported by IoT.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CertificateApi.RegisterCertificateWithoutCa(new RegisterCertificateWithoutCaRequest());
    // TODO: Handle 'response' of type RegisterCertificateWithoutCaResponse
}
catch (ApiException<RegisterCertificateWithoutCaError> ex)
{
    if (ex.Error.TryGetCertificateValidationException(out var error))
    {
        // TODO: Handle 'error' of type CertificateValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterCertificateWithoutCaRequest](src/AmazonIotCore/Requests/CertificateApi/RegisterCertificateWithoutCaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterCertificateWithoutCaResponse](src/AmazonIotCore/Models/RegisterCertificateWithoutCaResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[RegisterCertificateWithoutCaError](src/AmazonIotCore/Errors/RegisterCertificateWithoutCaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CertificateProviders

> Source: [CertificateProviders](src/AmazonIotCore/Api/CertificateProviders.cs)

<details>
<summary><code>Task&lt;CreateCertificateProviderResponse&gt; CreateCertificateProvider(CreateCertificateProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon Web Services IoT Core certificate provider. You can use Amazon Web Services IoT Core certificate provider to customize how to sign a certificate signing request (CSR) in IoT fleet provisioning. For more information, see Customizing certificate signing using Amazon Web Services IoT Core certificate provider from Amazon Web Services IoT Core Developer Guide. Requires permission to access the CreateCertificateProvider action. After you create a certificate provider, the behavior of CreateCertificateFromCsr API for fleet provisioning will change and all API calls to CreateCertificateFromCsr will invoke the certificate provider to create the certificates. It can take up to a few minutes for this behavior to change after a certificate provider is created.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CertificateProviders.CreateCertificateProvider(new CreateCertificateProviderRequest
    {
        CertificateProviderName = "some example string",
    });
    // TODO: Handle 'response' of type CreateCertificateProviderResponse
}
catch (ApiException<CreateCertificateProviderError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCertificateProviderRequest](src/AmazonIotCore/Requests/CertificateProviders/CreateCertificateProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCertificateProviderResponse](src/AmazonIotCore/Models/CreateCertificateProviderResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateCertificateProviderError](src/AmazonIotCore/Errors/CreateCertificateProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteCertificateProvider(DeleteCertificateProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a certificate provider. Requires permission to access the DeleteCertificateProvider action. If you delete the certificate provider resource, the behavior of CreateCertificateFromCsr will resume, and IoT will create certificates signed by IoT from a certificate signing request (CSR).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CertificateProviders.DeleteCertificateProvider(new DeleteCertificateProviderRequest
    {
        CertificateProviderName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteCertificateProviderError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCertificateProviderRequest](src/AmazonIotCore/Requests/CertificateProviders/DeleteCertificateProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteCertificateProviderError](src/AmazonIotCore/Errors/DeleteCertificateProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeCertificateProviderResponse&gt; DescribeCertificateProvider(DescribeCertificateProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a certificate provider. Requires permission to access the DescribeCertificateProvider action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CertificateProviders.DescribeCertificateProvider(new DescribeCertificateProviderRequest
    {
        CertificateProviderName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeCertificateProviderResponse
}
catch (ApiException<DescribeCertificateProviderError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCertificateProviderRequest](src/AmazonIotCore/Requests/CertificateProviders/DescribeCertificateProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeCertificateProviderResponse](src/AmazonIotCore/Models/DescribeCertificateProviderResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeCertificateProviderError](src/AmazonIotCore/Errors/DescribeCertificateProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCertificateProvidersResponse&gt; ListCertificateProviders(ListCertificateProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all your certificate providers in your Amazon Web Services account. Requires permission to access the ListCertificateProviders action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CertificateProviders.ListCertificateProviders(new ListCertificateProvidersRequest());
    // TODO: Handle 'response' of type ListCertificateProvidersResponse
}
catch (ApiException<ListCertificateProvidersError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCertificateProvidersRequest](src/AmazonIotCore/Requests/CertificateProviders/ListCertificateProvidersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCertificateProvidersResponse](src/AmazonIotCore/Models/ListCertificateProvidersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListCertificateProvidersError](src/AmazonIotCore/Errors/ListCertificateProvidersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateCertificateProviderResponse&gt; UpdateCertificateProvider(UpdateCertificateProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a certificate provider. Requires permission to access the UpdateCertificateProvider action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CertificateProviders.UpdateCertificateProvider(new UpdateCertificateProviderRequest
    {
        CertificateProviderName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateCertificateProviderResponse
}
catch (ApiException<UpdateCertificateProviderError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCertificateProviderRequest](src/AmazonIotCore/Requests/CertificateProviders/UpdateCertificateProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateCertificateProviderResponse](src/AmazonIotCore/Models/UpdateCertificateProviderResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateCertificateProviderError](src/AmazonIotCore/Errors/UpdateCertificateProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Certificates

> Source: [Certificates](src/AmazonIotCore/Api/Certificates.cs)

<details>
<summary><code>Task&lt;AssociateWirelessGatewayWithCertificateResponse&gt; AssociateWirelessGatewayWithCertificate(AssociateWirelessGatewayWithCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a wireless gateway with a certificate.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificates.AssociateWirelessGatewayWithCertificate(
        new AssociateWirelessGatewayWithCertificateRequest { Id = "some example string" });
    // TODO: Handle 'response' of type AssociateWirelessGatewayWithCertificateResponse
}
catch (ApiException<AssociateWirelessGatewayWithCertificateError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateWirelessGatewayWithCertificateRequest](src/AmazonIotCore/Requests/Certificates/AssociateWirelessGatewayWithCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociateWirelessGatewayWithCertificateResponse](src/AmazonIotCore/Models/AssociateWirelessGatewayWithCertificateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AssociateWirelessGatewayWithCertificateError](src/AmazonIotCore/Errors/AssociateWirelessGatewayWithCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateCertificateFromCsrResponse&gt; CreateCertificateFromCsr(CreateCertificateFromCsrRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an X.509 certificate using the specified certificate signing request. Requires permission to access the CreateCertificateFromCsr action. The CSR must include a public key that is either an RSA key with a length of at least 2048 bits or an ECC key from NIST P-256, NIST P-384, or NIST P-521 curves. For supported certificates, consult Certificate signing algorithms supported by IoT. Reusing the same certificate signing request (CSR) results in a distinct certificate. You can create multiple certificates in a batch by creating a directory, copying multiple .csr files into that directory, and then specifying that directory on the command line. The following commands show how to create a batch of certificates given a batch of CSRs. In the following commands, we assume that a set of CSRs are located inside of the directory my-csr-directory: On Linux and OS X, the command is: $ ls my-csr-directory/ | xargs -I {} aws iot create-certificate-from-csr --certificate-signing-request file://my-csr-directory/{} This command lists all of the CSRs in my-csr-directory and pipes each CSR file name to the aws iot create-certificate-from-csr Amazon Web Services CLI command to create a certificat

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificates.CreateCertificateFromCsr(new CreateCertificateFromCsrRequest());
    // TODO: Handle 'response' of type CreateCertificateFromCsrResponse
}
catch (ApiException<CreateCertificateFromCsrError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCertificateFromCsrRequest](src/AmazonIotCore/Requests/Certificates/CreateCertificateFromCsrRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCertificateFromCsrResponse](src/AmazonIotCore/Models/CreateCertificateFromCsrResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateCertificateFromCsrError](src/AmazonIotCore/Errors/CreateCertificateFromCsrError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteCertificate(DeleteCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified certificate. A certificate cannot be deleted if it has a policy or IoT thing attached to it or if its status is set to ACTIVE. To delete a certificate, first use the DetachPolicy action to detach all policies. Next, use the UpdateCertificate action to set the certificate to the INACTIVE status. Requires permission to access the DeleteCertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificates.DeleteCertificate(new DeleteCertificateRequest
    {
        CertificateId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteCertificateError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCertificateRequest](src/AmazonIotCore/Requests/Certificates/DeleteCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteCertificateError](src/AmazonIotCore/Errors/DeleteCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeCertificateResponse&gt; DescribeCertificate(DescribeCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified certificate. Requires permission to access the DescribeCertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificates.DescribeCertificate(new DescribeCertificateRequest
    {
        CertificateId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeCertificateResponse
}
catch (ApiException<DescribeCertificateError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCertificateRequest](src/AmazonIotCore/Requests/Certificates/DescribeCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeCertificateResponse](src/AmazonIotCore/Models/DescribeCertificateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeCertificateError](src/AmazonIotCore/Errors/DescribeCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateWirelessGatewayFromCertificate(DisassociateWirelessGatewayFromCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a wireless gateway from its currently associated certificate.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificates.DisassociateWirelessGatewayFromCertificate(
        new DisassociateWirelessGatewayFromCertificateRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateWirelessGatewayFromCertificateError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateWirelessGatewayFromCertificateRequest](src/AmazonIotCore/Requests/Certificates/DisassociateWirelessGatewayFromCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DisassociateWirelessGatewayFromCertificateError](src/AmazonIotCore/Errors/DisassociateWirelessGatewayFromCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWirelessGatewayCertificateResponse&gt; GetWirelessGatewayCertificate(GetWirelessGatewayCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the ID of the certificate that is currently associated with a wireless gateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificates.GetWirelessGatewayCertificate(new GetWirelessGatewayCertificateRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type GetWirelessGatewayCertificateResponse
}
catch (ApiException<GetWirelessGatewayCertificateError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWirelessGatewayCertificateRequest](src/AmazonIotCore/Requests/Certificates/GetWirelessGatewayCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWirelessGatewayCertificateResponse](src/AmazonIotCore/Models/GetWirelessGatewayCertificateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetWirelessGatewayCertificateError](src/AmazonIotCore/Errors/GetWirelessGatewayCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCertificatesResponse&gt; ListCertificates(ListCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the certificates registered in your Amazon Web Services account. The results are paginated with a default page size of 25. You can use the returned marker to retrieve additional results. Requires permission to access the ListCertificates action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificates.ListCertificates(new ListCertificatesRequest());
    // TODO: Handle 'response' of type ListCertificatesResponse
}
catch (ApiException<ListCertificatesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCertificatesRequest](src/AmazonIotCore/Requests/Certificates/ListCertificatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCertificatesResponse](src/AmazonIotCore/Models/ListCertificatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListCertificatesError](src/AmazonIotCore/Errors/ListCertificatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterCertificateResponse&gt; RegisterCertificate2(RegisterCertificate2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers a device certificate with IoT in the same certificate mode as the signing CA. If you have more than one CA certificate that has the same subject field, you must specify the CA certificate that was used to sign the device certificate being registered. Requires permission to access the RegisterCertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificates.RegisterCertificate2(new RegisterCertificate2Request());
    // TODO: Handle 'response' of type RegisterCertificateResponse
}
catch (ApiException<RegisterCertificate2Error> ex)
{
    if (ex.Error.TryGetCertificateValidationException(out var error))
    {
        // TODO: Handle 'error' of type CertificateValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterCertificate2Request](src/AmazonIotCore/Requests/Certificates/RegisterCertificate2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterCertificateResponse](src/AmazonIotCore/Models/RegisterCertificateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[RegisterCertificate2Error](src/AmazonIotCore/Errors/RegisterCertificate2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterCertificateWithoutCaResponse&gt; RegisterCertificateWithoutCa2(RegisterCertificateWithoutCa2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Register a certificate that does not have a certificate authority (CA). For supported certificates, consult Certificate signing algorithms supported by IoT.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificates.RegisterCertificateWithoutCa2(new RegisterCertificateWithoutCa2Request());
    // TODO: Handle 'response' of type RegisterCertificateWithoutCaResponse
}
catch (ApiException<RegisterCertificateWithoutCa2Error> ex)
{
    if (ex.Error.TryGetCertificateValidationException(out var error))
    {
        // TODO: Handle 'error' of type CertificateValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterCertificateWithoutCa2Request](src/AmazonIotCore/Requests/Certificates/RegisterCertificateWithoutCa2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterCertificateWithoutCaResponse](src/AmazonIotCore/Models/RegisterCertificateWithoutCaResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[RegisterCertificateWithoutCa2Error](src/AmazonIotCore/Errors/RegisterCertificateWithoutCa2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateCertificate(UpdateCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the status of the specified certificate. This operation is idempotent. Requires permission to access the UpdateCertificate action. Certificates must be in the ACTIVE state to authenticate devices that use a certificate to connect to IoT. Within a few minutes of updating a certificate from the ACTIVE state to any other state, IoT disconnects all devices that used that certificate to connect. Devices cannot use a certificate that is not in the ACTIVE state to reconnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificates.UpdateCertificate(new UpdateCertificateRequest
    {
        CertificateId = "some example string",
        NewStatus = NewStatusAwsIoTCertificatesApi.Active,
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateCertificateError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCertificateRequest](src/AmazonIotCore/Requests/Certificates/UpdateCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateCertificateError](src/AmazonIotCore/Errors/UpdateCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CertificatesByCa

> Source: [CertificatesByCa](src/AmazonIotCore/Api/CertificatesByCa.cs)

<details>
<summary><code>Task&lt;ListCertificatesByCaResponse&gt; ListCertificatesByCa(ListCertificatesByCaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the device certificates signed by the specified CA certificate. Requires permission to access the ListCertificatesByCA action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CertificatesByCa.ListCertificatesByCa(new ListCertificatesByCaRequest
    {
        CaCertificateId = "some example string",
    });
    // TODO: Handle 'response' of type ListCertificatesByCaResponse
}
catch (ApiException<ListCertificatesByCaError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCertificatesByCaRequest](src/AmazonIotCore/Requests/CertificatesByCa/ListCertificatesByCaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCertificatesByCaResponse](src/AmazonIotCore/Models/ListCertificatesByCaResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListCertificatesByCaError](src/AmazonIotCore/Errors/ListCertificatesByCaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CertificatesOutGoing

> Source: [CertificatesOutGoing](src/AmazonIotCore/Api/CertificatesOutGoing.cs)

<details>
<summary><code>Task&lt;ListOutgoingCertificatesResponse&gt; ListOutgoingCertificates(ListOutgoingCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists certificates that are being transferred but not yet accepted. Requires permission to access the ListOutgoingCertificates action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CertificatesOutGoing.ListOutgoingCertificates(new ListOutgoingCertificatesRequest());
    // TODO: Handle 'response' of type ListOutgoingCertificatesResponse
}
catch (ApiException<ListOutgoingCertificatesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOutgoingCertificatesRequest](src/AmazonIotCore/Requests/CertificatesOutGoing/ListOutgoingCertificatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListOutgoingCertificatesResponse](src/AmazonIotCore/Models/ListOutgoingCertificatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListOutgoingCertificatesError](src/AmazonIotCore/Errors/ListOutgoingCertificatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CommandExecutions

> Source: [CommandExecutions](src/AmazonIotCore/Api/CommandExecutions.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteCommandExecution(DeleteCommandExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a command execution. Only command executions that enter a terminal state can be deleted from your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CommandExecutions.DeleteCommandExecution(new DeleteCommandExecutionRequest
    {
        ExecutionId = "some example string",
        TargetArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteCommandExecutionError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCommandExecutionRequest](src/AmazonIotCore/Requests/CommandExecutions/DeleteCommandExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteCommandExecutionError](src/AmazonIotCore/Errors/DeleteCommandExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCommandExecutionResponse&gt; GetCommandExecution(GetCommandExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specific command execution on a single device.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CommandExecutions.GetCommandExecution(new GetCommandExecutionRequest
    {
        ExecutionId = "some example string",
        TargetArn = "some example string",
    });
    // TODO: Handle 'response' of type GetCommandExecutionResponse
}
catch (ApiException<GetCommandExecutionError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCommandExecutionRequest](src/AmazonIotCore/Requests/CommandExecutions/GetCommandExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCommandExecutionResponse](src/AmazonIotCore/Models/GetCommandExecutionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetCommandExecutionError](src/AmazonIotCore/Errors/GetCommandExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCommandExecutionsResponse&gt; ListCommandExecutions(ListCommandExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all command executions. You must provide only the startedTimeFilter or the completedTimeFilter information. If you provide both time filters, the API will generate an error. You can use this information to retrieve a list of command executions within a specific timeframe. You must provide only the commandArn or the thingArn information depending on whether you want to list executions for a specific command or an IoT thing. If you provide both fields, the API will generate an error. For more information about considerations for using this API, see List command executions in your account (CLI).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CommandExecutions.ListCommandExecutions(new ListCommandExecutionsRequest());
    // TODO: Handle 'response' of type ListCommandExecutionsResponse
}
catch (ApiException<ListCommandExecutionsError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCommandExecutionsRequest](src/AmazonIotCore/Requests/CommandExecutions/ListCommandExecutionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCommandExecutionsResponse](src/AmazonIotCore/Models/ListCommandExecutionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListCommandExecutionsError](src/AmazonIotCore/Errors/ListCommandExecutionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Commands

> Source: [Commands](src/AmazonIotCore/Api/Commands.cs)

<details>
<summary><code>Task&lt;CreateCommandResponse&gt; CreateCommand(CreateCommandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a command. A command contains reusable configurations that can be applied before they are sent to the devices.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Commands.CreateCommand(new CreateCommandRequest { CommandId = "some example string" });
    // TODO: Handle 'response' of type CreateCommandResponse
}
catch (ApiException<CreateCommandError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCommandRequest](src/AmazonIotCore/Requests/Commands/CreateCommandRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCommandResponse](src/AmazonIotCore/Models/CreateCommandResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateCommandError](src/AmazonIotCore/Errors/CreateCommandError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteCommandResponse&gt; DeleteCommand(DeleteCommandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a command resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Commands.DeleteCommand(new DeleteCommandRequest { CommandId = "some example string" });
    // TODO: Handle 'response' of type DeleteCommandResponse
}
catch (ApiException<DeleteCommandError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCommandRequest](src/AmazonIotCore/Requests/Commands/DeleteCommandRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteCommandResponse](src/AmazonIotCore/Models/DeleteCommandResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteCommandError](src/AmazonIotCore/Errors/DeleteCommandError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCommandResponse&gt; GetCommand(GetCommandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified command.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Commands.GetCommand(new GetCommandRequest { CommandId = "some example string" });
    // TODO: Handle 'response' of type GetCommandResponse
}
catch (ApiException<GetCommandError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCommandRequest](src/AmazonIotCore/Requests/Commands/GetCommandRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCommandResponse](src/AmazonIotCore/Models/GetCommandResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetCommandError](src/AmazonIotCore/Errors/GetCommandError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCommandsResponse&gt; ListCommands(ListCommandsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all commands in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Commands.ListCommands(new ListCommandsRequest());
    // TODO: Handle 'response' of type ListCommandsResponse
}
catch (ApiException<ListCommandsError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCommandsRequest](src/AmazonIotCore/Requests/Commands/ListCommandsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCommandsResponse](src/AmazonIotCore/Models/ListCommandsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListCommandsError](src/AmazonIotCore/Errors/ListCommandsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateCommandResponse&gt; UpdateCommand(UpdateCommandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update information about a command or mark a command for deprecation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Commands.UpdateCommand(new UpdateCommandRequest { CommandId = "some example string" });
    // TODO: Handle 'response' of type UpdateCommandResponse
}
catch (ApiException<UpdateCommandError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCommandRequest](src/AmazonIotCore/Requests/Commands/UpdateCommandRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateCommandResponse](src/AmazonIotCore/Models/UpdateCommandResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateCommandError](src/AmazonIotCore/Errors/UpdateCommandError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Confirmdestination

> Source: [Confirmdestination](src/AmazonIotCore/Api/Confirmdestination.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ConfirmTopicRuleDestination(ConfirmTopicRuleDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Confirms a topic rule destination. When you create a rule requiring a destination, IoT sends a confirmation message to the endpoint or base address you specify. The message includes a token which you pass back when calling ConfirmTopicRuleDestination to confirm that you own or have access to the endpoint. Requires permission to access the ConfirmTopicRuleDestination action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Confirmdestination.ConfirmTopicRuleDestination(new ConfirmTopicRuleDestinationRequest
    {
        ConfirmationToken = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ConfirmTopicRuleDestinationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmTopicRuleDestinationRequest](src/AmazonIotCore/Requests/Confirmdestination/ConfirmTopicRuleDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ConfirmTopicRuleDestinationError](src/AmazonIotCore/Errors/ConfirmTopicRuleDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CustomMetric

> Source: [CustomMetric](src/AmazonIotCore/Api/CustomMetric.cs)

<details>
<summary><code>Task&lt;CreateCustomMetricResponse&gt; CreateCustomMetric(CreateCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Use this API to define a Custom Metric published by your devices to Device Defender. Requires permission to access the CreateCustomMetric action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomMetric.CreateCustomMetric(new CreateCustomMetricRequest
    {
        MetricName = "some example string",
    });
    // TODO: Handle 'response' of type CreateCustomMetricResponse
}
catch (ApiException<CreateCustomMetricError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCustomMetricRequest](src/AmazonIotCore/Requests/CustomMetric/CreateCustomMetricRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCustomMetricResponse](src/AmazonIotCore/Models/CreateCustomMetricResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateCustomMetricError](src/AmazonIotCore/Errors/CreateCustomMetricError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteCustomMetric(DeleteCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Deletes a Device Defender detect custom metric. Requires permission to access the DeleteCustomMetric action. Before you can delete a custom metric, you must first remove the custom metric from all security profiles it's a part of. The security profile associated with the custom metric can be found using the ListSecurityProfiles API with metricName set to your custom metric name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomMetric.DeleteCustomMetric(new DeleteCustomMetricRequest
    {
        MetricName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteCustomMetricError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCustomMetricRequest](src/AmazonIotCore/Requests/CustomMetric/DeleteCustomMetricRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteCustomMetricError](src/AmazonIotCore/Errors/DeleteCustomMetricError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeCustomMetricResponse&gt; DescribeCustomMetric(DescribeCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Gets information about a Device Defender detect custom metric. Requires permission to access the DescribeCustomMetric action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomMetric.DescribeCustomMetric(new DescribeCustomMetricRequest
    {
        MetricName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeCustomMetricResponse
}
catch (ApiException<DescribeCustomMetricError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCustomMetricRequest](src/AmazonIotCore/Requests/CustomMetric/DescribeCustomMetricRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeCustomMetricResponse](src/AmazonIotCore/Models/DescribeCustomMetricResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeCustomMetricError](src/AmazonIotCore/Errors/DescribeCustomMetricError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCustomMetricsResponse&gt; ListCustomMetrics(ListCustomMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Lists your Device Defender detect custom metrics. Requires permission to access the ListCustomMetrics action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomMetric.ListCustomMetrics(new ListCustomMetricsRequest());
    // TODO: Handle 'response' of type ListCustomMetricsResponse
}
catch (ApiException<ListCustomMetricsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCustomMetricsRequest](src/AmazonIotCore/Requests/CustomMetric/ListCustomMetricsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCustomMetricsResponse](src/AmazonIotCore/Models/ListCustomMetricsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListCustomMetricsError](src/AmazonIotCore/Errors/ListCustomMetricsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateCustomMetricResponse&gt; UpdateCustomMetric(UpdateCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Updates a Device Defender detect custom metric. Requires permission to access the UpdateCustomMetric action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomMetric.UpdateCustomMetric(new UpdateCustomMetricRequest
    {
        MetricName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateCustomMetricResponse
}
catch (ApiException<UpdateCustomMetricError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCustomMetricRequest](src/AmazonIotCore/Requests/CustomMetric/UpdateCustomMetricRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateCustomMetricResponse](src/AmazonIotCore/Models/UpdateCustomMetricResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateCustomMetricError](src/AmazonIotCore/Errors/UpdateCustomMetricError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CustomMetrics

> Source: [CustomMetrics](src/AmazonIotCore/Api/CustomMetrics.cs)

<details>
<summary><code>Task&lt;ListCustomMetricsResponse&gt; ListCustomMetrics2(ListCustomMetrics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Lists your Device Defender detect custom metrics. Requires permission to access the ListCustomMetrics action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomMetrics.ListCustomMetrics2(new ListCustomMetrics2Request());
    // TODO: Handle 'response' of type ListCustomMetricsResponse
}
catch (ApiException<ListCustomMetrics2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCustomMetrics2Request](src/AmazonIotCore/Requests/CustomMetrics/ListCustomMetrics2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCustomMetricsResponse](src/AmazonIotCore/Models/ListCustomMetricsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListCustomMetrics2Error](src/AmazonIotCore/Errors/ListCustomMetrics2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Data

> Source: [Data](src/AmazonIotCore/Api/Data.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteQueuedMessages(DeleteQueuedMessagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove queued messages from the downlink queue.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Data.DeleteQueuedMessages(new DeleteQueuedMessagesRequest
    {
        Id = "some example string",
        MessageId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteQueuedMessagesError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteQueuedMessagesRequest](src/AmazonIotCore/Requests/Data/DeleteQueuedMessagesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteQueuedMessagesError](src/AmazonIotCore/Errors/DeleteQueuedMessagesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListQueuedMessagesResponse&gt; ListQueuedMessages(ListQueuedMessagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List queued messages in the downlink queue.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Data.ListQueuedMessages(new ListQueuedMessagesRequest { Id = "some example string" });
    // TODO: Handle 'response' of type ListQueuedMessagesResponse
}
catch (ApiException<ListQueuedMessagesError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListQueuedMessagesRequest](src/AmazonIotCore/Requests/Data/ListQueuedMessagesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListQueuedMessagesResponse](src/AmazonIotCore/Models/ListQueuedMessagesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListQueuedMessagesError](src/AmazonIotCore/Errors/ListQueuedMessagesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SendDataToMulticastGroupResponse&gt; SendDataToMulticastGroup(SendDataToMulticastGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends the specified data to a multicast group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Data.SendDataToMulticastGroup(new SendDataToMulticastGroupRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type SendDataToMulticastGroupResponse
}
catch (ApiException<SendDataToMulticastGroupError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SendDataToMulticastGroupRequest](src/AmazonIotCore/Requests/Data/SendDataToMulticastGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SendDataToMulticastGroupResponse](src/AmazonIotCore/Models/SendDataToMulticastGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[SendDataToMulticastGroupError](src/AmazonIotCore/Errors/SendDataToMulticastGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SendDataToWirelessDeviceResponse&gt; SendDataToWirelessDevice(SendDataToWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends a decrypted application data frame to a device.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Data.SendDataToWirelessDevice(new SendDataToWirelessDeviceRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type SendDataToWirelessDeviceResponse
}
catch (ApiException<SendDataToWirelessDeviceError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SendDataToWirelessDeviceRequest](src/AmazonIotCore/Requests/Data/SendDataToWirelessDeviceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SendDataToWirelessDeviceResponse](src/AmazonIotCore/Models/SendDataToWirelessDeviceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[SendDataToWirelessDeviceError](src/AmazonIotCore/Errors/SendDataToWirelessDeviceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DefaultAuthorizer

> Source: [DefaultAuthorizer](src/AmazonIotCore/Api/DefaultAuthorizer.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ClearDefaultAuthorizer(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Clears the default authorizer. Requires permission to access the ClearDefaultAuthorizer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DefaultAuthorizer.ClearDefaultAuthorizer();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ClearDefaultAuthorizerError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ClearDefaultAuthorizerError](src/AmazonIotCore/Errors/ClearDefaultAuthorizerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDefaultAuthorizerResponse&gt; DescribeDefaultAuthorizer(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the default authorizer. Requires permission to access the DescribeDefaultAuthorizer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DefaultAuthorizer.DescribeDefaultAuthorizer();
    // TODO: Handle 'response' of type DescribeDefaultAuthorizerResponse
}
catch (ApiException<DescribeDefaultAuthorizerError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDefaultAuthorizerResponse](src/AmazonIotCore/Models/DescribeDefaultAuthorizerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeDefaultAuthorizerError](src/AmazonIotCore/Errors/DescribeDefaultAuthorizerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SetDefaultAuthorizerResponse&gt; SetDefaultAuthorizer(SetDefaultAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the default authorizer. This will be used if a websocket connection is made without specifying an authorizer. Requires permission to access the SetDefaultAuthorizer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DefaultAuthorizer.SetDefaultAuthorizer(new SetDefaultAuthorizerRequest());
    // TODO: Handle 'response' of type SetDefaultAuthorizerResponse
}
catch (ApiException<SetDefaultAuthorizerError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetDefaultAuthorizerRequest](src/AmazonIotCore/Requests/DefaultAuthorizer/SetDefaultAuthorizerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SetDefaultAuthorizerResponse](src/AmazonIotCore/Models/SetDefaultAuthorizerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[SetDefaultAuthorizerError](src/AmazonIotCore/Errors/SetDefaultAuthorizerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Destinations

> Source: [Destinations](src/AmazonIotCore/Api/Destinations.cs)

<details>
<summary><code>Task&lt;CreateTopicRuleDestinationResponse&gt; CreateTopicRuleDestination(CreateTopicRuleDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a topic rule destination. The destination must be confirmed prior to use. Requires permission to access the CreateTopicRuleDestination action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Destinations.CreateTopicRuleDestination(new CreateTopicRuleDestinationRequest());
    // TODO: Handle 'response' of type CreateTopicRuleDestinationResponse
}
catch (ApiException<CreateTopicRuleDestinationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTopicRuleDestinationRequest](src/AmazonIotCore/Requests/Destinations/CreateTopicRuleDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateTopicRuleDestinationResponse](src/AmazonIotCore/Models/CreateTopicRuleDestinationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateTopicRuleDestinationError](src/AmazonIotCore/Errors/CreateTopicRuleDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteDestination(DeleteDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a destination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Destinations.DeleteDestination(new DeleteDestinationRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteDestinationError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDestinationRequest](src/AmazonIotCore/Requests/Destinations/DeleteDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteDestinationError](src/AmazonIotCore/Errors/DeleteDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteTopicRuleDestination(DeleteTopicRuleDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a topic rule destination. Requires permission to access the DeleteTopicRuleDestination action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Destinations.DeleteTopicRuleDestination(new DeleteTopicRuleDestinationRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteTopicRuleDestinationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTopicRuleDestinationRequest](src/AmazonIotCore/Requests/Destinations/DeleteTopicRuleDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteTopicRuleDestinationError](src/AmazonIotCore/Errors/DeleteTopicRuleDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDestinationResponse&gt; GetDestination(GetDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a destination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Destinations.GetDestination(new GetDestinationRequest { Name = "some example string" });
    // TODO: Handle 'response' of type GetDestinationResponse
}
catch (ApiException<GetDestinationError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDestinationRequest](src/AmazonIotCore/Requests/Destinations/GetDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDestinationResponse](src/AmazonIotCore/Models/GetDestinationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetDestinationError](src/AmazonIotCore/Errors/GetDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTopicRuleDestinationResponse&gt; GetTopicRuleDestination(GetTopicRuleDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a topic rule destination. Requires permission to access the GetTopicRuleDestination action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Destinations.GetTopicRuleDestination(new GetTopicRuleDestinationRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type GetTopicRuleDestinationResponse
}
catch (ApiException<GetTopicRuleDestinationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTopicRuleDestinationRequest](src/AmazonIotCore/Requests/Destinations/GetTopicRuleDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTopicRuleDestinationResponse](src/AmazonIotCore/Models/GetTopicRuleDestinationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetTopicRuleDestinationError](src/AmazonIotCore/Errors/GetTopicRuleDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTopicRuleDestinationsResponse&gt; ListTopicRuleDestinations(ListTopicRuleDestinationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the topic rule destinations in your Amazon Web Services account. Requires permission to access the ListTopicRuleDestinations action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Destinations.ListTopicRuleDestinations(new ListTopicRuleDestinationsRequest());
    // TODO: Handle 'response' of type ListTopicRuleDestinationsResponse
}
catch (ApiException<ListTopicRuleDestinationsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTopicRuleDestinationsRequest](src/AmazonIotCore/Requests/Destinations/ListTopicRuleDestinationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTopicRuleDestinationsResponse](src/AmazonIotCore/Models/ListTopicRuleDestinationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListTopicRuleDestinationsError](src/AmazonIotCore/Errors/ListTopicRuleDestinationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateDestination(UpdateDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates properties of a destination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Destinations.UpdateDestination(new UpdateDestinationRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateDestinationError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDestinationRequest](src/AmazonIotCore/Requests/Destinations/UpdateDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateDestinationError](src/AmazonIotCore/Errors/UpdateDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateTopicRuleDestination(UpdateTopicRuleDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a topic rule destination. You use this to change the status, endpoint URL, or confirmation URL of the destination. Requires permission to access the UpdateTopicRuleDestination action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Destinations.UpdateTopicRuleDestination(new UpdateTopicRuleDestinationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateTopicRuleDestinationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTopicRuleDestinationRequest](src/AmazonIotCore/Requests/Destinations/UpdateTopicRuleDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateTopicRuleDestinationError](src/AmazonIotCore/Errors/UpdateTopicRuleDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Detect

> Source: [Detect](src/AmazonIotCore/Api/Detect.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CancelDetectMitigationActionsTask(CancelDetectMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Cancels a Device Defender ML Detect mitigation action. Requires permission to access the CancelDetectMitigationActionsTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detect.CancelDetectMitigationActionsTask(new CancelDetectMitigationActionsTaskRequest
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CancelDetectMitigationActionsTaskError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelDetectMitigationActionsTaskRequest](src/AmazonIotCore/Requests/Detect/CancelDetectMitigationActionsTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CancelDetectMitigationActionsTaskError](src/AmazonIotCore/Errors/CancelDetectMitigationActionsTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDetectMitigationActionsTaskResponse&gt; DescribeDetectMitigationActionsTask(DescribeDetectMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Gets information about a Device Defender ML Detect mitigation action. Requires permission to access the DescribeDetectMitigationActionsTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detect.DescribeDetectMitigationActionsTask(
        new DescribeDetectMitigationActionsTaskRequest { TaskId = "some example string" });
    // TODO: Handle 'response' of type DescribeDetectMitigationActionsTaskResponse
}
catch (ApiException<DescribeDetectMitigationActionsTaskError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDetectMitigationActionsTaskRequest](src/AmazonIotCore/Requests/Detect/DescribeDetectMitigationActionsTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDetectMitigationActionsTaskResponse](src/AmazonIotCore/Models/DescribeDetectMitigationActionsTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeDetectMitigationActionsTaskError](src/AmazonIotCore/Errors/DescribeDetectMitigationActionsTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDetectMitigationActionsExecutionsResponse&gt; ListDetectMitigationActionsExecutions(ListDetectMitigationActionsExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Lists mitigation actions executions for a Device Defender ML Detect Security Profile. Requires permission to access the ListDetectMitigationActionsExecutions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detect.ListDetectMitigationActionsExecutions(
        new ListDetectMitigationActionsExecutionsRequest());
    // TODO: Handle 'response' of type ListDetectMitigationActionsExecutionsResponse
}
catch (ApiException<ListDetectMitigationActionsExecutionsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDetectMitigationActionsExecutionsRequest](src/AmazonIotCore/Requests/Detect/ListDetectMitigationActionsExecutionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDetectMitigationActionsExecutionsResponse](src/AmazonIotCore/Models/ListDetectMitigationActionsExecutionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListDetectMitigationActionsExecutionsError](src/AmazonIotCore/Errors/ListDetectMitigationActionsExecutionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDetectMitigationActionsTasksResponse&gt; ListDetectMitigationActionsTasks(ListDetectMitigationActionsTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. List of Device Defender ML Detect mitigation actions tasks. Requires permission to access the ListDetectMitigationActionsTasks action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detect.ListDetectMitigationActionsTasks(new ListDetectMitigationActionsTasksRequest
    {
        StartTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        EndTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
    });
    // TODO: Handle 'response' of type ListDetectMitigationActionsTasksResponse
}
catch (ApiException<ListDetectMitigationActionsTasksError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDetectMitigationActionsTasksRequest](src/AmazonIotCore/Requests/Detect/ListDetectMitigationActionsTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDetectMitigationActionsTasksResponse](src/AmazonIotCore/Models/ListDetectMitigationActionsTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListDetectMitigationActionsTasksError](src/AmazonIotCore/Errors/ListDetectMitigationActionsTasksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartDetectMitigationActionsTaskResponse&gt; StartDetectMitigationActionsTask(StartDetectMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Starts a Device Defender ML Detect mitigation actions task. Requires permission to access the StartDetectMitigationActionsTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detect.StartDetectMitigationActionsTask(new StartDetectMitigationActionsTaskRequest
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type StartDetectMitigationActionsTaskResponse
}
catch (ApiException<StartDetectMitigationActionsTaskError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartDetectMitigationActionsTaskRequest](src/AmazonIotCore/Requests/Detect/StartDetectMitigationActionsTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartDetectMitigationActionsTaskResponse](src/AmazonIotCore/Models/StartDetectMitigationActionsTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[StartDetectMitigationActionsTaskError](src/AmazonIotCore/Errors/StartDetectMitigationActionsTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DeviceProfiles

> Source: [DeviceProfiles](src/AmazonIotCore/Api/DeviceProfiles.cs)

<details>
<summary><code>Task&lt;CreateDeviceProfileResponse&gt; CreateDeviceProfile(CreateDeviceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new device profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DeviceProfiles.CreateDeviceProfile(new CreateDeviceProfileRequest());
    // TODO: Handle 'response' of type CreateDeviceProfileResponse
}
catch (ApiException<CreateDeviceProfileError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDeviceProfileRequest](src/AmazonIotCore/Requests/DeviceProfiles/CreateDeviceProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDeviceProfileResponse](src/AmazonIotCore/Models/CreateDeviceProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateDeviceProfileError](src/AmazonIotCore/Errors/CreateDeviceProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteDeviceProfile(DeleteDeviceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a device profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DeviceProfiles.DeleteDeviceProfile(new DeleteDeviceProfileRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteDeviceProfileError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDeviceProfileRequest](src/AmazonIotCore/Requests/DeviceProfiles/DeleteDeviceProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteDeviceProfileError](src/AmazonIotCore/Errors/DeleteDeviceProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDeviceProfileResponse&gt; GetDeviceProfile(GetDeviceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a device profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DeviceProfiles.GetDeviceProfile(new GetDeviceProfileRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type GetDeviceProfileResponse
}
catch (ApiException<GetDeviceProfileError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeviceProfileRequest](src/AmazonIotCore/Requests/DeviceProfiles/GetDeviceProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDeviceProfileResponse](src/AmazonIotCore/Models/GetDeviceProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetDeviceProfileError](src/AmazonIotCore/Errors/GetDeviceProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDeviceProfilesResponse&gt; ListDeviceProfiles(ListDeviceProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the device profiles registered to your AWS account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DeviceProfiles.ListDeviceProfiles(new ListDeviceProfilesRequest());
    // TODO: Handle 'response' of type ListDeviceProfilesResponse
}
catch (ApiException<ListDeviceProfilesError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDeviceProfilesRequest](src/AmazonIotCore/Requests/DeviceProfiles/ListDeviceProfilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDeviceProfilesResponse](src/AmazonIotCore/Models/ListDeviceProfilesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListDeviceProfilesError](src/AmazonIotCore/Errors/ListDeviceProfilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Dimensions

> Source: [Dimensions](src/AmazonIotCore/Api/Dimensions.cs)

<details>
<summary><code>Task&lt;CreateDimensionResponse&gt; CreateDimension(CreateDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Create a dimension that you can use to limit the scope of a metric used in a security profile for IoT Device Defender. For example, using a TOPIC_FILTER dimension, you can narrow down the scope of the metric only to MQTT topics whose name match the pattern specified in the dimension. Requires permission to access the CreateDimension action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Dimensions.CreateDimension(new CreateDimensionRequest { Name = "some example string" });
    // TODO: Handle 'response' of type CreateDimensionResponse
}
catch (ApiException<CreateDimensionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDimensionRequest](src/AmazonIotCore/Requests/Dimensions/CreateDimensionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDimensionResponse](src/AmazonIotCore/Models/CreateDimensionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateDimensionError](src/AmazonIotCore/Errors/CreateDimensionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteDimension(DeleteDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Removes the specified dimension from your Amazon Web Services accounts. Requires permission to access the DeleteDimension action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Dimensions.DeleteDimension(new DeleteDimensionRequest { Name = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteDimensionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDimensionRequest](src/AmazonIotCore/Requests/Dimensions/DeleteDimensionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteDimensionError](src/AmazonIotCore/Errors/DeleteDimensionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDimensionResponse&gt; DescribeDimension(DescribeDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Provides details about a dimension that is defined in your Amazon Web Services accounts. Requires permission to access the DescribeDimension action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Dimensions.DescribeDimension(new DescribeDimensionRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type DescribeDimensionResponse
}
catch (ApiException<DescribeDimensionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDimensionRequest](src/AmazonIotCore/Requests/Dimensions/DescribeDimensionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDimensionResponse](src/AmazonIotCore/Models/DescribeDimensionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeDimensionError](src/AmazonIotCore/Errors/DescribeDimensionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDimensionsResponse&gt; ListDimensions(ListDimensionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. List the set of dimensions that are defined for your Amazon Web Services accounts. Requires permission to access the ListDimensions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Dimensions.ListDimensions(new ListDimensionsRequest());
    // TODO: Handle 'response' of type ListDimensionsResponse
}
catch (ApiException<ListDimensionsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDimensionsRequest](src/AmazonIotCore/Requests/Dimensions/ListDimensionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDimensionsResponse](src/AmazonIotCore/Models/ListDimensionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListDimensionsError](src/AmazonIotCore/Errors/ListDimensionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDimensionResponse&gt; UpdateDimension(UpdateDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Updates the definition for a dimension. You cannot change the type of a dimension after it is created (you can delete it and recreate it). Requires permission to access the UpdateDimension action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Dimensions.UpdateDimension(new UpdateDimensionRequest { Name = "some example string" });
    // TODO: Handle 'response' of type UpdateDimensionResponse
}
catch (ApiException<UpdateDimensionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDimensionRequest](src/AmazonIotCore/Requests/Dimensions/UpdateDimensionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDimensionResponse](src/AmazonIotCore/Models/UpdateDimensionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateDimensionError](src/AmazonIotCore/Errors/UpdateDimensionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DomainConfigurations

> Source: [DomainConfigurations](src/AmazonIotCore/Api/DomainConfigurations.cs)

<details>
<summary><code>Task&lt;CreateDomainConfigurationResponse&gt; CreateDomainConfiguration(CreateDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a domain configuration. Requires permission to access the CreateDomainConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DomainConfigurations.CreateDomainConfiguration(new CreateDomainConfigurationRequest
    {
        DomainConfigurationName = "some example string",
    });
    // TODO: Handle 'response' of type CreateDomainConfigurationResponse
}
catch (ApiException<CreateDomainConfigurationError> ex)
{
    if (ex.Error.TryGetCertificateValidationException(out var error))
    {
        // TODO: Handle 'error' of type CertificateValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDomainConfigurationRequest](src/AmazonIotCore/Requests/DomainConfigurations/CreateDomainConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDomainConfigurationResponse](src/AmazonIotCore/Models/CreateDomainConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateDomainConfigurationError](src/AmazonIotCore/Errors/CreateDomainConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteDomainConfiguration(DeleteDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified domain configuration. Requires permission to access the DeleteDomainConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DomainConfigurations.DeleteDomainConfiguration(new DeleteDomainConfigurationRequest
    {
        DomainConfigurationName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteDomainConfigurationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDomainConfigurationRequest](src/AmazonIotCore/Requests/DomainConfigurations/DeleteDomainConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteDomainConfigurationError](src/AmazonIotCore/Errors/DeleteDomainConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDomainConfigurationResponse&gt; DescribeDomainConfiguration(DescribeDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets summary information about a domain configuration. Requires permission to access the DescribeDomainConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DomainConfigurations.DescribeDomainConfiguration(new DescribeDomainConfigurationRequest
    {
        DomainConfigurationName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeDomainConfigurationResponse
}
catch (ApiException<DescribeDomainConfigurationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDomainConfigurationRequest](src/AmazonIotCore/Requests/DomainConfigurations/DescribeDomainConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDomainConfigurationResponse](src/AmazonIotCore/Models/DescribeDomainConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeDomainConfigurationError](src/AmazonIotCore/Errors/DescribeDomainConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDomainConfigurationsResponse&gt; ListDomainConfigurations(ListDomainConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of domain configurations for the user. This list is sorted alphabetically by domain configuration name. Requires permission to access the ListDomainConfigurations action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DomainConfigurations.ListDomainConfigurations(new ListDomainConfigurationsRequest());
    // TODO: Handle 'response' of type ListDomainConfigurationsResponse
}
catch (ApiException<ListDomainConfigurationsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDomainConfigurationsRequest](src/AmazonIotCore/Requests/DomainConfigurations/ListDomainConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDomainConfigurationsResponse](src/AmazonIotCore/Models/ListDomainConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListDomainConfigurationsError](src/AmazonIotCore/Errors/ListDomainConfigurationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDomainConfigurationResponse&gt; UpdateDomainConfiguration(UpdateDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates values stored in the domain configuration. Domain configurations for default endpoints can't be updated. Requires permission to access the UpdateDomainConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DomainConfigurations.UpdateDomainConfiguration(new UpdateDomainConfigurationRequest
    {
        DomainConfigurationName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateDomainConfigurationResponse
}
catch (ApiException<UpdateDomainConfigurationError> ex)
{
    if (ex.Error.TryGetCertificateValidationException(out var error))
    {
        // TODO: Handle 'error' of type CertificateValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDomainConfigurationRequest](src/AmazonIotCore/Requests/DomainConfigurations/UpdateDomainConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDomainConfigurationResponse](src/AmazonIotCore/Models/UpdateDomainConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateDomainConfigurationError](src/AmazonIotCore/Errors/UpdateDomainConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DynamicThingGroups

> Source: [DynamicThingGroups](src/AmazonIotCore/Api/DynamicThingGroups.cs)

<details>
<summary><code>Task&lt;CreateDynamicThingGroupResponse&gt; CreateDynamicThingGroup(CreateDynamicThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a dynamic thing group. Requires permission to access the CreateDynamicThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DynamicThingGroups.CreateDynamicThingGroup(new CreateDynamicThingGroupRequest
    {
        ThingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type CreateDynamicThingGroupResponse
}
catch (ApiException<CreateDynamicThingGroupError> ex)
{
    if (ex.Error.TryGetInvalidQueryException(out var error))
    {
        // TODO: Handle 'error' of type InvalidQueryException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDynamicThingGroupRequest](src/AmazonIotCore/Requests/DynamicThingGroups/CreateDynamicThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDynamicThingGroupResponse](src/AmazonIotCore/Models/CreateDynamicThingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateDynamicThingGroupError](src/AmazonIotCore/Errors/CreateDynamicThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteDynamicThingGroup(DeleteDynamicThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a dynamic thing group. Requires permission to access the DeleteDynamicThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DynamicThingGroups.DeleteDynamicThingGroup(new DeleteDynamicThingGroupRequest
    {
        ThingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteDynamicThingGroupError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDynamicThingGroupRequest](src/AmazonIotCore/Requests/DynamicThingGroups/DeleteDynamicThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteDynamicThingGroupError](src/AmazonIotCore/Errors/DeleteDynamicThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDynamicThingGroupResponse&gt; UpdateDynamicThingGroup(UpdateDynamicThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a dynamic thing group. Requires permission to access the UpdateDynamicThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DynamicThingGroups.UpdateDynamicThingGroup(new UpdateDynamicThingGroupRequest
    {
        ThingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateDynamicThingGroupResponse
}
catch (ApiException<UpdateDynamicThingGroupError> ex)
{
    if (ex.Error.TryGetInvalidQueryException(out var error))
    {
        // TODO: Handle 'error' of type InvalidQueryException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDynamicThingGroupRequest](src/AmazonIotCore/Requests/DynamicThingGroups/UpdateDynamicThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDynamicThingGroupResponse](src/AmazonIotCore/Models/UpdateDynamicThingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateDynamicThingGroupError](src/AmazonIotCore/Errors/UpdateDynamicThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EffectivePolicies

> Source: [EffectivePolicies](src/AmazonIotCore/Api/EffectivePolicies.cs)

<details>
<summary><code>Task&lt;GetEffectivePoliciesResponse&gt; GetEffectivePolicies(GetEffectivePoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of the policies that have an effect on the authorization behavior of the specified device when it connects to the IoT device gateway. Requires permission to access the GetEffectivePolicies action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EffectivePolicies.GetEffectivePolicies(new GetEffectivePoliciesRequest());
    // TODO: Handle 'response' of type GetEffectivePoliciesResponse
}
catch (ApiException<GetEffectivePoliciesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEffectivePoliciesRequest](src/AmazonIotCore/Requests/EffectivePolicies/GetEffectivePoliciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEffectivePoliciesResponse](src/AmazonIotCore/Models/GetEffectivePoliciesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetEffectivePoliciesError](src/AmazonIotCore/Errors/GetEffectivePoliciesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Endpoint

> Source: [Endpoint](src/AmazonIotCore/Api/Endpoint.cs)

<details>
<summary><code>Task&lt;DescribeEndpointResponse&gt; DescribeEndpoint(DescribeEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns or creates a unique endpoint specific to the Amazon Web Services account making the call. The first time DescribeEndpoint is called, an endpoint is created. All subsequent calls to DescribeEndpoint return the same endpoint. Requires permission to access the DescribeEndpoint action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Endpoint.DescribeEndpoint(new DescribeEndpointRequest());
    // TODO: Handle 'response' of type DescribeEndpointResponse
}
catch (ApiException<DescribeEndpointError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEndpointRequest](src/AmazonIotCore/Requests/Endpoint/DescribeEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeEndpointResponse](src/AmazonIotCore/Models/DescribeEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeEndpointError](src/AmazonIotCore/Errors/DescribeEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EventConfigurations

> Source: [EventConfigurations](src/AmazonIotCore/Api/EventConfigurations.cs)

<details>
<summary><code>Task&lt;DescribeEventConfigurationsResponse&gt; DescribeEventConfigurations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes event configurations. Requires permission to access the DescribeEventConfigurations action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EventConfigurations.DescribeEventConfigurations();
    // TODO: Handle 'response' of type DescribeEventConfigurationsResponse
}
catch (ApiException<DescribeEventConfigurationsError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeEventConfigurationsResponse](src/AmazonIotCore/Models/DescribeEventConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeEventConfigurationsError](src/AmazonIotCore/Errors/DescribeEventConfigurationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetResourceEventConfigurationResponse&gt; GetResourceEventConfiguration(GetResourceEventConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the event configuration for a particular resource identifier.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EventConfigurations.GetResourceEventConfiguration(
        new GetResourceEventConfigurationRequest
        {
            Identifier = "some example string",
            IdentifierType = IdentifierType.PartnerAccountId,
        });
    // TODO: Handle 'response' of type GetResourceEventConfigurationResponse
}
catch (ApiException<GetResourceEventConfigurationError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourceEventConfigurationRequest](src/AmazonIotCore/Requests/EventConfigurations/GetResourceEventConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetResourceEventConfigurationResponse](src/AmazonIotCore/Models/GetResourceEventConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetResourceEventConfigurationError](src/AmazonIotCore/Errors/GetResourceEventConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateEventConfigurations(UpdateEventConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the event configurations. Requires permission to access the UpdateEventConfigurations action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EventConfigurations.UpdateEventConfigurations(new UpdateEventConfigurationsRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateEventConfigurationsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEventConfigurationsRequest](src/AmazonIotCore/Requests/EventConfigurations/UpdateEventConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateEventConfigurationsError](src/AmazonIotCore/Errors/UpdateEventConfigurationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateResourceEventConfiguration(UpdateResourceEventConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update the event configuration for a particular resource identifier.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EventConfigurations.UpdateResourceEventConfiguration(
        new UpdateResourceEventConfigurationRequest
        {
            Identifier = "some example string",
            IdentifierType = IdentifierType.PartnerAccountId,
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateResourceEventConfigurationError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateResourceEventConfigurationRequest](src/AmazonIotCore/Requests/EventConfigurations/UpdateResourceEventConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateResourceEventConfigurationError](src/AmazonIotCore/Errors/UpdateResourceEventConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## FleetMetric

> Source: [FleetMetric](src/AmazonIotCore/Api/FleetMetric.cs)

<details>
<summary><code>Task&lt;CreateFleetMetricResponse&gt; CreateFleetMetric(CreateFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a fleet metric. Requires permission to access the CreateFleetMetric action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FleetMetric.CreateFleetMetric(new CreateFleetMetricRequest
    {
        MetricName = "some example string",
    });
    // TODO: Handle 'response' of type CreateFleetMetricResponse
}
catch (ApiException<CreateFleetMetricError> ex)
{
    if (ex.Error.TryGetIndexNotReadyException(out var error))
    {
        // TODO: Handle 'error' of type IndexNotReadyException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFleetMetricRequest](src/AmazonIotCore/Requests/FleetMetric/CreateFleetMetricRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFleetMetricResponse](src/AmazonIotCore/Models/CreateFleetMetricResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateFleetMetricError](src/AmazonIotCore/Errors/CreateFleetMetricError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteFleetMetric(DeleteFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified fleet metric. Returns successfully with no error if the deletion is successful or you specify a fleet metric that doesn't exist. Requires permission to access the DeleteFleetMetric action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FleetMetric.DeleteFleetMetric(new DeleteFleetMetricRequest
    {
        MetricName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteFleetMetricError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFleetMetricRequest](src/AmazonIotCore/Requests/FleetMetric/DeleteFleetMetricRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteFleetMetricError](src/AmazonIotCore/Errors/DeleteFleetMetricError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeFleetMetricResponse&gt; DescribeFleetMetric(DescribeFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified fleet metric. Requires permission to access the DescribeFleetMetric action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FleetMetric.DescribeFleetMetric(new DescribeFleetMetricRequest
    {
        MetricName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeFleetMetricResponse
}
catch (ApiException<DescribeFleetMetricError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFleetMetricRequest](src/AmazonIotCore/Requests/FleetMetric/DescribeFleetMetricRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeFleetMetricResponse](src/AmazonIotCore/Models/DescribeFleetMetricResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeFleetMetricError](src/AmazonIotCore/Errors/DescribeFleetMetricError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFleetMetricsResponse&gt; ListFleetMetrics(ListFleetMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all your fleet metrics. Requires permission to access the ListFleetMetrics action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FleetMetric.ListFleetMetrics(new ListFleetMetricsRequest());
    // TODO: Handle 'response' of type ListFleetMetricsResponse
}
catch (ApiException<ListFleetMetricsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFleetMetricsRequest](src/AmazonIotCore/Requests/FleetMetric/ListFleetMetricsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFleetMetricsResponse](src/AmazonIotCore/Models/ListFleetMetricsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListFleetMetricsError](src/AmazonIotCore/Errors/ListFleetMetricsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateFleetMetric(UpdateFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the data for a fleet metric. Requires permission to access the UpdateFleetMetric action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FleetMetric.UpdateFleetMetric(new UpdateFleetMetricRequest
    {
        MetricName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateFleetMetricError> ex)
{
    if (ex.Error.TryGetIndexNotReadyException(out var error))
    {
        // TODO: Handle 'error' of type IndexNotReadyException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFleetMetricRequest](src/AmazonIotCore/Requests/FleetMetric/UpdateFleetMetricRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateFleetMetricError](src/AmazonIotCore/Errors/UpdateFleetMetricError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## FleetMetrics

> Source: [FleetMetrics](src/AmazonIotCore/Api/FleetMetrics.cs)

<details>
<summary><code>Task&lt;ListFleetMetricsResponse&gt; ListFleetMetrics2(ListFleetMetrics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all your fleet metrics. Requires permission to access the ListFleetMetrics action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FleetMetrics.ListFleetMetrics2(new ListFleetMetrics2Request());
    // TODO: Handle 'response' of type ListFleetMetricsResponse
}
catch (ApiException<ListFleetMetrics2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFleetMetrics2Request](src/AmazonIotCore/Requests/FleetMetrics/ListFleetMetrics2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFleetMetricsResponse](src/AmazonIotCore/Models/ListFleetMetricsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListFleetMetrics2Error](src/AmazonIotCore/Errors/ListFleetMetrics2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## FuotaTasks

> Source: [FuotaTasks](src/AmazonIotCore/Api/FuotaTasks.cs)

<details>
<summary><code>Task&lt;CreateFuotaTaskResponse&gt; CreateFuotaTask(CreateFuotaTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a FUOTA task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FuotaTasks.CreateFuotaTask(new CreateFuotaTaskRequest());
    // TODO: Handle 'response' of type CreateFuotaTaskResponse
}
catch (ApiException<CreateFuotaTaskError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFuotaTaskRequest](src/AmazonIotCore/Requests/FuotaTasks/CreateFuotaTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFuotaTaskResponse](src/AmazonIotCore/Models/CreateFuotaTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateFuotaTaskError](src/AmazonIotCore/Errors/CreateFuotaTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteFuotaTask(DeleteFuotaTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a FUOTA task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FuotaTasks.DeleteFuotaTask(new DeleteFuotaTaskRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteFuotaTaskError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFuotaTaskRequest](src/AmazonIotCore/Requests/FuotaTasks/DeleteFuotaTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteFuotaTaskError](src/AmazonIotCore/Errors/DeleteFuotaTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFuotaTaskResponse&gt; GetFuotaTask(GetFuotaTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a FUOTA task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FuotaTasks.GetFuotaTask(new GetFuotaTaskRequest { Id = "some example string" });
    // TODO: Handle 'response' of type GetFuotaTaskResponse
}
catch (ApiException<GetFuotaTaskError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFuotaTaskRequest](src/AmazonIotCore/Requests/FuotaTasks/GetFuotaTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFuotaTaskResponse](src/AmazonIotCore/Models/GetFuotaTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetFuotaTaskError](src/AmazonIotCore/Errors/GetFuotaTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFuotaTasksResponse&gt; ListFuotaTasks(ListFuotaTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the FUOTA tasks registered to your AWS account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FuotaTasks.ListFuotaTasks(new ListFuotaTasksRequest());
    // TODO: Handle 'response' of type ListFuotaTasksResponse
}
catch (ApiException<ListFuotaTasksError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFuotaTasksRequest](src/AmazonIotCore/Requests/FuotaTasks/ListFuotaTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFuotaTasksResponse](src/AmazonIotCore/Models/ListFuotaTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListFuotaTasksError](src/AmazonIotCore/Errors/ListFuotaTasksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StartFuotaTask(StartFuotaTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a FUOTA task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FuotaTasks.StartFuotaTask(new StartFuotaTaskRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StartFuotaTaskError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartFuotaTaskRequest](src/AmazonIotCore/Requests/FuotaTasks/StartFuotaTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[StartFuotaTaskError](src/AmazonIotCore/Errors/StartFuotaTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateFuotaTask(UpdateFuotaTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates properties of a FUOTA task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FuotaTasks.UpdateFuotaTask(new UpdateFuotaTaskRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateFuotaTaskError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFuotaTaskRequest](src/AmazonIotCore/Requests/FuotaTasks/UpdateFuotaTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateFuotaTaskError](src/AmazonIotCore/Errors/UpdateFuotaTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Indexing

> Source: [Indexing](src/AmazonIotCore/Api/Indexing.cs)

<details>
<summary><code>Task&lt;GetIndexingConfigurationResponse&gt; GetIndexingConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the indexing configuration. Requires permission to access the GetIndexingConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Indexing.GetIndexingConfiguration();
    // TODO: Handle 'response' of type GetIndexingConfigurationResponse
}
catch (ApiException<GetIndexingConfigurationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetIndexingConfigurationResponse](src/AmazonIotCore/Models/GetIndexingConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetIndexingConfigurationError](src/AmazonIotCore/Errors/GetIndexingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateIndexingConfiguration(UpdateIndexingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the search configuration. Requires permission to access the UpdateIndexingConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Indexing.UpdateIndexingConfiguration(new UpdateIndexingConfigurationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateIndexingConfigurationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateIndexingConfigurationRequest](src/AmazonIotCore/Requests/Indexing/UpdateIndexingConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateIndexingConfigurationError](src/AmazonIotCore/Errors/UpdateIndexingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Indices

> Source: [Indices](src/AmazonIotCore/Api/Indices.cs)

<details>
<summary><code>Task&lt;DescribeIndexResponse&gt; DescribeIndex(DescribeIndexRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a search index. Requires permission to access the DescribeIndex action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Indices.DescribeIndex(new DescribeIndexRequest { IndexName = "some example string" });
    // TODO: Handle 'response' of type DescribeIndexResponse
}
catch (ApiException<DescribeIndexError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeIndexRequest](src/AmazonIotCore/Requests/Indices/DescribeIndexRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeIndexResponse](src/AmazonIotCore/Models/DescribeIndexResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeIndexError](src/AmazonIotCore/Errors/DescribeIndexError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetBucketsAggregationResponse&gt; GetBucketsAggregation(GetBucketsAggregationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Aggregates on indexed data with search queries pertaining to particular fields. Requires permission to access the GetBucketsAggregation action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Indices.GetBucketsAggregation(new GetBucketsAggregationRequest());
    // TODO: Handle 'response' of type GetBucketsAggregationResponse
}
catch (ApiException<GetBucketsAggregationError> ex)
{
    if (ex.Error.TryGetIndexNotReadyException(out var error))
    {
        // TODO: Handle 'error' of type IndexNotReadyException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBucketsAggregationRequest](src/AmazonIotCore/Requests/Indices/GetBucketsAggregationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBucketsAggregationResponse](src/AmazonIotCore/Models/GetBucketsAggregationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetBucketsAggregationError](src/AmazonIotCore/Errors/GetBucketsAggregationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCardinalityResponse&gt; GetCardinality(GetCardinalityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the approximate count of unique values that match the query. Requires permission to access the GetCardinality action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Indices.GetCardinality(new GetCardinalityRequest());
    // TODO: Handle 'response' of type GetCardinalityResponse
}
catch (ApiException<GetCardinalityError> ex)
{
    if (ex.Error.TryGetIndexNotReadyException(out var error))
    {
        // TODO: Handle 'error' of type IndexNotReadyException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCardinalityRequest](src/AmazonIotCore/Requests/Indices/GetCardinalityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCardinalityResponse](src/AmazonIotCore/Models/GetCardinalityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetCardinalityError](src/AmazonIotCore/Errors/GetCardinalityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPercentilesResponse&gt; GetPercentiles(GetPercentilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Groups the aggregated values that match the query into percentile groupings. The default percentile groupings are: 1,5,25,50,75,95,99, although you can specify your own when you call GetPercentiles. This function returns a value for each percentile group specified (or the default percentile groupings). The percentile group "1" contains the aggregated field value that occurs in approximately one percent of the values that match the query. The percentile group "5" contains the aggregated field value that occurs in approximately five percent of the values that match the query, and so on. The result is an approximation, the more values that match the query, the more accurate the percentile values. Requires permission to access the GetPercentiles action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Indices.GetPercentiles(new GetPercentilesRequest());
    // TODO: Handle 'response' of type GetPercentilesResponse
}
catch (ApiException<GetPercentilesError> ex)
{
    if (ex.Error.TryGetIndexNotReadyException(out var error))
    {
        // TODO: Handle 'error' of type IndexNotReadyException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPercentilesRequest](src/AmazonIotCore/Requests/Indices/GetPercentilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPercentilesResponse](src/AmazonIotCore/Models/GetPercentilesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetPercentilesError](src/AmazonIotCore/Errors/GetPercentilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetStatisticsResponse&gt; GetStatistics(GetStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the count, average, sum, minimum, maximum, sum of squares, variance, and standard deviation for the specified aggregated field. If the aggregation field is of type String, only the count statistic is returned. Requires permission to access the GetStatistics action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Indices.GetStatistics(new GetStatisticsRequest());
    // TODO: Handle 'response' of type GetStatisticsResponse
}
catch (ApiException<GetStatisticsError> ex)
{
    if (ex.Error.TryGetIndexNotReadyException(out var error))
    {
        // TODO: Handle 'error' of type IndexNotReadyException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStatisticsRequest](src/AmazonIotCore/Requests/Indices/GetStatisticsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStatisticsResponse](src/AmazonIotCore/Models/GetStatisticsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetStatisticsError](src/AmazonIotCore/Errors/GetStatisticsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListIndicesResponse&gt; ListIndices(ListIndicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the search indices. Requires permission to access the ListIndices action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Indices.ListIndices(new ListIndicesRequest());
    // TODO: Handle 'response' of type ListIndicesResponse
}
catch (ApiException<ListIndicesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIndicesRequest](src/AmazonIotCore/Requests/Indices/ListIndicesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListIndicesResponse](src/AmazonIotCore/Models/ListIndicesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListIndicesError](src/AmazonIotCore/Errors/ListIndicesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SearchIndexResponse&gt; SearchIndex(SearchIndexRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Searches the specified index. If a device has never connected to IoT Core or was disconnected for more than 1 hour before fleet indexing's thingConnectivityIndexingMode was enabled, the connectivity object for this device in the response will have the connected field set to false with no additional session details. Requires permission to access the SearchIndex action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Indices.SearchIndex(new SearchIndexRequest());
    // TODO: Handle 'response' of type SearchIndexResponse
}
catch (ApiException<SearchIndexError> ex)
{
    if (ex.Error.TryGetIndexNotReadyException(out var error))
    {
        // TODO: Handle 'error' of type IndexNotReadyException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchIndexRequest](src/AmazonIotCore/Requests/Indices/SearchIndexRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchIndexResponse](src/AmazonIotCore/Models/SearchIndexResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[SearchIndexError](src/AmazonIotCore/Errors/SearchIndexError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## JobTemplates

> Source: [JobTemplates](src/AmazonIotCore/Api/JobTemplates.cs)

<details>
<summary><code>Task&lt;CreateJobTemplateResponse&gt; CreateJobTemplate(CreateJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a job template. Requires permission to access the CreateJobTemplate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.JobTemplates.CreateJobTemplate(new CreateJobTemplateRequest
    {
        JobTemplateId = "some example string",
    });
    // TODO: Handle 'response' of type CreateJobTemplateResponse
}
catch (ApiException<CreateJobTemplateError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateJobTemplateRequest](src/AmazonIotCore/Requests/JobTemplates/CreateJobTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateJobTemplateResponse](src/AmazonIotCore/Models/CreateJobTemplateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateJobTemplateError](src/AmazonIotCore/Errors/CreateJobTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteJobTemplate(DeleteJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified job template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.JobTemplates.DeleteJobTemplate(new DeleteJobTemplateRequest
    {
        JobTemplateId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteJobTemplateError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteJobTemplateRequest](src/AmazonIotCore/Requests/JobTemplates/DeleteJobTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteJobTemplateError](src/AmazonIotCore/Errors/DeleteJobTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeJobTemplateResponse&gt; DescribeJobTemplate(DescribeJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a job template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.JobTemplates.DescribeJobTemplate(new DescribeJobTemplateRequest
    {
        JobTemplateId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeJobTemplateResponse
}
catch (ApiException<DescribeJobTemplateError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeJobTemplateRequest](src/AmazonIotCore/Requests/JobTemplates/DescribeJobTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeJobTemplateResponse](src/AmazonIotCore/Models/DescribeJobTemplateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeJobTemplateError](src/AmazonIotCore/Errors/DescribeJobTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobTemplatesResponse&gt; ListJobTemplates(ListJobTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of job templates. Requires permission to access the ListJobTemplates action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.JobTemplates.ListJobTemplates(new ListJobTemplatesRequest());
    // TODO: Handle 'response' of type ListJobTemplatesResponse
}
catch (ApiException<ListJobTemplatesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobTemplatesRequest](src/AmazonIotCore/Requests/JobTemplates/ListJobTemplatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobTemplatesResponse](src/AmazonIotCore/Models/ListJobTemplatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListJobTemplatesError](src/AmazonIotCore/Errors/ListJobTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Jobs

> Source: [Jobs](src/AmazonIotCore/Api/Jobs.cs)

<details>
<summary><code>Task&lt;AssociateTargetsWithJobResponse&gt; AssociateTargetsWithJob(AssociateTargetsWithJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a group with a continuous job. The following criteria must be met: The job must have been created with the targetSelection field set to "CONTINUOUS". The job status must currently be "IN_PROGRESS". The total number of targets associated with a job must not exceed 100. Requires permission to access the AssociateTargetsWithJob action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.AssociateTargetsWithJob(new AssociateTargetsWithJobRequest
    {
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type AssociateTargetsWithJobResponse
}
catch (ApiException<AssociateTargetsWithJobError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateTargetsWithJobRequest](src/AmazonIotCore/Requests/Jobs/AssociateTargetsWithJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociateTargetsWithJobResponse](src/AmazonIotCore/Models/AssociateTargetsWithJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AssociateTargetsWithJobError](src/AmazonIotCore/Errors/AssociateTargetsWithJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CancelJobResponse&gt; CancelJob(CancelJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a job. Requires permission to access the CancelJob action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.CancelJob(new CancelJobRequest { JobId = "some example string" });
    // TODO: Handle 'response' of type CancelJobResponse
}
catch (ApiException<CancelJobError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelJobRequest](src/AmazonIotCore/Requests/Jobs/CancelJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelJobResponse](src/AmazonIotCore/Models/CancelJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CancelJobError](src/AmazonIotCore/Errors/CancelJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateJobResponse&gt; CreateJob(CreateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a job. Requires permission to access the CreateJob action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.CreateJob(new CreateJobRequest { JobId = "some example string" });
    // TODO: Handle 'response' of type CreateJobResponse
}
catch (ApiException<CreateJobError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateJobRequest](src/AmazonIotCore/Requests/Jobs/CreateJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateJobResponse](src/AmazonIotCore/Models/CreateJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateJobError](src/AmazonIotCore/Errors/CreateJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteJob(DeleteJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a job and its related job executions. Deleting a job may take time, depending on the number of job executions created for the job and various other factors. While the job is being deleted, the status of the job will be shown as "DELETION_IN_PROGRESS". Attempting to delete or cancel a job whose status is already "DELETION_IN_PROGRESS" will result in an error. Only 10 jobs may have status "DELETION_IN_PROGRESS" at the same time, or a LimitExceededException will occur. Requires permission to access the DeleteJob action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.DeleteJob(new DeleteJobRequest { JobId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteJobError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteJobRequest](src/AmazonIotCore/Requests/Jobs/DeleteJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteJobError](src/AmazonIotCore/Errors/DeleteJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeJobResponse&gt; DescribeJob(DescribeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a job. Requires permission to access the DescribeJob action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.DescribeJob(new DescribeJobRequest { JobId = "some example string" });
    // TODO: Handle 'response' of type DescribeJobResponse
}
catch (ApiException<DescribeJobError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeJobRequest](src/AmazonIotCore/Requests/Jobs/DescribeJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeJobResponse](src/AmazonIotCore/Models/DescribeJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeJobError](src/AmazonIotCore/Errors/DescribeJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeJobExecutionResponse&gt; DescribeJobExecution(DescribeJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a job execution. Requires permission to access the DescribeJobExecution action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.DescribeJobExecution(new DescribeJobExecutionRequest
    {
        JobId = "some example string",
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeJobExecutionResponse
}
catch (ApiException<DescribeJobExecutionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeJobExecutionRequest](src/AmazonIotCore/Requests/Jobs/DescribeJobExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeJobExecutionResponse](src/AmazonIotCore/Models/DescribeJobExecutionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeJobExecutionError](src/AmazonIotCore/Errors/DescribeJobExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetJobDocumentResponse&gt; GetJobDocument(GetJobDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a job document. Requires permission to access the GetJobDocument action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.GetJobDocument(new GetJobDocumentRequest { JobId = "some example string" });
    // TODO: Handle 'response' of type GetJobDocumentResponse
}
catch (ApiException<GetJobDocumentError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetJobDocumentRequest](src/AmazonIotCore/Requests/Jobs/GetJobDocumentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetJobDocumentResponse](src/AmazonIotCore/Models/GetJobDocumentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetJobDocumentError](src/AmazonIotCore/Errors/GetJobDocumentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobExecutionsForJobResponse&gt; ListJobExecutionsForJob(ListJobExecutionsForJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the job executions for a job. Requires permission to access the ListJobExecutionsForJob action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.ListJobExecutionsForJob(new ListJobExecutionsForJobRequest
    {
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type ListJobExecutionsForJobResponse
}
catch (ApiException<ListJobExecutionsForJobError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobExecutionsForJobRequest](src/AmazonIotCore/Requests/Jobs/ListJobExecutionsForJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobExecutionsForJobResponse](src/AmazonIotCore/Models/ListJobExecutionsForJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListJobExecutionsForJobError](src/AmazonIotCore/Errors/ListJobExecutionsForJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobExecutionsForThingResponse&gt; ListJobExecutionsForThing(ListJobExecutionsForThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the job executions for the specified thing. Requires permission to access the ListJobExecutionsForThing action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.ListJobExecutionsForThing(new ListJobExecutionsForThingRequest
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type ListJobExecutionsForThingResponse
}
catch (ApiException<ListJobExecutionsForThingError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobExecutionsForThingRequest](src/AmazonIotCore/Requests/Jobs/ListJobExecutionsForThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobExecutionsForThingResponse](src/AmazonIotCore/Models/ListJobExecutionsForThingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListJobExecutionsForThingError](src/AmazonIotCore/Errors/ListJobExecutionsForThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobsResponse&gt; ListJobs(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists jobs. Requires permission to access the ListJobs action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.ListJobs(new ListJobsRequest());
    // TODO: Handle 'response' of type ListJobsResponse
}
catch (ApiException<ListJobsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobsRequest](src/AmazonIotCore/Requests/Jobs/ListJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobsResponse](src/AmazonIotCore/Models/ListJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListJobsError](src/AmazonIotCore/Errors/ListJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartNextPendingJobExecutionResponse&gt; StartNextPendingJobExecution(StartNextPendingJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets and starts the next pending (status IN_PROGRESS or QUEUED) job execution for a thing. Requires permission to access the StartNextPendingJobExecution action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.StartNextPendingJobExecution(new StartNextPendingJobExecutionRequest
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type StartNextPendingJobExecutionResponse
}
catch (ApiException<StartNextPendingJobExecutionError> ex)
{
    if (ex.Error.TryGetCertificateValidationException(out var error))
    {
        // TODO: Handle 'error' of type CertificateValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartNextPendingJobExecutionRequest](src/AmazonIotCore/Requests/Jobs/StartNextPendingJobExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartNextPendingJobExecutionResponse](src/AmazonIotCore/Models/StartNextPendingJobExecutionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[StartNextPendingJobExecutionError](src/AmazonIotCore/Errors/StartNextPendingJobExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateJob(UpdateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates supported fields of the specified job. Requires permission to access the UpdateJob action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.UpdateJob(new UpdateJobRequest { JobId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateJobError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateJobRequest](src/AmazonIotCore/Requests/Jobs/UpdateJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateJobError](src/AmazonIotCore/Errors/UpdateJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateJobExecutionResponse&gt; UpdateJobExecution(UpdateJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the status of a job execution. Requires permission to access the UpdateJobExecution action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.UpdateJobExecution(new UpdateJobExecutionRequest
    {
        JobId = "some example string",
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateJobExecutionResponse
}
catch (ApiException<UpdateJobExecutionError> ex)
{
    if (ex.Error.TryGetCertificateValidationException(out var error))
    {
        // TODO: Handle 'error' of type CertificateValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateJobExecutionRequest](src/AmazonIotCore/Requests/Jobs/UpdateJobExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateJobExecutionResponse](src/AmazonIotCore/Models/UpdateJobExecutionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateJobExecutionError](src/AmazonIotCore/Errors/UpdateJobExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## KeysAndCertificate

> Source: [KeysAndCertificate](src/AmazonIotCore/Api/KeysAndCertificate.cs)

<details>
<summary><code>Task&lt;CreateKeysAndCertificateResponse&gt; CreateKeysAndCertificate(CreateKeysAndCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a 2048-bit RSA key pair and issues an X.509 certificate using the issued public key. You can also call CreateKeysAndCertificate over MQTT from a device, for more information, see Provisioning MQTT API. Note This is the only time IoT issues the private key for this certificate, so it is important to keep it in a secure location. Requires permission to access the CreateKeysAndCertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KeysAndCertificate.CreateKeysAndCertificate(new CreateKeysAndCertificateRequest());
    // TODO: Handle 'response' of type CreateKeysAndCertificateResponse
}
catch (ApiException<CreateKeysAndCertificateError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateKeysAndCertificateRequest](src/AmazonIotCore/Requests/KeysAndCertificate/CreateKeysAndCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateKeysAndCertificateResponse](src/AmazonIotCore/Models/CreateKeysAndCertificateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateKeysAndCertificateError](src/AmazonIotCore/Errors/CreateKeysAndCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LogLevels

> Source: [LogLevels](src/AmazonIotCore/Api/LogLevels.cs)

<details>
<summary><code>Task&lt;GetLogLevelsByResourceTypesResponse&gt; GetLogLevelsByResourceTypes(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns current default log levels or log levels by resource types. Based on the resource type, log levels can be returned for wireless device, wireless gateway, or FUOTA task log options.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LogLevels.GetLogLevelsByResourceTypes();
    // TODO: Handle 'response' of type GetLogLevelsByResourceTypesResponse
}
catch (ApiException<GetLogLevelsByResourceTypesError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLogLevelsByResourceTypesResponse](src/AmazonIotCore/Models/GetLogLevelsByResourceTypesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetLogLevelsByResourceTypesError](src/AmazonIotCore/Errors/GetLogLevelsByResourceTypesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetResourceLogLevelResponse&gt; GetResourceLogLevel(GetResourceLogLevelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetches the log-level override, if any, for a given resource ID and resource type..

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LogLevels.GetResourceLogLevel(new GetResourceLogLevelRequest
    {
        ResourceIdentifier = "some example string",
        ResourceType = "some example string",
    });
    // TODO: Handle 'response' of type GetResourceLogLevelResponse
}
catch (ApiException<GetResourceLogLevelError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourceLogLevelRequest](src/AmazonIotCore/Requests/LogLevels/GetResourceLogLevelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetResourceLogLevelResponse](src/AmazonIotCore/Models/GetResourceLogLevelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetResourceLogLevelError](src/AmazonIotCore/Errors/GetResourceLogLevelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; PutResourceLogLevel(PutResourceLogLevelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the log-level override for a resource ID and resource type. A limit of 200 log level override can be set per account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LogLevels.PutResourceLogLevel(new PutResourceLogLevelRequest
    {
        ResourceIdentifier = "some example string",
        ResourceType = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<PutResourceLogLevelError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutResourceLogLevelRequest](src/AmazonIotCore/Requests/LogLevels/PutResourceLogLevelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[PutResourceLogLevelError](src/AmazonIotCore/Errors/PutResourceLogLevelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ResetAllResourceLogLevels(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the log-level overrides for all resources; wireless devices, wireless gateways, and FUOTA tasks.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LogLevels.ResetAllResourceLogLevels();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ResetAllResourceLogLevelsError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ResetAllResourceLogLevelsError](src/AmazonIotCore/Errors/ResetAllResourceLogLevelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ResetResourceLogLevel(ResetResourceLogLevelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the log-level override, if any, for a specific resource ID and resource type. It can be used for a wireless device, a wireless gateway, or a FUOTA task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LogLevels.ResetResourceLogLevel(new ResetResourceLogLevelRequest
    {
        ResourceIdentifier = "some example string",
        ResourceType = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ResetResourceLogLevelError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResetResourceLogLevelRequest](src/AmazonIotCore/Requests/LogLevels/ResetResourceLogLevelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ResetResourceLogLevelError](src/AmazonIotCore/Errors/ResetResourceLogLevelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateLogLevelsByResourceTypes(UpdateLogLevelsByResourceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Set default log level, or log levels by resource types. This can be for wireless device, wireless gateway, or FUOTA task log options, and is used to control the log messages that'll be displayed in CloudWatch.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LogLevels.UpdateLogLevelsByResourceTypes(new UpdateLogLevelsByResourceTypesRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateLogLevelsByResourceTypesError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLogLevelsByResourceTypesRequest](src/AmazonIotCore/Requests/LogLevels/UpdateLogLevelsByResourceTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateLogLevelsByResourceTypesError](src/AmazonIotCore/Errors/UpdateLogLevelsByResourceTypesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LoggingOptionsApi

> Source: [LoggingOptionsApi](src/AmazonIotCore/Api/LoggingOptionsApi.cs)

<details>
<summary><code>Task&lt;GetLoggingOptionsResponse&gt; GetLoggingOptions(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the logging options. NOTE: use of this command is not recommended. Use GetV2LoggingOptions instead. Requires permission to access the GetLoggingOptions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LoggingOptionsApi.GetLoggingOptions();
    // TODO: Handle 'response' of type GetLoggingOptionsResponse
}
catch (ApiException<GetLoggingOptionsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLoggingOptionsResponse](src/AmazonIotCore/Models/GetLoggingOptionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetLoggingOptionsError](src/AmazonIotCore/Errors/GetLoggingOptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; SetLoggingOptions(SetLoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the logging options. NOTE: use of this command is not recommended. Use SetV2LoggingOptions instead. Requires permission to access the SetLoggingOptions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LoggingOptionsApi.SetLoggingOptions(new SetLoggingOptionsRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<SetLoggingOptionsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetLoggingOptionsRequest](src/AmazonIotCore/Requests/LoggingOptionsApi/SetLoggingOptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[SetLoggingOptionsError](src/AmazonIotCore/Errors/SetLoggingOptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ManagedJobTemplates

> Source: [ManagedJobTemplates](src/AmazonIotCore/Api/ManagedJobTemplates.cs)

<details>
<summary><code>Task&lt;DescribeManagedJobTemplateResponse&gt; DescribeManagedJobTemplate(DescribeManagedJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

View details of a managed job template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ManagedJobTemplates.DescribeManagedJobTemplate(new DescribeManagedJobTemplateRequest
    {
        TemplateName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeManagedJobTemplateResponse
}
catch (ApiException<DescribeManagedJobTemplateError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeManagedJobTemplateRequest](src/AmazonIotCore/Requests/ManagedJobTemplates/DescribeManagedJobTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeManagedJobTemplateResponse](src/AmazonIotCore/Models/DescribeManagedJobTemplateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeManagedJobTemplateError](src/AmazonIotCore/Errors/DescribeManagedJobTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListManagedJobTemplatesResponse&gt; ListManagedJobTemplates(ListManagedJobTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of managed job templates.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ManagedJobTemplates.ListManagedJobTemplates(new ListManagedJobTemplatesRequest());
    // TODO: Handle 'response' of type ListManagedJobTemplatesResponse
}
catch (ApiException<ListManagedJobTemplatesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListManagedJobTemplatesRequest](src/AmazonIotCore/Requests/ManagedJobTemplates/ListManagedJobTemplatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListManagedJobTemplatesResponse](src/AmazonIotCore/Models/ListManagedJobTemplatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListManagedJobTemplatesError](src/AmazonIotCore/Errors/ListManagedJobTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MetricValues

> Source: [MetricValues](src/AmazonIotCore/Api/MetricValues.cs)

<details>
<summary><code>Task&lt;ListMetricValuesResponse&gt; ListMetricValues(ListMetricValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the values reported for an IoT Device Defender metric (device-side metric, cloud-side metric, or custom metric) by the given thing during the specified time period.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetricValues.ListMetricValues(new ListMetricValuesRequest
    {
        ThingName = "some example string",
        MetricName = "some example string",
        StartTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        EndTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
    });
    // TODO: Handle 'response' of type ListMetricValuesResponse
}
catch (ApiException<ListMetricValuesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMetricValuesRequest](src/AmazonIotCore/Requests/MetricValues/ListMetricValuesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMetricValuesResponse](src/AmazonIotCore/Models/ListMetricValuesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListMetricValuesError](src/AmazonIotCore/Errors/ListMetricValuesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Mitigationactions

> Source: [Mitigationactions](src/AmazonIotCore/Api/Mitigationactions.cs)

<details>
<summary><code>Task&lt;CreateMitigationActionResponse&gt; CreateMitigationAction(CreateMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Defines an action that can be applied to audit findings by using StartAuditMitigationActionsTask. Only certain types of mitigation actions can be applied to specific check names. For more information, see Mitigation actions. Each mitigation action can apply only one type of change. Requires permission to access the CreateMitigationAction action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mitigationactions.CreateMitigationAction(new CreateMitigationActionRequest
    {
        ActionName = "some example string",
    });
    // TODO: Handle 'response' of type CreateMitigationActionResponse
}
catch (ApiException<CreateMitigationActionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMitigationActionRequest](src/AmazonIotCore/Requests/Mitigationactions/CreateMitigationActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateMitigationActionResponse](src/AmazonIotCore/Models/CreateMitigationActionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateMitigationActionError](src/AmazonIotCore/Errors/CreateMitigationActionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteMitigationAction(DeleteMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a defined mitigation action from your Amazon Web Services accounts. Requires permission to access the DeleteMitigationAction action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mitigationactions.DeleteMitigationAction(new DeleteMitigationActionRequest
    {
        ActionName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteMitigationActionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMitigationActionRequest](src/AmazonIotCore/Requests/Mitigationactions/DeleteMitigationActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteMitigationActionError](src/AmazonIotCore/Errors/DeleteMitigationActionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeMitigationActionResponse&gt; DescribeMitigationAction(DescribeMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a mitigation action. Requires permission to access the DescribeMitigationAction action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mitigationactions.DescribeMitigationAction(new DescribeMitigationActionRequest
    {
        ActionName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeMitigationActionResponse
}
catch (ApiException<DescribeMitigationActionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMitigationActionRequest](src/AmazonIotCore/Requests/Mitigationactions/DescribeMitigationActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeMitigationActionResponse](src/AmazonIotCore/Models/DescribeMitigationActionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeMitigationActionError](src/AmazonIotCore/Errors/DescribeMitigationActionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMitigationActionsResponse&gt; ListMitigationActions(ListMitigationActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of all mitigation actions that match the specified filter criteria. Requires permission to access the ListMitigationActions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mitigationactions.ListMitigationActions(new ListMitigationActionsRequest());
    // TODO: Handle 'response' of type ListMitigationActionsResponse
}
catch (ApiException<ListMitigationActionsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMitigationActionsRequest](src/AmazonIotCore/Requests/Mitigationactions/ListMitigationActionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMitigationActionsResponse](src/AmazonIotCore/Models/ListMitigationActionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListMitigationActionsError](src/AmazonIotCore/Errors/ListMitigationActionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateMitigationActionResponse&gt; UpdateMitigationAction(UpdateMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the definition for the specified mitigation action. Requires permission to access the UpdateMitigationAction action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mitigationactions.UpdateMitigationAction(new UpdateMitigationActionRequest
    {
        ActionName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateMitigationActionResponse
}
catch (ApiException<UpdateMitigationActionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMitigationActionRequest](src/AmazonIotCore/Requests/Mitigationactions/UpdateMitigationActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateMitigationActionResponse](src/AmazonIotCore/Models/UpdateMitigationActionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateMitigationActionError](src/AmazonIotCore/Errors/UpdateMitigationActionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MulticastGroups

> Source: [MulticastGroups](src/AmazonIotCore/Api/MulticastGroups.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AssociateMulticastGroupWithFuotaTask(AssociateMulticastGroupWithFuotaTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associate a multicast group with a FUOTA task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MulticastGroups.AssociateMulticastGroupWithFuotaTask(
        new AssociateMulticastGroupWithFuotaTaskRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AssociateMulticastGroupWithFuotaTaskError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateMulticastGroupWithFuotaTaskRequest](src/AmazonIotCore/Requests/MulticastGroups/AssociateMulticastGroupWithFuotaTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AssociateMulticastGroupWithFuotaTaskError](src/AmazonIotCore/Errors/AssociateMulticastGroupWithFuotaTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateMulticastGroupResponse&gt; CreateMulticastGroup(CreateMulticastGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a multicast group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MulticastGroups.CreateMulticastGroup(new CreateMulticastGroupRequest());
    // TODO: Handle 'response' of type CreateMulticastGroupResponse
}
catch (ApiException<CreateMulticastGroupError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMulticastGroupRequest](src/AmazonIotCore/Requests/MulticastGroups/CreateMulticastGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateMulticastGroupResponse](src/AmazonIotCore/Models/CreateMulticastGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateMulticastGroupError](src/AmazonIotCore/Errors/CreateMulticastGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteMulticastGroup(DeleteMulticastGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a multicast group if it is not in use by a FUOTA task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MulticastGroups.DeleteMulticastGroup(new DeleteMulticastGroupRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteMulticastGroupError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMulticastGroupRequest](src/AmazonIotCore/Requests/MulticastGroups/DeleteMulticastGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteMulticastGroupError](src/AmazonIotCore/Errors/DeleteMulticastGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateMulticastGroupFromFuotaTask(DisassociateMulticastGroupFromFuotaTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a multicast group from a FUOTA task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MulticastGroups.DisassociateMulticastGroupFromFuotaTask(
        new DisassociateMulticastGroupFromFuotaTaskRequest
        {
            Id = "some example string",
            MulticastGroupId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateMulticastGroupFromFuotaTaskError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateMulticastGroupFromFuotaTaskRequest](src/AmazonIotCore/Requests/MulticastGroups/DisassociateMulticastGroupFromFuotaTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DisassociateMulticastGroupFromFuotaTaskError](src/AmazonIotCore/Errors/DisassociateMulticastGroupFromFuotaTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMulticastGroupResponse&gt; GetMulticastGroup(GetMulticastGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a multicast group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MulticastGroups.GetMulticastGroup(new GetMulticastGroupRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type GetMulticastGroupResponse
}
catch (ApiException<GetMulticastGroupError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMulticastGroupRequest](src/AmazonIotCore/Requests/MulticastGroups/GetMulticastGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMulticastGroupResponse](src/AmazonIotCore/Models/GetMulticastGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetMulticastGroupError](src/AmazonIotCore/Errors/GetMulticastGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMulticastGroupsResponse&gt; ListMulticastGroups(ListMulticastGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the multicast groups registered to your AWS account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MulticastGroups.ListMulticastGroups(new ListMulticastGroupsRequest());
    // TODO: Handle 'response' of type ListMulticastGroupsResponse
}
catch (ApiException<ListMulticastGroupsError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMulticastGroupsRequest](src/AmazonIotCore/Requests/MulticastGroups/ListMulticastGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMulticastGroupsResponse](src/AmazonIotCore/Models/ListMulticastGroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListMulticastGroupsError](src/AmazonIotCore/Errors/ListMulticastGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMulticastGroupsByFuotaTaskResponse&gt; ListMulticastGroupsByFuotaTask(ListMulticastGroupsByFuotaTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all multicast groups associated with a FUOTA task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MulticastGroups.ListMulticastGroupsByFuotaTask(new ListMulticastGroupsByFuotaTaskRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type ListMulticastGroupsByFuotaTaskResponse
}
catch (ApiException<ListMulticastGroupsByFuotaTaskError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMulticastGroupsByFuotaTaskRequest](src/AmazonIotCore/Requests/MulticastGroups/ListMulticastGroupsByFuotaTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMulticastGroupsByFuotaTaskResponse](src/AmazonIotCore/Models/ListMulticastGroupsByFuotaTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListMulticastGroupsByFuotaTaskError](src/AmazonIotCore/Errors/ListMulticastGroupsByFuotaTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateMulticastGroup(UpdateMulticastGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates properties of a multicast group session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MulticastGroups.UpdateMulticastGroup(new UpdateMulticastGroupRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateMulticastGroupError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMulticastGroupRequest](src/AmazonIotCore/Requests/MulticastGroups/UpdateMulticastGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateMulticastGroupError](src/AmazonIotCore/Errors/UpdateMulticastGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## NetworkAnalyzerConfigurationsApi

> Source: [NetworkAnalyzerConfigurationsApi](src/AmazonIotCore/Api/NetworkAnalyzerConfigurationsApi.cs)

<details>
<summary><code>Task&lt;CreateNetworkAnalyzerConfigurationResponse&gt; CreateNetworkAnalyzerConfiguration(CreateNetworkAnalyzerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new network analyzer configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkAnalyzerConfigurationsApi.CreateNetworkAnalyzerConfiguration(
        new CreateNetworkAnalyzerConfigurationRequest());
    // TODO: Handle 'response' of type CreateNetworkAnalyzerConfigurationResponse
}
catch (ApiException<CreateNetworkAnalyzerConfigurationError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateNetworkAnalyzerConfigurationRequest](src/AmazonIotCore/Requests/NetworkAnalyzerConfigurationsApi/CreateNetworkAnalyzerConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateNetworkAnalyzerConfigurationResponse](src/AmazonIotCore/Models/CreateNetworkAnalyzerConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateNetworkAnalyzerConfigurationError](src/AmazonIotCore/Errors/CreateNetworkAnalyzerConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteNetworkAnalyzerConfiguration(DeleteNetworkAnalyzerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a network analyzer configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkAnalyzerConfigurationsApi.DeleteNetworkAnalyzerConfiguration(
        new DeleteNetworkAnalyzerConfigurationRequest { ConfigurationName = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteNetworkAnalyzerConfigurationError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteNetworkAnalyzerConfigurationRequest](src/AmazonIotCore/Requests/NetworkAnalyzerConfigurationsApi/DeleteNetworkAnalyzerConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteNetworkAnalyzerConfigurationError](src/AmazonIotCore/Errors/DeleteNetworkAnalyzerConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetNetworkAnalyzerConfigurationResponse&gt; GetNetworkAnalyzerConfiguration(GetNetworkAnalyzerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get network analyzer configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkAnalyzerConfigurationsApi.GetNetworkAnalyzerConfiguration(
        new GetNetworkAnalyzerConfigurationRequest { ConfigurationName = "some example string" });
    // TODO: Handle 'response' of type GetNetworkAnalyzerConfigurationResponse
}
catch (ApiException<GetNetworkAnalyzerConfigurationError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNetworkAnalyzerConfigurationRequest](src/AmazonIotCore/Requests/NetworkAnalyzerConfigurationsApi/GetNetworkAnalyzerConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetNetworkAnalyzerConfigurationResponse](src/AmazonIotCore/Models/GetNetworkAnalyzerConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetNetworkAnalyzerConfigurationError](src/AmazonIotCore/Errors/GetNetworkAnalyzerConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNetworkAnalyzerConfigurationsResponse&gt; ListNetworkAnalyzerConfigurations(ListNetworkAnalyzerConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the network analyzer configurations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkAnalyzerConfigurationsApi.ListNetworkAnalyzerConfigurations(
        new ListNetworkAnalyzerConfigurationsRequest());
    // TODO: Handle 'response' of type ListNetworkAnalyzerConfigurationsResponse
}
catch (ApiException<ListNetworkAnalyzerConfigurationsError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNetworkAnalyzerConfigurationsRequest](src/AmazonIotCore/Requests/NetworkAnalyzerConfigurationsApi/ListNetworkAnalyzerConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNetworkAnalyzerConfigurationsResponse](src/AmazonIotCore/Models/ListNetworkAnalyzerConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListNetworkAnalyzerConfigurationsError](src/AmazonIotCore/Errors/ListNetworkAnalyzerConfigurationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateNetworkAnalyzerConfiguration(UpdateNetworkAnalyzerConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update network analyzer configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkAnalyzerConfigurationsApi.UpdateNetworkAnalyzerConfiguration(
        new UpdateNetworkAnalyzerConfigurationRequest { ConfigurationName = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateNetworkAnalyzerConfigurationError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateNetworkAnalyzerConfigurationRequest](src/AmazonIotCore/Requests/NetworkAnalyzerConfigurationsApi/UpdateNetworkAnalyzerConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateNetworkAnalyzerConfigurationError](src/AmazonIotCore/Errors/UpdateNetworkAnalyzerConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonIotCore/Api/Operations.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AssociateMulticastGroupWithFuotaTask2(AssociateMulticastGroupWithFuotaTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associate a multicast group with a FUOTA task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AssociateMulticastGroupWithFuotaTask2(
        new AssociateMulticastGroupWithFuotaTask2Request { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AssociateMulticastGroupWithFuotaTask2Error> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateMulticastGroupWithFuotaTask2Request](src/AmazonIotCore/Requests/Operations/AssociateMulticastGroupWithFuotaTask2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AssociateMulticastGroupWithFuotaTask2Error](src/AmazonIotCore/Errors/AssociateMulticastGroupWithFuotaTask2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AssociateSbomWithPackageVersionResponse&gt; AssociateSbomWithPackageVersion(AssociateSbomWithPackageVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates the selected software bill of materials (SBOM) with a specific software package version. Requires permission to access the AssociateSbomWithPackageVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AssociateSbomWithPackageVersion(new AssociateSbomWithPackageVersionRequest
    {
        PackageName = "some example string",
        VersionName = "some example string",
    });
    // TODO: Handle 'response' of type AssociateSbomWithPackageVersionResponse
}
catch (ApiException<AssociateSbomWithPackageVersionError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateSbomWithPackageVersionRequest](src/AmazonIotCore/Requests/Operations/AssociateSbomWithPackageVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociateSbomWithPackageVersionResponse](src/AmazonIotCore/Models/AssociateSbomWithPackageVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AssociateSbomWithPackageVersionError](src/AmazonIotCore/Errors/AssociateSbomWithPackageVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AssociateWirelessDeviceWithFuotaTask(AssociateWirelessDeviceWithFuotaTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associate a wireless device with a FUOTA task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AssociateWirelessDeviceWithFuotaTask(
        new AssociateWirelessDeviceWithFuotaTaskRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AssociateWirelessDeviceWithFuotaTaskError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateWirelessDeviceWithFuotaTaskRequest](src/AmazonIotCore/Requests/Operations/AssociateWirelessDeviceWithFuotaTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AssociateWirelessDeviceWithFuotaTaskError](src/AmazonIotCore/Errors/AssociateWirelessDeviceWithFuotaTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AssociateWirelessDeviceWithMulticastGroup(AssociateWirelessDeviceWithMulticastGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a wireless device with a multicast group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AssociateWirelessDeviceWithMulticastGroup(
        new AssociateWirelessDeviceWithMulticastGroupRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AssociateWirelessDeviceWithMulticastGroupError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateWirelessDeviceWithMulticastGroupRequest](src/AmazonIotCore/Requests/Operations/AssociateWirelessDeviceWithMulticastGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AssociateWirelessDeviceWithMulticastGroupError](src/AmazonIotCore/Errors/AssociateWirelessDeviceWithMulticastGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CloseTunnel(CloseTunnelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Closes a tunnel identified by the unique tunnel id. When a CloseTunnel request is received, we close the WebSocket connections between the client and proxy server so no data can be transmitted. Requires permission to access the CloseTunnel action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CloseTunnel(new CloseTunnelOperationRequest
    {
        XAmzTarget = XAmzTarget.IoTSecuredTunnelingCloseTunnel,
    });
}
catch (ApiException<CloseTunnelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CloseTunnelOperationRequest](src/AmazonIotCore/Requests/Operations/CloseTunnelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CloseTunnelError](src/AmazonIotCore/Errors/CloseTunnelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteConnection(DeleteConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disconnects a connected MQTT client from Amazon Web Services IoT Core. When you disconnect a client, Amazon Web Services IoT Core closes the client's network connection and optionally cleans the session state. Requires permission to access the DeleteConnection action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteConnection(new DeleteConnectionRequest
    {
        ClientId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteConnectionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConnectionRequest](src/AmazonIotCore/Requests/Operations/DeleteConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteConnectionError](src/AmazonIotCore/Errors/DeleteConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteV2LoggingLevel(DeleteV2LoggingLevelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a logging level. Requires permission to access the DeleteV2LoggingLevel action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteV2LoggingLevel(new DeleteV2LoggingLevelRequest
    {
        TargetType = TargetTypeVariantQipmwb.Default,
        TargetName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteV2LoggingLevelError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteV2LoggingLevelRequest](src/AmazonIotCore/Requests/Operations/DeleteV2LoggingLevelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteV2LoggingLevelError](src/AmazonIotCore/Errors/DeleteV2LoggingLevelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeregisterWirelessDevice(DeregisterWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deregister a wireless device from AWS IoT Wireless.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeregisterWirelessDevice(new DeregisterWirelessDeviceRequest
    {
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeregisterWirelessDeviceError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeregisterWirelessDeviceRequest](src/AmazonIotCore/Requests/Operations/DeregisterWirelessDeviceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeregisterWirelessDeviceError](src/AmazonIotCore/Errors/DeregisterWirelessDeviceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeEncryptionConfigurationResponse&gt; DescribeEncryptionConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the encryption configuration for resources and data of your Amazon Web Services account in Amazon Web Services IoT Core. For more information, see Data encryption at rest in the Amazon Web Services IoT Core Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeEncryptionConfiguration();
    // TODO: Handle 'response' of type DescribeEncryptionConfigurationResponse
}
catch (ApiException<DescribeEncryptionConfigurationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeEncryptionConfigurationResponse](src/AmazonIotCore/Models/DescribeEncryptionConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeEncryptionConfigurationError](src/AmazonIotCore/Errors/DescribeEncryptionConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeTunnel(DescribeTunnelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a tunnel identified by the unique tunnel id. Requires permission to access the DescribeTunnel action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeTunnel(new DescribeTunnelOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeTunnel.IoTSecuredTunnelingDescribeTunnel,
    });
}
catch (ApiException<DescribeTunnelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTunnelOperationRequest](src/AmazonIotCore/Requests/Operations/DescribeTunnelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeTunnelError](src/AmazonIotCore/Errors/DescribeTunnelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateSbomFromPackageVersion(DisassociateSbomFromPackageVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates the selected software bill of materials (SBOM) from a specific software package version. Requires permission to access the DisassociateSbomWithPackageVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DisassociateSbomFromPackageVersion(
        new DisassociateSbomFromPackageVersionRequest
        {
            PackageName = "some example string",
            VersionName = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateSbomFromPackageVersionError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateSbomFromPackageVersionRequest](src/AmazonIotCore/Requests/Operations/DisassociateSbomFromPackageVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DisassociateSbomFromPackageVersionError](src/AmazonIotCore/Errors/DisassociateSbomFromPackageVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetConnectionResponse&gt; GetConnection(GetConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves connection information for the specified MQTT client. Requires permission to access the GetConnection action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetConnection(new GetConnectionRequest { ClientId = "some example string" });
    // TODO: Handle 'response' of type GetConnectionResponse
}
catch (ApiException<GetConnectionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConnectionRequest](src/AmazonIotCore/Requests/Operations/GetConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConnectionResponse](src/AmazonIotCore/Models/GetConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetConnectionError](src/AmazonIotCore/Errors/GetConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEventConfigurationByResourceTypesResponse&gt; GetEventConfigurationByResourceTypes(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the event configuration based on resource types.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetEventConfigurationByResourceTypes();
    // TODO: Handle 'response' of type GetEventConfigurationByResourceTypesResponse
}
catch (ApiException<GetEventConfigurationByResourceTypesError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEventConfigurationByResourceTypesResponse](src/AmazonIotCore/Models/GetEventConfigurationByResourceTypesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetEventConfigurationByResourceTypesError](src/AmazonIotCore/Errors/GetEventConfigurationByResourceTypesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMetricConfigurationResponse&gt; GetMetricConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the metric configuration status for this AWS account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetMetricConfiguration();
    // TODO: Handle 'response' of type GetMetricConfigurationResponse
}
catch (ApiException<GetMetricConfigurationError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMetricConfigurationResponse](src/AmazonIotCore/Models/GetMetricConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetMetricConfigurationError](src/AmazonIotCore/Errors/GetMetricConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMetricsResponse&gt; GetMetrics(GetMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the summary metrics for this AWS account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetMetrics(new GetMetricsRequest());
    // TODO: Handle 'response' of type GetMetricsResponse
}
catch (ApiException<GetMetricsError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMetricsRequest](src/AmazonIotCore/Requests/Operations/GetMetricsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMetricsResponse](src/AmazonIotCore/Models/GetMetricsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetMetricsError](src/AmazonIotCore/Errors/GetMetricsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPackageConfigurationResponse&gt; GetPackageConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified software package's configuration. Requires permission to access the GetPackageConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetPackageConfiguration();
    // TODO: Handle 'response' of type GetPackageConfigurationResponse
}
catch (ApiException<GetPackageConfigurationError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPackageConfigurationResponse](src/AmazonIotCore/Models/GetPackageConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetPackageConfigurationError](src/AmazonIotCore/Errors/GetPackageConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPositionResponse&gt; GetPosition(GetPositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the position information for a given resource. This action is no longer supported. Calls to retrieve the position information should use the GetResourcePosition API operation instead.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetPosition(new GetPositionRequest
    {
        ResourceIdentifier = "some example string",
        ResourceType = ResourceTypeAwsIoTOperationsApi.WirelessDevice,
    });
    // TODO: Handle 'response' of type GetPositionResponse
}
catch (ApiException<GetPositionError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPositionRequest](src/AmazonIotCore/Requests/Operations/GetPositionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPositionResponse](src/AmazonIotCore/Models/GetPositionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetPositionError](src/AmazonIotCore/Errors/GetPositionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPositionEstimateResponse&gt; GetPositionEstimate(GetPositionEstimateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get estimated position information as a payload in GeoJSON format. The payload measurement data is resolved using solvers that are provided by third-party vendors.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetPositionEstimate(new GetPositionEstimateRequest());
    // TODO: Handle 'response' of type GetPositionEstimateResponse
}
catch (ApiException<GetPositionEstimateError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPositionEstimateRequest](src/AmazonIotCore/Requests/Operations/GetPositionEstimateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPositionEstimateResponse](src/AmazonIotCore/Models/GetPositionEstimateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetPositionEstimateError](src/AmazonIotCore/Errors/GetPositionEstimateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetResourcePositionResponse&gt; GetResourcePosition(GetResourcePositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the position information for a given wireless device or a wireless gateway resource. The position information uses the World Geodetic System (WGS84).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetResourcePosition(new GetResourcePositionRequest
    {
        ResourceIdentifier = "some example string",
        ResourceType = ResourceTypeAwsIoTOperationsApi.WirelessDevice,
    });
    // TODO: Handle 'response' of type GetResourcePositionResponse
}
catch (ApiException<GetResourcePositionError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourcePositionRequest](src/AmazonIotCore/Requests/Operations/GetResourcePositionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetResourcePositionResponse](src/AmazonIotCore/Models/GetResourcePositionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetResourcePositionError](src/AmazonIotCore/Errors/GetResourcePositionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRetainedMessageResponse&gt; GetRetainedMessage(GetRetainedMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the details of a single retained message for the specified topic. This action returns the message payload of the retained message, which can incur messaging costs. To list only the topic names of the retained messages, call ListRetainedMessages. Requires permission to access the GetRetainedMessage action. For more information about messaging costs, see Amazon Web Services IoT Core pricing - Messaging.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetRetainedMessage(new GetRetainedMessageRequest
    {
        Topic = "some example string",
    });
    // TODO: Handle 'response' of type GetRetainedMessageResponse
}
catch (ApiException<GetRetainedMessageError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRetainedMessageRequest](src/AmazonIotCore/Requests/Operations/GetRetainedMessageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRetainedMessageResponse](src/AmazonIotCore/Models/GetRetainedMessageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetRetainedMessageError](src/AmazonIotCore/Errors/GetRetainedMessageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetServiceEndpointResponse&gt; GetServiceEndpoint(GetServiceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the account-specific endpoint for Configuration and Update Server (CUPS) protocol or LoRaWAN Network Server (LNS) connections.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetServiceEndpoint(new GetServiceEndpointRequest());
    // TODO: Handle 'response' of type GetServiceEndpointResponse
}
catch (ApiException<GetServiceEndpointError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetServiceEndpointRequest](src/AmazonIotCore/Requests/Operations/GetServiceEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetServiceEndpointResponse](src/AmazonIotCore/Models/GetServiceEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetServiceEndpointError](src/AmazonIotCore/Errors/GetServiceEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSuiteRunReportResponse&gt; GetSuiteRunReport(GetSuiteRunReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a report download link for a successful Device Advisor qualifying test suite run. Requires permission to access the GetSuiteRunReport action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetSuiteRunReport(new GetSuiteRunReportRequest
    {
        SuiteDefinitionId = "some example string",
        SuiteRunId = "some example string",
    });
    // TODO: Handle 'response' of type GetSuiteRunReportResponse
}
catch (ApiException<GetSuiteRunReportError> ex)
{
    if (ex.Error.TryGetApiIotdeviceadvisorValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotdeviceadvisorValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSuiteRunReportRequest](src/AmazonIotCore/Requests/Operations/GetSuiteRunReportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSuiteRunReportResponse](src/AmazonIotCore/Models/GetSuiteRunReportResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetSuiteRunReportError](src/AmazonIotCore/Errors/GetSuiteRunReportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetThingConnectivityDataResponse&gt; GetThingConnectivityData(GetThingConnectivityDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the live connectivity status per device. If a device has never connected to IoT Core or was disconnected for more than 1 hour before fleet indexing's thingConnectivityIndexingMode was enabled, the response will have the connected field set to false with no additional session details.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetThingConnectivityData(new GetThingConnectivityDataRequest
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type GetThingConnectivityDataResponse
}
catch (ApiException<GetThingConnectivityDataError> ex)
{
    if (ex.Error.TryGetIndexNotReadyException(out var error))
    {
        // TODO: Handle 'error' of type IndexNotReadyException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetThingConnectivityDataRequest](src/AmazonIotCore/Requests/Operations/GetThingConnectivityDataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetThingConnectivityDataResponse](src/AmazonIotCore/Models/GetThingConnectivityDataResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetThingConnectivityDataError](src/AmazonIotCore/Errors/GetThingConnectivityDataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetV2LoggingOptionsResponse&gt; GetV2LoggingOptions(GetV2LoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the fine grained logging options. Requires permission to access the GetV2LoggingOptions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetV2LoggingOptions(new GetV2LoggingOptionsRequest());
    // TODO: Handle 'response' of type GetV2LoggingOptionsResponse
}
catch (ApiException<GetV2LoggingOptionsError> ex)
{
    if (ex.Error.TryGetNotConfiguredException(out var error))
    {
        // TODO: Handle 'error' of type NotConfiguredException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV2LoggingOptionsRequest](src/AmazonIotCore/Requests/Operations/GetV2LoggingOptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetV2LoggingOptionsResponse](src/AmazonIotCore/Models/GetV2LoggingOptionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetV2LoggingOptionsError](src/AmazonIotCore/Errors/GetV2LoggingOptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWirelessDeviceStatisticsResponse&gt; GetWirelessDeviceStatistics(GetWirelessDeviceStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets operating information about a wireless device.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetWirelessDeviceStatistics(new GetWirelessDeviceStatisticsRequest
    {
        WirelessDeviceId = "some example string",
    });
    // TODO: Handle 'response' of type GetWirelessDeviceStatisticsResponse
}
catch (ApiException<GetWirelessDeviceStatisticsError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWirelessDeviceStatisticsRequest](src/AmazonIotCore/Requests/Operations/GetWirelessDeviceStatisticsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWirelessDeviceStatisticsResponse](src/AmazonIotCore/Models/GetWirelessDeviceStatisticsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetWirelessDeviceStatisticsError](src/AmazonIotCore/Errors/GetWirelessDeviceStatisticsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWirelessGatewayFirmwareInformationResponse&gt; GetWirelessGatewayFirmwareInformation(GetWirelessGatewayFirmwareInformationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the firmware version and other information about a wireless gateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetWirelessGatewayFirmwareInformation(
        new GetWirelessGatewayFirmwareInformationRequest { Id = "some example string" });
    // TODO: Handle 'response' of type GetWirelessGatewayFirmwareInformationResponse
}
catch (ApiException<GetWirelessGatewayFirmwareInformationError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWirelessGatewayFirmwareInformationRequest](src/AmazonIotCore/Requests/Operations/GetWirelessGatewayFirmwareInformationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWirelessGatewayFirmwareInformationResponse](src/AmazonIotCore/Models/GetWirelessGatewayFirmwareInformationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetWirelessGatewayFirmwareInformationError](src/AmazonIotCore/Errors/GetWirelessGatewayFirmwareInformationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWirelessGatewayStatisticsResponse&gt; GetWirelessGatewayStatistics(GetWirelessGatewayStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets operating information about a wireless gateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetWirelessGatewayStatistics(new GetWirelessGatewayStatisticsRequest
    {
        WirelessGatewayId = "some example string",
    });
    // TODO: Handle 'response' of type GetWirelessGatewayStatisticsResponse
}
catch (ApiException<GetWirelessGatewayStatisticsError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWirelessGatewayStatisticsRequest](src/AmazonIotCore/Requests/Operations/GetWirelessGatewayStatisticsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWirelessGatewayStatisticsResponse](src/AmazonIotCore/Models/GetWirelessGatewayStatisticsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetWirelessGatewayStatisticsError](src/AmazonIotCore/Errors/GetWirelessGatewayStatisticsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNamedShadowsForThingResponse&gt; ListNamedShadowsForThing(ListNamedShadowsForThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the shadows for the specified thing. Requires permission to access the ListNamedShadowsForThing action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListNamedShadowsForThing(new ListNamedShadowsForThingRequest
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type ListNamedShadowsForThingResponse
}
catch (ApiException<ListNamedShadowsForThingError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNamedShadowsForThingRequest](src/AmazonIotCore/Requests/Operations/ListNamedShadowsForThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNamedShadowsForThingResponse](src/AmazonIotCore/Models/ListNamedShadowsForThingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListNamedShadowsForThingError](src/AmazonIotCore/Errors/ListNamedShadowsForThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRetainedMessagesResponse&gt; ListRetainedMessages(ListRetainedMessagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists summary information about the retained messages stored for the account. This action returns only the topic names of the retained messages. It doesn't return any message payloads. Although this action doesn't return a message payload, it can still incur messaging costs. To get the message payload of a retained message, call GetRetainedMessage with the topic name of the retained message. Requires permission to access the ListRetainedMessages action. For more information about messaging costs, see Amazon Web Services IoT Core pricing - Messaging.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListRetainedMessages(new ListRetainedMessagesRequest());
    // TODO: Handle 'response' of type ListRetainedMessagesResponse
}
catch (ApiException<ListRetainedMessagesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRetainedMessagesRequest](src/AmazonIotCore/Requests/Operations/ListRetainedMessagesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRetainedMessagesResponse](src/AmazonIotCore/Models/ListRetainedMessagesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListRetainedMessagesError](src/AmazonIotCore/Errors/ListRetainedMessagesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSbomValidationResultsResponse&gt; ListSbomValidationResults(ListSbomValidationResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The validation results for all software bill of materials (SBOM) attached to a specific software package version. Requires permission to access the ListSbomValidationResults action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListSbomValidationResults(new ListSbomValidationResultsRequest
    {
        PackageName = "some example string",
        VersionName = "some example string",
    });
    // TODO: Handle 'response' of type ListSbomValidationResultsResponse
}
catch (ApiException<ListSbomValidationResultsError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSbomValidationResultsRequest](src/AmazonIotCore/Requests/Operations/ListSbomValidationResultsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSbomValidationResultsResponse](src/AmazonIotCore/Models/ListSbomValidationResultsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListSbomValidationResultsError](src/AmazonIotCore/Errors/ListSbomValidationResultsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSubscriptionsResponse&gt; ListSubscriptions(ListSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all subscriptions for MQTT clients with active sessions, including offline clients with persistent sessions. Requires permission to access the ListSubscriptions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListSubscriptions(new ListSubscriptionsRequest
    {
        ClientId = "some example string",
    });
    // TODO: Handle 'response' of type ListSubscriptionsResponse
}
catch (ApiException<ListSubscriptionsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSubscriptionsRequest](src/AmazonIotCore/Requests/Operations/ListSubscriptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSubscriptionsResponse](src/AmazonIotCore/Models/ListSubscriptionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListSubscriptionsError](src/AmazonIotCore/Errors/ListSubscriptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingPrincipalsV2Response&gt; ListThingPrincipalsV2(ListThingPrincipalsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the principals associated with the specified thing. A principal can be an X.509 certificate or an Amazon Cognito ID. Requires permission to access the ListThingPrincipals action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListThingPrincipalsV2(new ListThingPrincipalsV2Request
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type ListThingPrincipalsV2Response
}
catch (ApiException<ListThingPrincipalsV2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingPrincipalsV2Request](src/AmazonIotCore/Requests/Operations/ListThingPrincipalsV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingPrincipalsV2Response](src/AmazonIotCore/Models/ListThingPrincipalsV2Response.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListThingPrincipalsV2Error](src/AmazonIotCore/Errors/ListThingPrincipalsV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTunnels(ListTunnelsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all tunnels for an Amazon Web Services account. Tunnels are listed by creation time in descending order, newer tunnels will be listed before older tunnels. Requires permission to access the ListTunnels action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListTunnels(new ListTunnelsOperationRequest
    {
        XAmzTarget = XAmzTargetListTunnels.IoTSecuredTunnelingListTunnels,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTunnelsOperationRequest](src/AmazonIotCore/Requests/Operations/ListTunnelsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonIotCore/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListV2LoggingLevelsResponse&gt; ListV2LoggingLevels(ListV2LoggingLevelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists logging levels. Requires permission to access the ListV2LoggingLevels action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListV2LoggingLevels(new ListV2LoggingLevelsRequest());
    // TODO: Handle 'response' of type ListV2LoggingLevelsResponse
}
catch (ApiException<ListV2LoggingLevelsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListV2LoggingLevelsRequest](src/AmazonIotCore/Requests/Operations/ListV2LoggingLevelsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListV2LoggingLevelsResponse](src/AmazonIotCore/Models/ListV2LoggingLevelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListV2LoggingLevelsError](src/AmazonIotCore/Errors/ListV2LoggingLevelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListWirelessDeviceImportTasksResponse&gt; ListWirelessDeviceImportTasks(ListWirelessDeviceImportTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List of import tasks and summary information of onboarding status of devices in each import task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListWirelessDeviceImportTasks(new ListWirelessDeviceImportTasksRequest());
    // TODO: Handle 'response' of type ListWirelessDeviceImportTasksResponse
}
catch (ApiException<ListWirelessDeviceImportTasksError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWirelessDeviceImportTasksRequest](src/AmazonIotCore/Requests/Operations/ListWirelessDeviceImportTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListWirelessDeviceImportTasksResponse](src/AmazonIotCore/Models/ListWirelessDeviceImportTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListWirelessDeviceImportTasksError](src/AmazonIotCore/Errors/ListWirelessDeviceImportTasksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task OpenTunnel(OpenTunnelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new tunnel, and returns two client access tokens for clients to use to connect to the IoT Secure Tunneling proxy server. Requires permission to access the OpenTunnel action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.OpenTunnel(new OpenTunnelOperationRequest
    {
        XAmzTarget = XAmzTargetOpenTunnel.IoTSecuredTunnelingOpenTunnel,
    });
}
catch (ApiException<OpenTunnelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpenTunnelOperationRequest](src/AmazonIotCore/Requests/Operations/OpenTunnelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[OpenTunnelError](src/AmazonIotCore/Errors/OpenTunnelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; Publish(PublishRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Publishes an MQTT message. Requires permission to access the Publish action. For more information about MQTT messages, see MQTT Protocol in the IoT Developer Guide. For more information about messaging costs, see Amazon Web Services IoT Core pricing - Messaging.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.Publish(new PublishRequest { Topic = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<PublishError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PublishRequest](src/AmazonIotCore/Requests/Operations/PublishRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[PublishError](src/AmazonIotCore/Errors/PublishError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RotateTunnelAccessToken(RotateTunnelAccessTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revokes the current client access token (CAT) and returns new CAT for clients to use when reconnecting to secure tunneling to access the same tunnel. Requires permission to access the RotateTunnelAccessToken action. Rotating the CAT doesn't extend the tunnel duration. For example, say the tunnel duration is 12 hours and the tunnel has already been open for 4 hours. When you rotate the access tokens, the new tokens that are generated can only be used for the remaining 8 hours.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RotateTunnelAccessToken(new RotateTunnelAccessTokenOperationRequest
    {
        XAmzTarget = XAmzTargetRotateTunnelAccessToken.IoTSecuredTunnelingRotateTunnelAccessToken,
    });
}
catch (ApiException<RotateTunnelAccessTokenError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RotateTunnelAccessTokenOperationRequest](src/AmazonIotCore/Requests/Operations/RotateTunnelAccessTokenOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[RotateTunnelAccessTokenError](src/AmazonIotCore/Errors/RotateTunnelAccessTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SendDirectMessageResponse&gt; SendDirectMessage(SendDirectMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends an MQTT message directly to a specific client identified by its client ID. SendDirectMessage targets a single client ID. The receiving client does not need to subscribe to the topic, but the receiver's policy must allow iot:Receive on the specified topic. Requires permission to access the SendDirectMessage action. For more information about messaging costs, see Amazon Web Services IoT Core pricing.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SendDirectMessage(new SendDirectMessageRequest
    {
        ClientId = "some example string",
        Topic = "some example string",
    });
    // TODO: Handle 'response' of type SendDirectMessageResponse
}
catch (ApiException<SendDirectMessageError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SendDirectMessageRequest](src/AmazonIotCore/Requests/Operations/SendDirectMessageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SendDirectMessageResponse](src/AmazonIotCore/Models/SendDirectMessageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[SendDirectMessageError](src/AmazonIotCore/Errors/SendDirectMessageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; SetV2LoggingLevel(SetV2LoggingLevelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the logging level. Requires permission to access the SetV2LoggingLevel action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SetV2LoggingLevel(new SetV2LoggingLevelRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<SetV2LoggingLevelError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetV2LoggingLevelRequest](src/AmazonIotCore/Requests/Operations/SetV2LoggingLevelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[SetV2LoggingLevelError](src/AmazonIotCore/Errors/SetV2LoggingLevelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; SetV2LoggingOptions(SetV2LoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the logging options for the V2 logging service. Requires permission to access the SetV2LoggingOptions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SetV2LoggingOptions(new SetV2LoggingOptionsRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<SetV2LoggingOptionsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetV2LoggingOptionsRequest](src/AmazonIotCore/Requests/Operations/SetV2LoggingOptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[SetV2LoggingOptionsError](src/AmazonIotCore/Errors/SetV2LoggingOptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StartBulkAssociateWirelessDeviceWithMulticastGroup(StartBulkAssociateWirelessDeviceWithMulticastGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a bulk association of all qualifying wireless devices with a multicast group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartBulkAssociateWirelessDeviceWithMulticastGroup(
        new StartBulkAssociateWirelessDeviceWithMulticastGroupRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StartBulkAssociateWirelessDeviceWithMulticastGroupError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartBulkAssociateWirelessDeviceWithMulticastGroupRequest](src/AmazonIotCore/Requests/Operations/StartBulkAssociateWirelessDeviceWithMulticastGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[StartBulkAssociateWirelessDeviceWithMulticastGroupError](src/AmazonIotCore/Errors/StartBulkAssociateWirelessDeviceWithMulticastGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StartBulkDisassociateWirelessDeviceFromMulticastGroup(StartBulkDisassociateWirelessDeviceFromMulticastGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a bulk disassociatin of all qualifying wireless devices from a multicast group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartBulkDisassociateWirelessDeviceFromMulticastGroup(
        new StartBulkDisassociateWirelessDeviceFromMulticastGroupRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StartBulkDisassociateWirelessDeviceFromMulticastGroupError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartBulkDisassociateWirelessDeviceFromMulticastGroupRequest](src/AmazonIotCore/Requests/Operations/StartBulkDisassociateWirelessDeviceFromMulticastGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[StartBulkDisassociateWirelessDeviceFromMulticastGroupError](src/AmazonIotCore/Errors/StartBulkDisassociateWirelessDeviceFromMulticastGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartSingleWirelessDeviceImportTaskResponse&gt; StartSingleWirelessDeviceImportTask(StartSingleWirelessDeviceImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Start import task for a single wireless device.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartSingleWirelessDeviceImportTask(
        new StartSingleWirelessDeviceImportTaskRequest());
    // TODO: Handle 'response' of type StartSingleWirelessDeviceImportTaskResponse
}
catch (ApiException<StartSingleWirelessDeviceImportTaskError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartSingleWirelessDeviceImportTaskRequest](src/AmazonIotCore/Requests/Operations/StartSingleWirelessDeviceImportTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartSingleWirelessDeviceImportTaskResponse](src/AmazonIotCore/Models/StartSingleWirelessDeviceImportTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[StartSingleWirelessDeviceImportTaskError](src/AmazonIotCore/Errors/StartSingleWirelessDeviceImportTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StopSuiteRun(StopSuiteRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a Device Advisor test suite run that is currently running. Requires permission to access the StopSuiteRun action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StopSuiteRun(new StopSuiteRunRequest
    {
        SuiteDefinitionId = "some example string",
        SuiteRunId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StopSuiteRunError> ex)
{
    if (ex.Error.TryGetApiIotdeviceadvisorValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotdeviceadvisorValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopSuiteRunRequest](src/AmazonIotCore/Requests/Operations/StopSuiteRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[StopSuiteRunError](src/AmazonIotCore/Errors/StopSuiteRunError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TestWirelessDeviceResponse&gt; TestWirelessDevice(TestWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Simulates a provisioned device by sending an uplink data payload of Hello.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.TestWirelessDevice(new TestWirelessDeviceRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type TestWirelessDeviceResponse
}
catch (ApiException<TestWirelessDeviceError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TestWirelessDeviceRequest](src/AmazonIotCore/Requests/Operations/TestWirelessDeviceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TestWirelessDeviceResponse](src/AmazonIotCore/Models/TestWirelessDeviceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[TestWirelessDeviceError](src/AmazonIotCore/Errors/TestWirelessDeviceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateEncryptionConfiguration(UpdateEncryptionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the encryption configuration. By default, Amazon Web Services IoT Core encrypts your data at rest using Amazon Web Services owned keys. Amazon Web Services IoT Core also supports symmetric customer managed keys from Key Management Service (KMS). With customer managed keys, you create, own, and manage the KMS keys in your Amazon Web Services account. Before using this API, you must set up permissions for Amazon Web Services IoT Core to access KMS. For more information, see Data encryption at rest in the Amazon Web Services IoT Core Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateEncryptionConfiguration(new UpdateEncryptionConfigurationRequest
    {
        Body = new EncryptionConfigurationRequest
        {
            EncryptionType = EncryptionType.CustomerManagedKmsKey,
            KmsKeyArn = "arn:aws:iam:us-west-2:111122223333:role/myrole",
            KmsAccessRoleArn = "arn:aws:kms:us-west-2:111122223333:key/1234abcd-12ab-34cd-56ef-1234567890ab",
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateEncryptionConfigurationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEncryptionConfigurationRequest](src/AmazonIotCore/Requests/Operations/UpdateEncryptionConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateEncryptionConfigurationError](src/AmazonIotCore/Errors/UpdateEncryptionConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateEventConfigurationByResourceTypes(UpdateEventConfigurationByResourceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update the event configuration based on resource types.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateEventConfigurationByResourceTypes(
        new UpdateEventConfigurationByResourceTypesRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateEventConfigurationByResourceTypesError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEventConfigurationByResourceTypesRequest](src/AmazonIotCore/Requests/Operations/UpdateEventConfigurationByResourceTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateEventConfigurationByResourceTypesError](src/AmazonIotCore/Errors/UpdateEventConfigurationByResourceTypesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateMetricConfiguration(UpdateMetricConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update the summary metric configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateMetricConfiguration(new UpdateMetricConfigurationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateMetricConfigurationError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMetricConfigurationRequest](src/AmazonIotCore/Requests/Operations/UpdateMetricConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateMetricConfigurationError](src/AmazonIotCore/Errors/UpdateMetricConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdatePackageConfiguration(UpdatePackageConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the software package configuration. Requires permission to access the UpdatePackageConfiguration and iam:PassRole actions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdatePackageConfiguration(new UpdatePackageConfigurationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdatePackageConfigurationError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePackageConfigurationRequest](src/AmazonIotCore/Requests/Operations/UpdatePackageConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdatePackageConfigurationError](src/AmazonIotCore/Errors/UpdatePackageConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdatePosition(UpdatePositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update the position information of a resource. This action is no longer supported. Calls to update the position information should use the UpdateResourcePosition API operation instead.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdatePosition(new UpdatePositionRequest
    {
        ResourceIdentifier = "some example string",
        ResourceType = ResourceTypeAwsIoTOperationsApi.WirelessDevice,
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdatePositionError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePositionRequest](src/AmazonIotCore/Requests/Operations/UpdatePositionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdatePositionError](src/AmazonIotCore/Errors/UpdatePositionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateResourcePosition(UpdateResourcePositionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update the position information of a given wireless device or a wireless gateway resource. The position coordinates are based on the World Geodetic System (WGS84).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateResourcePosition(new UpdateResourcePositionRequest
    {
        ResourceIdentifier = "some example string",
        ResourceType = ResourceTypeAwsIoTOperationsApi.WirelessDevice,
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateResourcePositionError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateResourcePositionRequest](src/AmazonIotCore/Requests/Operations/UpdateResourcePositionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateResourcePositionError](src/AmazonIotCore/Errors/UpdateResourcePositionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## OtaUpdates

> Source: [OtaUpdates](src/AmazonIotCore/Api/OtaUpdates.cs)

<details>
<summary><code>Task&lt;CreateOtaUpdateResponse&gt; CreateOtaUpdate(CreateOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an IoT OTA update on a target group of things or groups. Requires permission to access the CreateOTAUpdate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OtaUpdates.CreateOtaUpdate(new CreateOtaUpdateRequest
    {
        OtaUpdateId = "some example string",
    });
    // TODO: Handle 'response' of type CreateOtaUpdateResponse
}
catch (ApiException<CreateOtaUpdateError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateOtaUpdateRequest](src/AmazonIotCore/Requests/OtaUpdates/CreateOtaUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateOtaUpdateResponse](src/AmazonIotCore/Models/CreateOtaUpdateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateOtaUpdateError](src/AmazonIotCore/Errors/CreateOtaUpdateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteOtaUpdate(DeleteOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an OTA update. Requires permission to access the DeleteOTAUpdate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OtaUpdates.DeleteOtaUpdate(new DeleteOtaUpdateRequest
    {
        OtaUpdateId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteOtaUpdateError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteOtaUpdateRequest](src/AmazonIotCore/Requests/OtaUpdates/DeleteOtaUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteOtaUpdateError](src/AmazonIotCore/Errors/DeleteOtaUpdateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetOtaUpdateResponse&gt; GetOtaUpdate(GetOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an OTA update. Requires permission to access the GetOTAUpdate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OtaUpdates.GetOtaUpdate(new GetOtaUpdateRequest
    {
        OtaUpdateId = "some example string",
    });
    // TODO: Handle 'response' of type GetOtaUpdateResponse
}
catch (ApiException<GetOtaUpdateError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOtaUpdateRequest](src/AmazonIotCore/Requests/OtaUpdates/GetOtaUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetOtaUpdateResponse](src/AmazonIotCore/Models/GetOtaUpdateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetOtaUpdateError](src/AmazonIotCore/Errors/GetOtaUpdateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListOtaUpdatesResponse&gt; ListOtaUpdates(ListOtaUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists OTA updates. Requires permission to access the ListOTAUpdates action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OtaUpdates.ListOtaUpdates(new ListOtaUpdatesRequest());
    // TODO: Handle 'response' of type ListOtaUpdatesResponse
}
catch (ApiException<ListOtaUpdatesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOtaUpdatesRequest](src/AmazonIotCore/Requests/OtaUpdates/ListOtaUpdatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListOtaUpdatesResponse](src/AmazonIotCore/Models/ListOtaUpdatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListOtaUpdatesError](src/AmazonIotCore/Errors/ListOtaUpdatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Packages

> Source: [Packages](src/AmazonIotCore/Api/Packages.cs)

<details>
<summary><code>Task&lt;CreatePackageResponse&gt; CreatePackage(CreatePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an IoT software package that can be deployed to your fleet. Requires permission to access the CreatePackage and GetIndexingConfiguration actions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.CreatePackage(new CreatePackageRequest
    {
        PackageName = "some example string",
    });
    // TODO: Handle 'response' of type CreatePackageResponse
}
catch (ApiException<CreatePackageError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePackageRequest](src/AmazonIotCore/Requests/Packages/CreatePackageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePackageResponse](src/AmazonIotCore/Models/CreatePackageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreatePackageError](src/AmazonIotCore/Errors/CreatePackageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeletePackage(DeletePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specific version from a software package. Note: All package versions must be deleted before deleting the software package. Requires permission to access the DeletePackageVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.DeletePackage(new DeletePackageRequest
    {
        PackageName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeletePackageError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePackageRequest](src/AmazonIotCore/Requests/Packages/DeletePackageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeletePackageError](src/AmazonIotCore/Errors/DeletePackageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPackageResponse&gt; GetPackage(GetPackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified software package. Requires permission to access the GetPackage action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.GetPackage(new GetPackageRequest { PackageName = "some example string" });
    // TODO: Handle 'response' of type GetPackageResponse
}
catch (ApiException<GetPackageError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPackageRequest](src/AmazonIotCore/Requests/Packages/GetPackageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPackageResponse](src/AmazonIotCore/Models/GetPackageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetPackageError](src/AmazonIotCore/Errors/GetPackageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPackagesResponse&gt; ListPackages(ListPackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the software packages associated to the account. Requires permission to access the ListPackages action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.ListPackages(new ListPackagesRequest());
    // TODO: Handle 'response' of type ListPackagesResponse
}
catch (ApiException<ListPackagesError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPackagesRequest](src/AmazonIotCore/Requests/Packages/ListPackagesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPackagesResponse](src/AmazonIotCore/Models/ListPackagesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListPackagesError](src/AmazonIotCore/Errors/ListPackagesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdatePackage(UpdatePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the supported fields for a specific software package. Requires permission to access the UpdatePackage and GetIndexingConfiguration actions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.UpdatePackage(new UpdatePackageRequest
    {
        PackageName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdatePackageError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePackageRequest](src/AmazonIotCore/Requests/Packages/UpdatePackageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdatePackageError](src/AmazonIotCore/Errors/UpdatePackageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PartnerAccounts

> Source: [PartnerAccounts](src/AmazonIotCore/Api/PartnerAccounts.cs)

<details>
<summary><code>Task&lt;AssociateAwsAccountWithPartnerAccountResponse&gt; AssociateAwsAccountWithPartnerAccount(AssociateAwsAccountWithPartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a partner account with your AWS account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PartnerAccounts.AssociateAwsAccountWithPartnerAccount(
        new AssociateAwsAccountWithPartnerAccountRequest());
    // TODO: Handle 'response' of type AssociateAwsAccountWithPartnerAccountResponse
}
catch (ApiException<AssociateAwsAccountWithPartnerAccountError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateAwsAccountWithPartnerAccountRequest](src/AmazonIotCore/Requests/PartnerAccounts/AssociateAwsAccountWithPartnerAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociateAwsAccountWithPartnerAccountResponse](src/AmazonIotCore/Models/AssociateAwsAccountWithPartnerAccountResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AssociateAwsAccountWithPartnerAccountError](src/AmazonIotCore/Errors/AssociateAwsAccountWithPartnerAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateAwsAccountFromPartnerAccount(DisassociateAwsAccountFromPartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates your AWS account from a partner account. If PartnerAccountId and PartnerType are null, disassociates your AWS account from all partner accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PartnerAccounts.DisassociateAwsAccountFromPartnerAccount(
        new DisassociateAwsAccountFromPartnerAccountRequest
        {
            PartnerAccountId = "some example string",
            PartnerType = PartnerType.Sidewalk,
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateAwsAccountFromPartnerAccountError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateAwsAccountFromPartnerAccountRequest](src/AmazonIotCore/Requests/PartnerAccounts/DisassociateAwsAccountFromPartnerAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DisassociateAwsAccountFromPartnerAccountError](src/AmazonIotCore/Errors/DisassociateAwsAccountFromPartnerAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPartnerAccountResponse&gt; GetPartnerAccount(GetPartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a partner account. If PartnerAccountId and PartnerType are null, returns all partner accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PartnerAccounts.GetPartnerAccount(new GetPartnerAccountRequest
    {
        PartnerAccountId = "some example string",
        PartnerType = PartnerType.Sidewalk,
    });
    // TODO: Handle 'response' of type GetPartnerAccountResponse
}
catch (ApiException<GetPartnerAccountError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPartnerAccountRequest](src/AmazonIotCore/Requests/PartnerAccounts/GetPartnerAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPartnerAccountResponse](src/AmazonIotCore/Models/GetPartnerAccountResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetPartnerAccountError](src/AmazonIotCore/Errors/GetPartnerAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPartnerAccountsResponse&gt; ListPartnerAccounts(ListPartnerAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the partner accounts associated with your AWS account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PartnerAccounts.ListPartnerAccounts(new ListPartnerAccountsRequest());
    // TODO: Handle 'response' of type ListPartnerAccountsResponse
}
catch (ApiException<ListPartnerAccountsError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPartnerAccountsRequest](src/AmazonIotCore/Requests/PartnerAccounts/ListPartnerAccountsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPartnerAccountsResponse](src/AmazonIotCore/Models/ListPartnerAccountsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListPartnerAccountsError](src/AmazonIotCore/Errors/ListPartnerAccountsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdatePartnerAccount(UpdatePartnerAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates properties of a partner account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PartnerAccounts.UpdatePartnerAccount(new UpdatePartnerAccountRequest
    {
        PartnerAccountId = "some example string",
        PartnerType = PartnerType.Sidewalk,
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdatePartnerAccountError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePartnerAccountRequest](src/AmazonIotCore/Requests/PartnerAccounts/UpdatePartnerAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdatePartnerAccountError](src/AmazonIotCore/Errors/UpdatePartnerAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Policies

> Source: [Policies](src/AmazonIotCore/Api/Policies.cs)

<details>
<summary><code>Task&lt;CreatePolicyResponse&gt; CreatePolicy(CreatePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an IoT policy. The created policy is the default version for the policy. This operation creates a policy version with a version identifier of 1 and sets 1 as the policy's default version. Requires permission to access the CreatePolicy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.CreatePolicy(new CreatePolicyRequest { PolicyName = "some example string" });
    // TODO: Handle 'response' of type CreatePolicyResponse
}
catch (ApiException<CreatePolicyError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePolicyRequest](src/AmazonIotCore/Requests/Policies/CreatePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePolicyResponse](src/AmazonIotCore/Models/CreatePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreatePolicyError](src/AmazonIotCore/Errors/CreatePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreatePolicyVersionResponse&gt; CreatePolicyVersion(CreatePolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new version of the specified IoT policy. To update a policy, create a new policy version. A managed policy can have up to five versions. If the policy has five versions, you must use DeletePolicyVersion to delete an existing version before you create a new one. Optionally, you can set the new version as the policy's default version. The default version is the operative version (that is, the version that is in effect for the certificates to which the policy is attached). Requires permission to access the CreatePolicyVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.CreatePolicyVersion(new CreatePolicyVersionRequest
    {
        PolicyName = "some example string",
    });
    // TODO: Handle 'response' of type CreatePolicyVersionResponse
}
catch (ApiException<CreatePolicyVersionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePolicyVersionRequest](src/AmazonIotCore/Requests/Policies/CreatePolicyVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePolicyVersionResponse](src/AmazonIotCore/Models/CreatePolicyVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreatePolicyVersionError](src/AmazonIotCore/Errors/CreatePolicyVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeletePolicy(DeletePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified policy. A policy cannot be deleted if it has non-default versions or it is attached to any certificate. To delete a policy, use the DeletePolicyVersion action to delete all non-default versions of the policy; use the DetachPolicy action to detach the policy from any certificate; and then use the DeletePolicy action to delete the policy. When a policy is deleted using DeletePolicy, its default version is deleted with it. Because of the distributed nature of Amazon Web Services, it can take up to five minutes after a policy is detached before it's ready to be deleted. Requires permission to access the DeletePolicy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.DeletePolicy(new DeletePolicyRequest { PolicyName = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeletePolicyError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePolicyRequest](src/AmazonIotCore/Requests/Policies/DeletePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeletePolicyError](src/AmazonIotCore/Errors/DeletePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeletePolicyVersion(DeletePolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified version of the specified policy. You cannot delete the default version of a policy using this action. To delete the default version of a policy, use DeletePolicy. To find out which version of a policy is marked as the default version, use ListPolicyVersions. Requires permission to access the DeletePolicyVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.DeletePolicyVersion(new DeletePolicyVersionRequest
    {
        PolicyName = "some example string",
        PolicyVersionId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeletePolicyVersionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePolicyVersionRequest](src/AmazonIotCore/Requests/Policies/DeletePolicyVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeletePolicyVersionError](src/AmazonIotCore/Errors/DeletePolicyVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPolicyResponse&gt; GetPolicy(GetPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified policy with the policy document of the default version. Requires permission to access the GetPolicy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.GetPolicy(new GetPolicyRequest { PolicyName = "some example string" });
    // TODO: Handle 'response' of type GetPolicyResponse
}
catch (ApiException<GetPolicyError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolicyRequest](src/AmazonIotCore/Requests/Policies/GetPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPolicyResponse](src/AmazonIotCore/Models/GetPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetPolicyError](src/AmazonIotCore/Errors/GetPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPolicyVersionResponse&gt; GetPolicyVersion(GetPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified policy version. Requires permission to access the GetPolicyVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.GetPolicyVersion(new GetPolicyVersionRequest
    {
        PolicyName = "some example string",
        PolicyVersionId = "some example string",
    });
    // TODO: Handle 'response' of type GetPolicyVersionResponse
}
catch (ApiException<GetPolicyVersionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolicyVersionRequest](src/AmazonIotCore/Requests/Policies/GetPolicyVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPolicyVersionResponse](src/AmazonIotCore/Models/GetPolicyVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetPolicyVersionError](src/AmazonIotCore/Errors/GetPolicyVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPoliciesResponse&gt; ListPolicies(ListPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists your policies. Requires permission to access the ListPolicies action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.ListPolicies(new ListPoliciesRequest());
    // TODO: Handle 'response' of type ListPoliciesResponse
}
catch (ApiException<ListPoliciesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPoliciesRequest](src/AmazonIotCore/Requests/Policies/ListPoliciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPoliciesResponse](src/AmazonIotCore/Models/ListPoliciesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListPoliciesError](src/AmazonIotCore/Errors/ListPoliciesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPolicyVersionsResponse&gt; ListPolicyVersions(ListPolicyVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the versions of the specified policy and identifies the default version. Requires permission to access the ListPolicyVersions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.ListPolicyVersions(new ListPolicyVersionsRequest
    {
        PolicyName = "some example string",
    });
    // TODO: Handle 'response' of type ListPolicyVersionsResponse
}
catch (ApiException<ListPolicyVersionsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPolicyVersionsRequest](src/AmazonIotCore/Requests/Policies/ListPolicyVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPolicyVersionsResponse](src/AmazonIotCore/Models/ListPolicyVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListPolicyVersionsError](src/AmazonIotCore/Errors/ListPolicyVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; SetDefaultPolicyVersion(SetDefaultPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the specified version of the specified policy as the policy's default (operative) version. This action affects all certificates to which the policy is attached. To list the principals the policy is attached to, use the ListPrincipalPolicies action. Requires permission to access the SetDefaultPolicyVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.SetDefaultPolicyVersion(new SetDefaultPolicyVersionRequest
    {
        PolicyName = "some example string",
        PolicyVersionId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<SetDefaultPolicyVersionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetDefaultPolicyVersionRequest](src/AmazonIotCore/Requests/Policies/SetDefaultPolicyVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[SetDefaultPolicyVersionError](src/AmazonIotCore/Errors/SetDefaultPolicyVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PolicyPrincipals

> Source: [PolicyPrincipals](src/AmazonIotCore/Api/PolicyPrincipals.cs)

<details>
<summary><code>Task&lt;ListPolicyPrincipalsResponse&gt; ListPolicyPrincipals(ListPolicyPrincipalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the principals associated with the specified policy. Note: This action is deprecated and works as expected for backward compatibility, but we won't add enhancements. Use ListTargetsForPolicy instead. Requires permission to access the ListPolicyPrincipals action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolicyPrincipals.ListPolicyPrincipals(new ListPolicyPrincipalsRequest
    {
        XAmznIotPolicy = "some example string",
    });
    // TODO: Handle 'response' of type ListPolicyPrincipalsResponse
}
catch (ApiException<ListPolicyPrincipalsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPolicyPrincipalsRequest](src/AmazonIotCore/Requests/PolicyPrincipals/ListPolicyPrincipalsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPolicyPrincipalsResponse](src/AmazonIotCore/Models/ListPolicyPrincipalsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListPolicyPrincipalsError](src/AmazonIotCore/Errors/ListPolicyPrincipalsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PolicyTargets

> Source: [PolicyTargets](src/AmazonIotCore/Api/PolicyTargets.cs)

<details>
<summary><code>Task&lt;ListTargetsForPolicyResponse&gt; ListTargetsForPolicy(ListTargetsForPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List targets for the specified policy. Requires permission to access the ListTargetsForPolicy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolicyTargets.ListTargetsForPolicy(new ListTargetsForPolicyRequest
    {
        PolicyName = "some example string",
    });
    // TODO: Handle 'response' of type ListTargetsForPolicyResponse
}
catch (ApiException<ListTargetsForPolicyError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTargetsForPolicyRequest](src/AmazonIotCore/Requests/PolicyTargets/ListTargetsForPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTargetsForPolicyResponse](src/AmazonIotCore/Models/ListTargetsForPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListTargetsForPolicyError](src/AmazonIotCore/Errors/ListTargetsForPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PositionConfigurations

> Source: [PositionConfigurations](src/AmazonIotCore/Api/PositionConfigurations.cs)

<details>
<summary><code>Task&lt;GetPositionConfigurationResponse&gt; GetPositionConfiguration(GetPositionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get position configuration for a given resource. This action is no longer supported. Calls to retrieve the position configuration should use the GetResourcePosition API operation instead.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PositionConfigurations.GetPositionConfiguration(new GetPositionConfigurationRequest
    {
        ResourceIdentifier = "some example string",
        ResourceType = ResourceTypeVariantUnjwsy.WirelessDevice,
    });
    // TODO: Handle 'response' of type GetPositionConfigurationResponse
}
catch (ApiException<GetPositionConfigurationError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPositionConfigurationRequest](src/AmazonIotCore/Requests/PositionConfigurations/GetPositionConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPositionConfigurationResponse](src/AmazonIotCore/Models/GetPositionConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetPositionConfigurationError](src/AmazonIotCore/Errors/GetPositionConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPositionConfigurationsResponse&gt; ListPositionConfigurations(ListPositionConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List position configurations for a given resource, such as positioning solvers. This action is no longer supported. Calls to retrieve position information should use the GetResourcePosition API operation instead.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PositionConfigurations.ListPositionConfigurations(
        new ListPositionConfigurationsRequest());
    // TODO: Handle 'response' of type ListPositionConfigurationsResponse
}
catch (ApiException<ListPositionConfigurationsError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPositionConfigurationsRequest](src/AmazonIotCore/Requests/PositionConfigurations/ListPositionConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPositionConfigurationsResponse](src/AmazonIotCore/Models/ListPositionConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListPositionConfigurationsError](src/AmazonIotCore/Errors/ListPositionConfigurationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; PutPositionConfiguration(PutPositionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Put position configuration for a given resource. This action is no longer supported. Calls to update the position configuration should use the UpdateResourcePosition API operation instead.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PositionConfigurations.PutPositionConfiguration(new PutPositionConfigurationRequest
    {
        ResourceIdentifier = "some example string",
        ResourceType = ResourceTypeVariantUnjwsy.WirelessDevice,
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<PutPositionConfigurationError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutPositionConfigurationRequest](src/AmazonIotCore/Requests/PositionConfigurations/PutPositionConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[PutPositionConfigurationError](src/AmazonIotCore/Errors/PutPositionConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PrincipalPolicies

> Source: [PrincipalPolicies](src/AmazonIotCore/Api/PrincipalPolicies.cs)

<details>
<summary><code>Task&lt;string&gt; AttachPrincipalPolicy(AttachPrincipalPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches the specified policy to the specified principal (certificate or other credential). Note: This action is deprecated and works as expected for backward compatibility, but we won't add enhancements. Use AttachPolicy instead. Requires permission to access the AttachPrincipalPolicy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PrincipalPolicies.AttachPrincipalPolicy(new AttachPrincipalPolicyRequest
    {
        PolicyName = "some example string",
        XAmznIotPrincipal = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<AttachPrincipalPolicyError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachPrincipalPolicyRequest](src/AmazonIotCore/Requests/PrincipalPolicies/AttachPrincipalPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AttachPrincipalPolicyError](src/AmazonIotCore/Errors/AttachPrincipalPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DetachPrincipalPolicy(DetachPrincipalPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified policy from the specified certificate. Note: This action is deprecated and works as expected for backward compatibility, but we won't add enhancements. Use DetachPolicy instead. Requires permission to access the DetachPrincipalPolicy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PrincipalPolicies.DetachPrincipalPolicy(new DetachPrincipalPolicyRequest
    {
        PolicyName = "some example string",
        XAmznIotPrincipal = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DetachPrincipalPolicyError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachPrincipalPolicyRequest](src/AmazonIotCore/Requests/PrincipalPolicies/DetachPrincipalPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DetachPrincipalPolicyError](src/AmazonIotCore/Errors/DetachPrincipalPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPrincipalPoliciesResponse&gt; ListPrincipalPolicies(ListPrincipalPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the policies attached to the specified principal. If you use an Cognito identity, the ID must be in AmazonCognito Identity format. Note: This action is deprecated and works as expected for backward compatibility, but we won't add enhancements. Use ListAttachedPolicies instead. Requires permission to access the ListPrincipalPolicies action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PrincipalPolicies.ListPrincipalPolicies(new ListPrincipalPoliciesRequest
    {
        XAmznIotPrincipal = "some example string",
    });
    // TODO: Handle 'response' of type ListPrincipalPoliciesResponse
}
catch (ApiException<ListPrincipalPoliciesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPrincipalPoliciesRequest](src/AmazonIotCore/Requests/PrincipalPolicies/ListPrincipalPoliciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPrincipalPoliciesResponse](src/AmazonIotCore/Models/ListPrincipalPoliciesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListPrincipalPoliciesError](src/AmazonIotCore/Errors/ListPrincipalPoliciesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Principals

> Source: [Principals](src/AmazonIotCore/Api/Principals.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AttachThingPrincipal(AttachThingPrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches the specified principal to the specified thing. A principal can be X.509 certificates, Amazon Cognito identities or federated identities. Requires permission to access the AttachThingPrincipal action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Principals.AttachThingPrincipal(new AttachThingPrincipalRequest
    {
        ThingName = "some example string",
        XAmznPrincipal = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AttachThingPrincipalError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachThingPrincipalRequest](src/AmazonIotCore/Requests/Principals/AttachThingPrincipalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AttachThingPrincipalError](src/AmazonIotCore/Errors/AttachThingPrincipalError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DetachThingPrincipal(DetachThingPrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Detaches the specified principal from the specified thing. A principal can be X.509 certificates, IAM users, groups, and roles, Amazon Cognito identities or federated identities. This call is asynchronous. It might take several seconds for the detachment to propagate. Requires permission to access the DetachThingPrincipal action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Principals.DetachThingPrincipal(new DetachThingPrincipalRequest
    {
        ThingName = "some example string",
        XAmznPrincipal = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DetachThingPrincipalError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachThingPrincipalRequest](src/AmazonIotCore/Requests/Principals/DetachThingPrincipalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DetachThingPrincipalError](src/AmazonIotCore/Errors/DetachThingPrincipalError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPrincipalThingsResponse&gt; ListPrincipalThings(ListPrincipalThingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the things associated with the specified principal. A principal can be X.509 certificates, IAM users, groups, and roles, Amazon Cognito identities or federated identities. Requires permission to access the ListPrincipalThings action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Principals.ListPrincipalThings(new ListPrincipalThingsRequest
    {
        XAmznPrincipal = "some example string",
    });
    // TODO: Handle 'response' of type ListPrincipalThingsResponse
}
catch (ApiException<ListPrincipalThingsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPrincipalThingsRequest](src/AmazonIotCore/Requests/Principals/ListPrincipalThingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPrincipalThingsResponse](src/AmazonIotCore/Models/ListPrincipalThingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListPrincipalThingsError](src/AmazonIotCore/Errors/ListPrincipalThingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPrincipalThingsV2Response&gt; ListPrincipalThingsV2(ListPrincipalThingsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the things associated with the specified principal. A principal can be an X.509 certificate or an Amazon Cognito ID. Requires permission to access the ListPrincipalThings action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Principals.ListPrincipalThingsV2(new ListPrincipalThingsV2Request
    {
        XAmznPrincipal = "some example string",
    });
    // TODO: Handle 'response' of type ListPrincipalThingsV2Response
}
catch (ApiException<ListPrincipalThingsV2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPrincipalThingsV2Request](src/AmazonIotCore/Requests/Principals/ListPrincipalThingsV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPrincipalThingsV2Response](src/AmazonIotCore/Models/ListPrincipalThingsV2Response.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListPrincipalThingsV2Error](src/AmazonIotCore/Errors/ListPrincipalThingsV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingPrincipalsResponse&gt; ListThingPrincipals(ListThingPrincipalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the principals associated with the specified thing. A principal can be X.509 certificates, IAM users, groups, and roles, Amazon Cognito identities or federated identities. Requires permission to access the ListThingPrincipals action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Principals.ListThingPrincipals(new ListThingPrincipalsRequest
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type ListThingPrincipalsResponse
}
catch (ApiException<ListThingPrincipalsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingPrincipalsRequest](src/AmazonIotCore/Requests/Principals/ListThingPrincipalsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingPrincipalsResponse](src/AmazonIotCore/Models/ListThingPrincipalsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListThingPrincipalsError](src/AmazonIotCore/Errors/ListThingPrincipalsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ProvisioningTemplates

> Source: [ProvisioningTemplates](src/AmazonIotCore/Api/ProvisioningTemplates.cs)

<details>
<summary><code>Task&lt;CreateProvisioningClaimResponse&gt; CreateProvisioningClaim(CreateProvisioningClaimRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a provisioning claim. Requires permission to access the CreateProvisioningClaim action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.CreateProvisioningClaim(new CreateProvisioningClaimRequest
    {
        TemplateName = "some example string",
    });
    // TODO: Handle 'response' of type CreateProvisioningClaimResponse
}
catch (ApiException<CreateProvisioningClaimError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProvisioningClaimRequest](src/AmazonIotCore/Requests/ProvisioningTemplates/CreateProvisioningClaimRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateProvisioningClaimResponse](src/AmazonIotCore/Models/CreateProvisioningClaimResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateProvisioningClaimError](src/AmazonIotCore/Errors/CreateProvisioningClaimError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateProvisioningTemplateResponse&gt; CreateProvisioningTemplate(CreateProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a provisioning template. Requires permission to access the CreateProvisioningTemplate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.CreateProvisioningTemplate(
        new CreateProvisioningTemplateRequest());
    // TODO: Handle 'response' of type CreateProvisioningTemplateResponse
}
catch (ApiException<CreateProvisioningTemplateError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProvisioningTemplateRequest](src/AmazonIotCore/Requests/ProvisioningTemplates/CreateProvisioningTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateProvisioningTemplateResponse](src/AmazonIotCore/Models/CreateProvisioningTemplateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateProvisioningTemplateError](src/AmazonIotCore/Errors/CreateProvisioningTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateProvisioningTemplateVersionResponse&gt; CreateProvisioningTemplateVersion(CreateProvisioningTemplateVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new version of a provisioning template. Requires permission to access the CreateProvisioningTemplateVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.CreateProvisioningTemplateVersion(
        new CreateProvisioningTemplateVersionRequest { TemplateName = "some example string" });
    // TODO: Handle 'response' of type CreateProvisioningTemplateVersionResponse
}
catch (ApiException<CreateProvisioningTemplateVersionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProvisioningTemplateVersionRequest](src/AmazonIotCore/Requests/ProvisioningTemplates/CreateProvisioningTemplateVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateProvisioningTemplateVersionResponse](src/AmazonIotCore/Models/CreateProvisioningTemplateVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateProvisioningTemplateVersionError](src/AmazonIotCore/Errors/CreateProvisioningTemplateVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteProvisioningTemplate(DeleteProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a provisioning template. Requires permission to access the DeleteProvisioningTemplate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.DeleteProvisioningTemplate(new DeleteProvisioningTemplateRequest
    {
        TemplateName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteProvisioningTemplateError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteProvisioningTemplateRequest](src/AmazonIotCore/Requests/ProvisioningTemplates/DeleteProvisioningTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteProvisioningTemplateError](src/AmazonIotCore/Errors/DeleteProvisioningTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteProvisioningTemplateVersion(DeleteProvisioningTemplateVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a provisioning template version. Requires permission to access the DeleteProvisioningTemplateVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.DeleteProvisioningTemplateVersion(
        new DeleteProvisioningTemplateVersionRequest { TemplateName = "some example string", VersionId = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteProvisioningTemplateVersionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteProvisioningTemplateVersionRequest](src/AmazonIotCore/Requests/ProvisioningTemplates/DeleteProvisioningTemplateVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteProvisioningTemplateVersionError](src/AmazonIotCore/Errors/DeleteProvisioningTemplateVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeProvisioningTemplateResponse&gt; DescribeProvisioningTemplate(DescribeProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a provisioning template. Requires permission to access the DescribeProvisioningTemplate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.DescribeProvisioningTemplate(
        new DescribeProvisioningTemplateRequest { TemplateName = "some example string" });
    // TODO: Handle 'response' of type DescribeProvisioningTemplateResponse
}
catch (ApiException<DescribeProvisioningTemplateError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeProvisioningTemplateRequest](src/AmazonIotCore/Requests/ProvisioningTemplates/DescribeProvisioningTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeProvisioningTemplateResponse](src/AmazonIotCore/Models/DescribeProvisioningTemplateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeProvisioningTemplateError](src/AmazonIotCore/Errors/DescribeProvisioningTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeProvisioningTemplateVersionResponse&gt; DescribeProvisioningTemplateVersion(DescribeProvisioningTemplateVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a provisioning template version. Requires permission to access the DescribeProvisioningTemplateVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.DescribeProvisioningTemplateVersion(
        new DescribeProvisioningTemplateVersionRequest { TemplateName = "some example string", VersionId = 1 });
    // TODO: Handle 'response' of type DescribeProvisioningTemplateVersionResponse
}
catch (ApiException<DescribeProvisioningTemplateVersionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeProvisioningTemplateVersionRequest](src/AmazonIotCore/Requests/ProvisioningTemplates/DescribeProvisioningTemplateVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeProvisioningTemplateVersionResponse](src/AmazonIotCore/Models/DescribeProvisioningTemplateVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeProvisioningTemplateVersionError](src/AmazonIotCore/Errors/DescribeProvisioningTemplateVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProvisioningTemplateVersionsResponse&gt; ListProvisioningTemplateVersions(ListProvisioningTemplateVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A list of provisioning template versions. Requires permission to access the ListProvisioningTemplateVersions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.ListProvisioningTemplateVersions(
        new ListProvisioningTemplateVersionsRequest { TemplateName = "some example string" });
    // TODO: Handle 'response' of type ListProvisioningTemplateVersionsResponse
}
catch (ApiException<ListProvisioningTemplateVersionsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProvisioningTemplateVersionsRequest](src/AmazonIotCore/Requests/ProvisioningTemplates/ListProvisioningTemplateVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProvisioningTemplateVersionsResponse](src/AmazonIotCore/Models/ListProvisioningTemplateVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListProvisioningTemplateVersionsError](src/AmazonIotCore/Errors/ListProvisioningTemplateVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProvisioningTemplatesResponse&gt; ListProvisioningTemplates(ListProvisioningTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the provisioning templates in your Amazon Web Services account. Requires permission to access the ListProvisioningTemplates action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.ListProvisioningTemplates(new ListProvisioningTemplatesRequest());
    // TODO: Handle 'response' of type ListProvisioningTemplatesResponse
}
catch (ApiException<ListProvisioningTemplatesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProvisioningTemplatesRequest](src/AmazonIotCore/Requests/ProvisioningTemplates/ListProvisioningTemplatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProvisioningTemplatesResponse](src/AmazonIotCore/Models/ListProvisioningTemplatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListProvisioningTemplatesError](src/AmazonIotCore/Errors/ListProvisioningTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateProvisioningTemplate(UpdateProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a provisioning template. Requires permission to access the UpdateProvisioningTemplate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.UpdateProvisioningTemplate(new UpdateProvisioningTemplateRequest
    {
        TemplateName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateProvisioningTemplateError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProvisioningTemplateRequest](src/AmazonIotCore/Requests/ProvisioningTemplates/UpdateProvisioningTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateProvisioningTemplateError](src/AmazonIotCore/Errors/UpdateProvisioningTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Registrationcode

> Source: [Registrationcode](src/AmazonIotCore/Api/Registrationcode.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteRegistrationCode(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a CA certificate registration code. Requires permission to access the DeleteRegistrationCode action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Registrationcode.DeleteRegistrationCode();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteRegistrationCodeError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteRegistrationCodeError](src/AmazonIotCore/Errors/DeleteRegistrationCodeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRegistrationCodeResponse&gt; GetRegistrationCode(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a registration code used to register a CA certificate with IoT. IoT will create a registration code as part of this API call if the registration code doesn't exist or has been deleted. If you already have a registration code, this API call will return the same registration code. Requires permission to access the GetRegistrationCode action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Registrationcode.GetRegistrationCode();
    // TODO: Handle 'response' of type GetRegistrationCodeResponse
}
catch (ApiException<GetRegistrationCodeError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRegistrationCodeResponse](src/AmazonIotCore/Models/GetRegistrationCodeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetRegistrationCodeError](src/AmazonIotCore/Errors/GetRegistrationCodeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RejectCertificateTransfer

> Source: [RejectCertificateTransfer](src/AmazonIotCore/Api/RejectCertificateTransfer.cs)

<details>
<summary><code>Task&lt;string&gt; RejectCertificateTransferInvoke(RejectCertificateTransferOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Rejects a pending certificate transfer. After IoT rejects a certificate transfer, the certificate status changes from PENDING_TRANSFER to INACTIVE. To check for pending certificate transfers, call ListCertificates to enumerate your certificates. This operation can only be called by the transfer destination. After it is called, the certificate will be returned to the source's account in the INACTIVE state. Requires permission to access the RejectCertificateTransfer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RejectCertificateTransfer.RejectCertificateTransferInvoke(
        new RejectCertificateTransferOperationRequest { CertificateId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<RejectCertificateTransferError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RejectCertificateTransferOperationRequest](src/AmazonIotCore/Requests/RejectCertificateTransfer/RejectCertificateTransferOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[RejectCertificateTransferError](src/AmazonIotCore/Errors/RejectCertificateTransferError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RoleAliases

> Source: [RoleAliases](src/AmazonIotCore/Api/RoleAliases.cs)

<details>
<summary><code>Task&lt;CreateRoleAliasResponse&gt; CreateRoleAlias(CreateRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a role alias. Requires permission to access the CreateRoleAlias action. The value of credentialDurationSeconds must be less than or equal to the maximum session duration of the IAM role that the role alias references. For more information, see Modifying a role maximum session duration (Amazon Web Services API) from the Amazon Web Services Identity and Access Management User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RoleAliases.CreateRoleAlias(new CreateRoleAliasRequest
    {
        RoleAlias = "some example string",
    });
    // TODO: Handle 'response' of type CreateRoleAliasResponse
}
catch (ApiException<CreateRoleAliasError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRoleAliasRequest](src/AmazonIotCore/Requests/RoleAliases/CreateRoleAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRoleAliasResponse](src/AmazonIotCore/Models/CreateRoleAliasResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateRoleAliasError](src/AmazonIotCore/Errors/CreateRoleAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteRoleAlias(DeleteRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a role alias Requires permission to access the DeleteRoleAlias action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RoleAliases.DeleteRoleAlias(new DeleteRoleAliasRequest
    {
        RoleAlias = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteRoleAliasError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRoleAliasRequest](src/AmazonIotCore/Requests/RoleAliases/DeleteRoleAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteRoleAliasError](src/AmazonIotCore/Errors/DeleteRoleAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeRoleAliasResponse&gt; DescribeRoleAlias(DescribeRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a role alias. Requires permission to access the DescribeRoleAlias action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RoleAliases.DescribeRoleAlias(new DescribeRoleAliasRequest
    {
        RoleAlias = "some example string",
    });
    // TODO: Handle 'response' of type DescribeRoleAliasResponse
}
catch (ApiException<DescribeRoleAliasError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeRoleAliasRequest](src/AmazonIotCore/Requests/RoleAliases/DescribeRoleAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeRoleAliasResponse](src/AmazonIotCore/Models/DescribeRoleAliasResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeRoleAliasError](src/AmazonIotCore/Errors/DescribeRoleAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRoleAliasesResponse&gt; ListRoleAliases(ListRoleAliasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the role aliases registered in your account. Requires permission to access the ListRoleAliases action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RoleAliases.ListRoleAliases(new ListRoleAliasesRequest());
    // TODO: Handle 'response' of type ListRoleAliasesResponse
}
catch (ApiException<ListRoleAliasesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRoleAliasesRequest](src/AmazonIotCore/Requests/RoleAliases/ListRoleAliasesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRoleAliasesResponse](src/AmazonIotCore/Models/ListRoleAliasesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListRoleAliasesError](src/AmazonIotCore/Errors/ListRoleAliasesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateRoleAliasResponse&gt; UpdateRoleAlias(UpdateRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a role alias. Requires permission to access the UpdateRoleAlias action. The value of credentialDurationSeconds must be less than or equal to the maximum session duration of the IAM role that the role alias references. For more information, see Modifying a role maximum session duration (Amazon Web Services API) from the Amazon Web Services Identity and Access Management User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RoleAliases.UpdateRoleAlias(new UpdateRoleAliasRequest
    {
        RoleAlias = "some example string",
    });
    // TODO: Handle 'response' of type UpdateRoleAliasResponse
}
catch (ApiException<UpdateRoleAliasError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRoleAliasRequest](src/AmazonIotCore/Requests/RoleAliases/UpdateRoleAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateRoleAliasResponse](src/AmazonIotCore/Models/UpdateRoleAliasResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateRoleAliasError](src/AmazonIotCore/Errors/UpdateRoleAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Rules

> Source: [Rules](src/AmazonIotCore/Api/Rules.cs)

<details>
<summary><code>Task&lt;string&gt; CreateTopicRule(CreateTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a rule. Creating rules is an administrator-level action. Any user who has permission to create rules will be able to access data processed by the rule. Requires permission to access the CreateTopicRule action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rules.CreateTopicRule(new CreateTopicRuleRequest { RuleName = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<CreateTopicRuleError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTopicRuleRequest](src/AmazonIotCore/Requests/Rules/CreateTopicRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateTopicRuleError](src/AmazonIotCore/Errors/CreateTopicRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteTopicRule(DeleteTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the rule. Requires permission to access the DeleteTopicRule action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rules.DeleteTopicRule(new DeleteTopicRuleRequest { RuleName = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteTopicRuleError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTopicRuleRequest](src/AmazonIotCore/Requests/Rules/DeleteTopicRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteTopicRuleError](src/AmazonIotCore/Errors/DeleteTopicRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DisableTopicRule(DisableTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables the rule. Requires permission to access the DisableTopicRule action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rules.DisableTopicRule(new DisableTopicRuleRequest
    {
        RuleName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DisableTopicRuleError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableTopicRuleRequest](src/AmazonIotCore/Requests/Rules/DisableTopicRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DisableTopicRuleError](src/AmazonIotCore/Errors/DisableTopicRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; EnableTopicRule(EnableTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables the rule. Requires permission to access the EnableTopicRule action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rules.EnableTopicRule(new EnableTopicRuleRequest { RuleName = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<EnableTopicRuleError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableTopicRuleRequest](src/AmazonIotCore/Requests/Rules/EnableTopicRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[EnableTopicRuleError](src/AmazonIotCore/Errors/EnableTopicRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTopicRuleResponse&gt; GetTopicRule(GetTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the rule. Requires permission to access the GetTopicRule action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rules.GetTopicRule(new GetTopicRuleRequest { RuleName = "some example string" });
    // TODO: Handle 'response' of type GetTopicRuleResponse
}
catch (ApiException<GetTopicRuleError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTopicRuleRequest](src/AmazonIotCore/Requests/Rules/GetTopicRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTopicRuleResponse](src/AmazonIotCore/Models/GetTopicRuleResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetTopicRuleError](src/AmazonIotCore/Errors/GetTopicRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTopicRulesResponse&gt; ListTopicRules(ListTopicRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the rules for the specific topic. Requires permission to access the ListTopicRules action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rules.ListTopicRules(new ListTopicRulesRequest());
    // TODO: Handle 'response' of type ListTopicRulesResponse
}
catch (ApiException<ListTopicRulesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTopicRulesRequest](src/AmazonIotCore/Requests/Rules/ListTopicRulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTopicRulesResponse](src/AmazonIotCore/Models/ListTopicRulesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListTopicRulesError](src/AmazonIotCore/Errors/ListTopicRulesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; ReplaceTopicRule(ReplaceTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Replaces the rule. You must specify all parameters for the new rule. Creating rules is an administrator-level action. Any user who has permission to create rules will be able to access data processed by the rule. Requires permission to access the ReplaceTopicRule action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rules.ReplaceTopicRule(new ReplaceTopicRuleRequest
    {
        RuleName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<ReplaceTopicRuleError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ReplaceTopicRuleRequest](src/AmazonIotCore/Requests/Rules/ReplaceTopicRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ReplaceTopicRuleError](src/AmazonIotCore/Errors/ReplaceTopicRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SecurityProfileBehaviors

> Source: [SecurityProfileBehaviors](src/AmazonIotCore/Api/SecurityProfileBehaviors.cs)

<details>
<summary><code>Task&lt;ValidateSecurityProfileBehaviorsResponse&gt; ValidateSecurityProfileBehaviors(ValidateSecurityProfileBehaviorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Validates a Device Defender security profile behaviors specification. Requires permission to access the ValidateSecurityProfileBehaviors action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfileBehaviors.ValidateSecurityProfileBehaviors(
        new ValidateSecurityProfileBehaviorsRequest());
    // TODO: Handle 'response' of type ValidateSecurityProfileBehaviorsResponse
}
catch (ApiException<ValidateSecurityProfileBehaviorsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ValidateSecurityProfileBehaviorsRequest](src/AmazonIotCore/Requests/SecurityProfileBehaviors/ValidateSecurityProfileBehaviorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ValidateSecurityProfileBehaviorsResponse](src/AmazonIotCore/Models/ValidateSecurityProfileBehaviorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ValidateSecurityProfileBehaviorsError](src/AmazonIotCore/Errors/ValidateSecurityProfileBehaviorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SecurityProfiles

> Source: [SecurityProfiles](src/AmazonIotCore/Api/SecurityProfiles.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AttachSecurityProfile(AttachSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Associates a Device Defender security profile with a thing group or this account. Each thing group or account can have up to five security profiles associated with it. Requires permission to access the AttachSecurityProfile action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfiles.AttachSecurityProfile(new AttachSecurityProfileRequest
    {
        SecurityProfileName = "some example string",
        SecurityProfileTargetArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AttachSecurityProfileError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachSecurityProfileRequest](src/AmazonIotCore/Requests/SecurityProfiles/AttachSecurityProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AttachSecurityProfileError](src/AmazonIotCore/Errors/AttachSecurityProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateSecurityProfileResponse&gt; CreateSecurityProfile(CreateSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Creates a Device Defender security profile. Requires permission to access the CreateSecurityProfile action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfiles.CreateSecurityProfile(new CreateSecurityProfileRequest
    {
        SecurityProfileName = "some example string",
    });
    // TODO: Handle 'response' of type CreateSecurityProfileResponse
}
catch (ApiException<CreateSecurityProfileError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSecurityProfileRequest](src/AmazonIotCore/Requests/SecurityProfiles/CreateSecurityProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSecurityProfileResponse](src/AmazonIotCore/Models/CreateSecurityProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateSecurityProfileError](src/AmazonIotCore/Errors/CreateSecurityProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteSecurityProfile(DeleteSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Deletes a Device Defender security profile. Requires permission to access the DeleteSecurityProfile action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfiles.DeleteSecurityProfile(new DeleteSecurityProfileRequest
    {
        SecurityProfileName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteSecurityProfileError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSecurityProfileRequest](src/AmazonIotCore/Requests/SecurityProfiles/DeleteSecurityProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteSecurityProfileError](src/AmazonIotCore/Errors/DeleteSecurityProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeSecurityProfileResponse&gt; DescribeSecurityProfile(DescribeSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Gets information about a Device Defender security profile. Requires permission to access the DescribeSecurityProfile action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfiles.DescribeSecurityProfile(new DescribeSecurityProfileRequest
    {
        SecurityProfileName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeSecurityProfileResponse
}
catch (ApiException<DescribeSecurityProfileError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeSecurityProfileRequest](src/AmazonIotCore/Requests/SecurityProfiles/DescribeSecurityProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeSecurityProfileResponse](src/AmazonIotCore/Models/DescribeSecurityProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeSecurityProfileError](src/AmazonIotCore/Errors/DescribeSecurityProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DetachSecurityProfile(DetachSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Disassociates a Device Defender security profile from a thing group or from this account. Requires permission to access the DetachSecurityProfile action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfiles.DetachSecurityProfile(new DetachSecurityProfileRequest
    {
        SecurityProfileName = "some example string",
        SecurityProfileTargetArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DetachSecurityProfileError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachSecurityProfileRequest](src/AmazonIotCore/Requests/SecurityProfiles/DetachSecurityProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DetachSecurityProfileError](src/AmazonIotCore/Errors/DetachSecurityProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSecurityProfilesResponse&gt; ListSecurityProfiles(ListSecurityProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Lists the Device Defender security profiles you've created. You can filter security profiles by dimension or custom metric. Requires permission to access the ListSecurityProfiles action. dimensionName and metricName cannot be used in the same request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfiles.ListSecurityProfiles(new ListSecurityProfilesRequest());
    // TODO: Handle 'response' of type ListSecurityProfilesResponse
}
catch (ApiException<ListSecurityProfilesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSecurityProfilesRequest](src/AmazonIotCore/Requests/SecurityProfiles/ListSecurityProfilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSecurityProfilesResponse](src/AmazonIotCore/Models/ListSecurityProfilesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListSecurityProfilesError](src/AmazonIotCore/Errors/ListSecurityProfilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTargetsForSecurityProfileResponse&gt; ListTargetsForSecurityProfile(ListTargetsForSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Lists the targets (thing groups) associated with a given Device Defender security profile. Requires permission to access the ListTargetsForSecurityProfile action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfiles.ListTargetsForSecurityProfile(new ListTargetsForSecurityProfileRequest
    {
        SecurityProfileName = "some example string",
    });
    // TODO: Handle 'response' of type ListTargetsForSecurityProfileResponse
}
catch (ApiException<ListTargetsForSecurityProfileError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTargetsForSecurityProfileRequest](src/AmazonIotCore/Requests/SecurityProfiles/ListTargetsForSecurityProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTargetsForSecurityProfileResponse](src/AmazonIotCore/Models/ListTargetsForSecurityProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListTargetsForSecurityProfileError](src/AmazonIotCore/Errors/ListTargetsForSecurityProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateSecurityProfileResponse&gt; UpdateSecurityProfile(UpdateSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Updates a Device Defender security profile. Requires permission to access the UpdateSecurityProfile action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfiles.UpdateSecurityProfile(new UpdateSecurityProfileRequest
    {
        SecurityProfileName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateSecurityProfileResponse
}
catch (ApiException<UpdateSecurityProfileError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSecurityProfileRequest](src/AmazonIotCore/Requests/SecurityProfiles/UpdateSecurityProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateSecurityProfileResponse](src/AmazonIotCore/Models/UpdateSecurityProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateSecurityProfileError](src/AmazonIotCore/Errors/UpdateSecurityProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SecurityProfilesForTarget

> Source: [SecurityProfilesForTarget](src/AmazonIotCore/Api/SecurityProfilesForTarget.cs)

<details>
<summary><code>Task&lt;ListSecurityProfilesForTargetResponse&gt; ListSecurityProfilesForTarget(ListSecurityProfilesForTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Lists the Device Defender security profiles attached to a target (thing group). Requires permission to access the ListSecurityProfilesForTarget action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfilesForTarget.ListSecurityProfilesForTarget(
        new ListSecurityProfilesForTargetRequest { SecurityProfileTargetArn = "some example string" });
    // TODO: Handle 'response' of type ListSecurityProfilesForTargetResponse
}
catch (ApiException<ListSecurityProfilesForTargetError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSecurityProfilesForTargetRequest](src/AmazonIotCore/Requests/SecurityProfilesForTarget/ListSecurityProfilesForTargetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSecurityProfilesForTargetResponse](src/AmazonIotCore/Models/ListSecurityProfilesForTargetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListSecurityProfilesForTargetError](src/AmazonIotCore/Errors/ListSecurityProfilesForTargetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ServiceProfiles

> Source: [ServiceProfiles](src/AmazonIotCore/Api/ServiceProfiles.cs)

<details>
<summary><code>Task&lt;CreateServiceProfileResponse&gt; CreateServiceProfile(CreateServiceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new service profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ServiceProfiles.CreateServiceProfile(new CreateServiceProfileRequest());
    // TODO: Handle 'response' of type CreateServiceProfileResponse
}
catch (ApiException<CreateServiceProfileError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateServiceProfileRequest](src/AmazonIotCore/Requests/ServiceProfiles/CreateServiceProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateServiceProfileResponse](src/AmazonIotCore/Models/CreateServiceProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateServiceProfileError](src/AmazonIotCore/Errors/CreateServiceProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteServiceProfile(DeleteServiceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a service profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ServiceProfiles.DeleteServiceProfile(new DeleteServiceProfileRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteServiceProfileError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteServiceProfileRequest](src/AmazonIotCore/Requests/ServiceProfiles/DeleteServiceProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteServiceProfileError](src/AmazonIotCore/Errors/DeleteServiceProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetServiceProfileResponse&gt; GetServiceProfile(GetServiceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a service profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ServiceProfiles.GetServiceProfile(new GetServiceProfileRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type GetServiceProfileResponse
}
catch (ApiException<GetServiceProfileError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetServiceProfileRequest](src/AmazonIotCore/Requests/ServiceProfiles/GetServiceProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetServiceProfileResponse](src/AmazonIotCore/Models/GetServiceProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetServiceProfileError](src/AmazonIotCore/Errors/GetServiceProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListServiceProfilesResponse&gt; ListServiceProfiles(ListServiceProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the service profiles registered to your AWS account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ServiceProfiles.ListServiceProfiles(new ListServiceProfilesRequest());
    // TODO: Handle 'response' of type ListServiceProfilesResponse
}
catch (ApiException<ListServiceProfilesError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListServiceProfilesRequest](src/AmazonIotCore/Requests/ServiceProfiles/ListServiceProfilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListServiceProfilesResponse](src/AmazonIotCore/Models/ListServiceProfilesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListServiceProfilesError](src/AmazonIotCore/Errors/ListServiceProfilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Session

> Source: [Session](src/AmazonIotCore/Api/Session.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CancelMulticastGroupSession(CancelMulticastGroupSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels an existing multicast group session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Session.CancelMulticastGroupSession(new CancelMulticastGroupSessionRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CancelMulticastGroupSessionError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelMulticastGroupSessionRequest](src/AmazonIotCore/Requests/Session/CancelMulticastGroupSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CancelMulticastGroupSessionError](src/AmazonIotCore/Errors/CancelMulticastGroupSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMulticastGroupSessionResponse&gt; GetMulticastGroupSession(GetMulticastGroupSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a multicast group session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Session.GetMulticastGroupSession(new GetMulticastGroupSessionRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type GetMulticastGroupSessionResponse
}
catch (ApiException<GetMulticastGroupSessionError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMulticastGroupSessionRequest](src/AmazonIotCore/Requests/Session/GetMulticastGroupSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMulticastGroupSessionResponse](src/AmazonIotCore/Models/GetMulticastGroupSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetMulticastGroupSessionError](src/AmazonIotCore/Errors/GetMulticastGroupSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StartMulticastGroupSession(StartMulticastGroupSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a multicast group session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Session.StartMulticastGroupSession(new StartMulticastGroupSessionRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StartMulticastGroupSessionError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMulticastGroupSessionRequest](src/AmazonIotCore/Requests/Session/StartMulticastGroupSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[StartMulticastGroupSessionError](src/AmazonIotCore/Errors/StartMulticastGroupSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Shadows

> Source: [Shadows](src/AmazonIotCore/Api/Shadows.cs)

<details>
<summary><code>Task&lt;DeleteThingShadowResponse&gt; DeleteThingShadow(DeleteThingShadowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the shadow for the specified thing. Requires permission to access the DeleteThingShadow action. For more information, see DeleteThingShadow in the IoT Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Shadows.DeleteThingShadow(new DeleteThingShadowRequest
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteThingShadowResponse
}
catch (ApiException<DeleteThingShadowError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteThingShadowRequest](src/AmazonIotCore/Requests/Shadows/DeleteThingShadowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteThingShadowResponse](src/AmazonIotCore/Models/DeleteThingShadowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteThingShadowError](src/AmazonIotCore/Errors/DeleteThingShadowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetThingShadowResponse&gt; GetThingShadow(GetThingShadowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the shadow for the specified thing. Requires permission to access the GetThingShadow action. For more information, see GetThingShadow in the IoT Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Shadows.GetThingShadow(new GetThingShadowRequest { ThingName = "some example string" });
    // TODO: Handle 'response' of type GetThingShadowResponse
}
catch (ApiException<GetThingShadowError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetThingShadowRequest](src/AmazonIotCore/Requests/Shadows/GetThingShadowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetThingShadowResponse](src/AmazonIotCore/Models/GetThingShadowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetThingShadowError](src/AmazonIotCore/Errors/GetThingShadowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateThingShadowResponse&gt; UpdateThingShadow(UpdateThingShadowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the shadow for the specified thing. Requires permission to access the UpdateThingShadow action. For more information, see UpdateThingShadow in the IoT Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Shadows.UpdateThingShadow(new UpdateThingShadowRequest
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateThingShadowResponse
}
catch (ApiException<UpdateThingShadowError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateThingShadowRequest](src/AmazonIotCore/Requests/Shadows/UpdateThingShadowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateThingShadowResponse](src/AmazonIotCore/Models/UpdateThingShadowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateThingShadowError](src/AmazonIotCore/Errors/UpdateThingShadowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Streams

> Source: [Streams](src/AmazonIotCore/Api/Streams.cs)

<details>
<summary><code>Task&lt;CreateStreamResponse&gt; CreateStream(CreateStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a stream for delivering one or more large files in chunks over MQTT. A stream transports data bytes in chunks or blocks packaged as MQTT messages from a source like S3. You can have one or more files associated with a stream. Requires permission to access the CreateStream action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streams.CreateStream(new CreateStreamRequest { StreamId = "some example string" });
    // TODO: Handle 'response' of type CreateStreamResponse
}
catch (ApiException<CreateStreamError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStreamRequest](src/AmazonIotCore/Requests/Streams/CreateStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateStreamResponse](src/AmazonIotCore/Models/CreateStreamResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateStreamError](src/AmazonIotCore/Errors/CreateStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteStream(DeleteStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a stream. Requires permission to access the DeleteStream action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streams.DeleteStream(new DeleteStreamRequest { StreamId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteStreamError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteStreamRequest](src/AmazonIotCore/Requests/Streams/DeleteStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteStreamError](src/AmazonIotCore/Errors/DeleteStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeStreamResponse&gt; DescribeStream(DescribeStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a stream. Requires permission to access the DescribeStream action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streams.DescribeStream(new DescribeStreamRequest { StreamId = "some example string" });
    // TODO: Handle 'response' of type DescribeStreamResponse
}
catch (ApiException<DescribeStreamError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeStreamRequest](src/AmazonIotCore/Requests/Streams/DescribeStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeStreamResponse](src/AmazonIotCore/Models/DescribeStreamResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeStreamError](src/AmazonIotCore/Errors/DescribeStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListStreamsResponse&gt; ListStreams(ListStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of the streams in your Amazon Web Services account. Requires permission to access the ListStreams action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streams.ListStreams(new ListStreamsRequest());
    // TODO: Handle 'response' of type ListStreamsResponse
}
catch (ApiException<ListStreamsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStreamsRequest](src/AmazonIotCore/Requests/Streams/ListStreamsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListStreamsResponse](src/AmazonIotCore/Models/ListStreamsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListStreamsError](src/AmazonIotCore/Errors/ListStreamsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateStreamResponse&gt; UpdateStream(UpdateStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing stream. The stream version will be incremented by one. Requires permission to access the UpdateStream action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streams.UpdateStream(new UpdateStreamRequest { StreamId = "some example string" });
    // TODO: Handle 'response' of type UpdateStreamResponse
}
catch (ApiException<UpdateStreamError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateStreamRequest](src/AmazonIotCore/Requests/Streams/UpdateStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateStreamResponse](src/AmazonIotCore/Models/UpdateStreamResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateStreamError](src/AmazonIotCore/Errors/UpdateStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Suitedefinitions

> Source: [Suitedefinitions](src/AmazonIotCore/Api/Suitedefinitions.cs)

<details>
<summary><code>Task&lt;CreateSuiteDefinitionResponse&gt; CreateSuiteDefinition(CreateSuiteDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a Device Advisor test suite. Requires permission to access the CreateSuiteDefinition action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Suitedefinitions.CreateSuiteDefinition(new CreateSuiteDefinitionRequest());
    // TODO: Handle 'response' of type CreateSuiteDefinitionResponse
}
catch (ApiException<CreateSuiteDefinitionError> ex)
{
    if (ex.Error.TryGetApiIotdeviceadvisorValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotdeviceadvisorValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSuiteDefinitionRequest](src/AmazonIotCore/Requests/Suitedefinitions/CreateSuiteDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSuiteDefinitionResponse](src/AmazonIotCore/Models/CreateSuiteDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateSuiteDefinitionError](src/AmazonIotCore/Errors/CreateSuiteDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteSuiteDefinition(DeleteSuiteDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a Device Advisor test suite. Requires permission to access the DeleteSuiteDefinition action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Suitedefinitions.DeleteSuiteDefinition(new DeleteSuiteDefinitionRequest
    {
        SuiteDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteSuiteDefinitionError> ex)
{
    if (ex.Error.TryGetApiIotdeviceadvisorValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotdeviceadvisorValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSuiteDefinitionRequest](src/AmazonIotCore/Requests/Suitedefinitions/DeleteSuiteDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteSuiteDefinitionError](src/AmazonIotCore/Errors/DeleteSuiteDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSuiteDefinitionResponse&gt; GetSuiteDefinition(GetSuiteDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a Device Advisor test suite. Requires permission to access the GetSuiteDefinition action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Suitedefinitions.GetSuiteDefinition(new GetSuiteDefinitionRequest
    {
        SuiteDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type GetSuiteDefinitionResponse
}
catch (ApiException<GetSuiteDefinitionError> ex)
{
    if (ex.Error.TryGetApiIotdeviceadvisorValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotdeviceadvisorValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSuiteDefinitionRequest](src/AmazonIotCore/Requests/Suitedefinitions/GetSuiteDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSuiteDefinitionResponse](src/AmazonIotCore/Models/GetSuiteDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetSuiteDefinitionError](src/AmazonIotCore/Errors/GetSuiteDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSuiteDefinitionsResponse&gt; ListSuiteDefinitions(ListSuiteDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Device Advisor test suites you have created. Requires permission to access the ListSuiteDefinitions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Suitedefinitions.ListSuiteDefinitions(new ListSuiteDefinitionsRequest());
    // TODO: Handle 'response' of type ListSuiteDefinitionsResponse
}
catch (ApiException<ListSuiteDefinitionsError> ex)
{
    if (ex.Error.TryGetApiIotdeviceadvisorValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotdeviceadvisorValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSuiteDefinitionsRequest](src/AmazonIotCore/Requests/Suitedefinitions/ListSuiteDefinitionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSuiteDefinitionsResponse](src/AmazonIotCore/Models/ListSuiteDefinitionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListSuiteDefinitionsError](src/AmazonIotCore/Errors/ListSuiteDefinitionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateSuiteDefinitionResponse&gt; UpdateSuiteDefinition(UpdateSuiteDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a Device Advisor test suite. Requires permission to access the UpdateSuiteDefinition action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Suitedefinitions.UpdateSuiteDefinition(new UpdateSuiteDefinitionRequest
    {
        SuiteDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateSuiteDefinitionResponse
}
catch (ApiException<UpdateSuiteDefinitionError> ex)
{
    if (ex.Error.TryGetApiIotdeviceadvisorValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotdeviceadvisorValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSuiteDefinitionRequest](src/AmazonIotCore/Requests/Suitedefinitions/UpdateSuiteDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateSuiteDefinitionResponse](src/AmazonIotCore/Models/UpdateSuiteDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateSuiteDefinitionError](src/AmazonIotCore/Errors/UpdateSuiteDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Suiteruns

> Source: [Suiteruns](src/AmazonIotCore/Api/Suiteruns.cs)

<details>
<summary><code>Task&lt;GetSuiteRunResponse&gt; GetSuiteRun(GetSuiteRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a Device Advisor test suite run. Requires permission to access the GetSuiteRun action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Suiteruns.GetSuiteRun(new GetSuiteRunRequest
    {
        SuiteDefinitionId = "some example string",
        SuiteRunId = "some example string",
    });
    // TODO: Handle 'response' of type GetSuiteRunResponse
}
catch (ApiException<GetSuiteRunError> ex)
{
    if (ex.Error.TryGetApiIotdeviceadvisorValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotdeviceadvisorValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSuiteRunRequest](src/AmazonIotCore/Requests/Suiteruns/GetSuiteRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSuiteRunResponse](src/AmazonIotCore/Models/GetSuiteRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetSuiteRunError](src/AmazonIotCore/Errors/GetSuiteRunError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSuiteRunsResponse&gt; ListSuiteRuns(ListSuiteRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists runs of the specified Device Advisor test suite. You can list all runs of the test suite, or the runs of a specific version of the test suite. Requires permission to access the ListSuiteRuns action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Suiteruns.ListSuiteRuns(new ListSuiteRunsRequest());
    // TODO: Handle 'response' of type ListSuiteRunsResponse
}
catch (ApiException<ListSuiteRunsError> ex)
{
    if (ex.Error.TryGetApiIotdeviceadvisorValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotdeviceadvisorValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSuiteRunsRequest](src/AmazonIotCore/Requests/Suiteruns/ListSuiteRunsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSuiteRunsResponse](src/AmazonIotCore/Models/ListSuiteRunsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListSuiteRunsError](src/AmazonIotCore/Errors/ListSuiteRunsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartSuiteRunResponse&gt; StartSuiteRun(StartSuiteRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a Device Advisor test suite run. Requires permission to access the StartSuiteRun action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Suiteruns.StartSuiteRun(new StartSuiteRunRequest
    {
        SuiteDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type StartSuiteRunResponse
}
catch (ApiException<StartSuiteRunError> ex)
{
    if (ex.Error.TryGetApiIotdeviceadvisorConflictException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotdeviceadvisorConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartSuiteRunRequest](src/AmazonIotCore/Requests/Suiteruns/StartSuiteRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartSuiteRunResponse](src/AmazonIotCore/Models/StartSuiteRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[StartSuiteRunError](src/AmazonIotCore/Errors/StartSuiteRunError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonIotCore/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags (metadata) you have assigned to the resource. Requires permission to access the ListTagsForResource action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonIotCore/Requests/Tags/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonIotCore/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonIotCore/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiIotdeviceadvisorListTagsForResourceResponse&gt; ListTagsForResourceAwsIoTTagsApi(ListTagsForResourceAwsIoTTagsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags attached to an IoT Device Advisor resource. Requires permission to access the ListTagsForResource action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResourceAwsIoTTagsApi(new ListTagsForResourceAwsIoTTagsApiRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ApiIotdeviceadvisorListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceAwsIoTTagsApiError> ex)
{
    if (ex.Error.TryGetApiIotdeviceadvisorValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotdeviceadvisorValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceAwsIoTTagsApiRequest](src/AmazonIotCore/Requests/Tags/ListTagsForResourceAwsIoTTagsApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiIotdeviceadvisorListTagsForResourceResponse](src/AmazonIotCore/Models/ApiIotdeviceadvisorListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceAwsIoTTagsApiError](src/AmazonIotCore/Errors/ListTagsForResourceAwsIoTTagsApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResourceAwsIoTTagsApiPost(ListTagsForResourceAwsIoTTagsApiPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags for the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tags.ListTagsForResourceAwsIoTTagsApiPost(new ListTagsForResourceAwsIoTTagsApiPostRequest
    {
        XAmzTarget = XAmzTargetAwsIoTTagsApi.IoTSecuredTunnelingListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceAwsIoTTagsApiPostError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceAwsIoTTagsApiPostRequest](src/AmazonIotCore/Requests/Tags/ListTagsForResourceAwsIoTTagsApiPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceAwsIoTTagsApiPostError](src/AmazonIotCore/Errors/ListTagsForResourceAwsIoTTagsApiPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds to or modifies the tags of the given resource. Tags are metadata which can be used to manage a resource. Requires permission to access the TagResource action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonIotCore/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonIotCore/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResourceAwsIoTTagsApi(TagResourceAwsIoTTagsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds to and modifies existing tags of an IoT Device Advisor resource. Requires permission to access the TagResource action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResourceAwsIoTTagsApi(new TagResourceAwsIoTTagsApiRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceAwsIoTTagsApiError> ex)
{
    if (ex.Error.TryGetApiIotdeviceadvisorValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotdeviceadvisorValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceAwsIoTTagsApiRequest](src/AmazonIotCore/Requests/Tags/TagResourceAwsIoTTagsApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[TagResourceAwsIoTTagsApiError](src/AmazonIotCore/Errors/TagResourceAwsIoTTagsApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more tags from a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonIotCore/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonIotCore/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource1(UntagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from an IoT Device Advisor resource. Requires permission to access the UntagResource action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource1(new UntagResource1Request
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResource1Error> ex)
{
    if (ex.Error.TryGetApiIotdeviceadvisorValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotdeviceadvisorValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResource1Request](src/AmazonIotCore/Requests/Tags/UntagResource1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UntagResource1Error](src/AmazonIotCore/Errors/UntagResource1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TargetPolicies

> Source: [TargetPolicies](src/AmazonIotCore/Api/TargetPolicies.cs)

<details>
<summary><code>Task&lt;string&gt; AttachPolicy(AttachPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches the specified policy to the specified principal (certificate or other credential). Requires permission to access the AttachPolicy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TargetPolicies.AttachPolicy(new AttachPolicyRequest
    {
        PolicyName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<AttachPolicyError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachPolicyRequest](src/AmazonIotCore/Requests/TargetPolicies/AttachPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AttachPolicyError](src/AmazonIotCore/Errors/AttachPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DetachPolicy(DetachPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Detaches a policy from the specified target. Because of the distributed nature of Amazon Web Services, it can take up to five minutes after a policy is detached before it's ready to be deleted. Requires permission to access the DetachPolicy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TargetPolicies.DetachPolicy(new DetachPolicyRequest
    {
        PolicyName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DetachPolicyError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachPolicyRequest](src/AmazonIotCore/Requests/TargetPolicies/DetachPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DetachPolicyError](src/AmazonIotCore/Errors/DetachPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tasks

> Source: [Tasks](src/AmazonIotCore/Api/Tasks.cs)

<details>
<summary><code>Task&lt;CreateWirelessGatewayTaskResponse&gt; CreateWirelessGatewayTask(CreateWirelessGatewayTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a task for a wireless gateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.CreateWirelessGatewayTask(new CreateWirelessGatewayTaskRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type CreateWirelessGatewayTaskResponse
}
catch (ApiException<CreateWirelessGatewayTaskError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWirelessGatewayTaskRequest](src/AmazonIotCore/Requests/Tasks/CreateWirelessGatewayTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateWirelessGatewayTaskResponse](src/AmazonIotCore/Models/CreateWirelessGatewayTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateWirelessGatewayTaskError](src/AmazonIotCore/Errors/CreateWirelessGatewayTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteWirelessGatewayTask(DeleteWirelessGatewayTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a wireless gateway task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.DeleteWirelessGatewayTask(new DeleteWirelessGatewayTaskRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteWirelessGatewayTaskError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWirelessGatewayTaskRequest](src/AmazonIotCore/Requests/Tasks/DeleteWirelessGatewayTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteWirelessGatewayTaskError](src/AmazonIotCore/Errors/DeleteWirelessGatewayTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWirelessGatewayTaskResponse&gt; GetWirelessGatewayTask(GetWirelessGatewayTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a wireless gateway task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.GetWirelessGatewayTask(new GetWirelessGatewayTaskRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type GetWirelessGatewayTaskResponse
}
catch (ApiException<GetWirelessGatewayTaskError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWirelessGatewayTaskRequest](src/AmazonIotCore/Requests/Tasks/GetWirelessGatewayTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWirelessGatewayTaskResponse](src/AmazonIotCore/Models/GetWirelessGatewayTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetWirelessGatewayTaskError](src/AmazonIotCore/Errors/GetWirelessGatewayTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TestAuthorization

> Source: [TestAuthorization](src/AmazonIotCore/Api/TestAuthorization.cs)

<details>
<summary><code>Task&lt;TestAuthorizationResponse&gt; TestAuthorizationInvoke(TestAuthorizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tests if a specified principal is authorized to perform an IoT action on a specified resource. Use this to test and debug the authorization behavior of devices that connect to the IoT device gateway. Requires permission to access the TestAuthorization action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TestAuthorization.TestAuthorizationInvoke(new TestAuthorizationOperationRequest());
    // TODO: Handle 'response' of type TestAuthorizationResponse
}
catch (ApiException<TestAuthorizationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TestAuthorizationOperationRequest](src/AmazonIotCore/Requests/TestAuthorization/TestAuthorizationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TestAuthorizationResponse](src/AmazonIotCore/Models/TestAuthorizationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[TestAuthorizationError](src/AmazonIotCore/Errors/TestAuthorizationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ThingGroups

> Source: [ThingGroups](src/AmazonIotCore/Api/ThingGroups.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AddThingToThingGroup(AddThingToThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a thing to a thing group. Requires permission to access the AddThingToThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingGroups.AddThingToThingGroup(new AddThingToThingGroupRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AddThingToThingGroupError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddThingToThingGroupRequest](src/AmazonIotCore/Requests/ThingGroups/AddThingToThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AddThingToThingGroupError](src/AmazonIotCore/Errors/AddThingToThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateThingGroupResponse&gt; CreateThingGroup(CreateThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a thing group. This is a control plane operation. See Authorization for information about authorizing control plane actions. If the ThingGroup that you create has the exact same attributes as an existing ThingGroup, you will get a 200 success response. Requires permission to access the CreateThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingGroups.CreateThingGroup(new CreateThingGroupRequest
    {
        ThingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type CreateThingGroupResponse
}
catch (ApiException<CreateThingGroupError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateThingGroupRequest](src/AmazonIotCore/Requests/ThingGroups/CreateThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateThingGroupResponse](src/AmazonIotCore/Models/CreateThingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateThingGroupError](src/AmazonIotCore/Errors/CreateThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteThingGroup(DeleteThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a thing group. Requires permission to access the DeleteThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingGroups.DeleteThingGroup(new DeleteThingGroupRequest
    {
        ThingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteThingGroupError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteThingGroupRequest](src/AmazonIotCore/Requests/ThingGroups/DeleteThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteThingGroupError](src/AmazonIotCore/Errors/DeleteThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeThingGroupResponse&gt; DescribeThingGroup(DescribeThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describe a thing group. Requires permission to access the DescribeThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingGroups.DescribeThingGroup(new DescribeThingGroupRequest
    {
        ThingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeThingGroupResponse
}
catch (ApiException<DescribeThingGroupError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeThingGroupRequest](src/AmazonIotCore/Requests/ThingGroups/DescribeThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeThingGroupResponse](src/AmazonIotCore/Models/DescribeThingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeThingGroupError](src/AmazonIotCore/Errors/DescribeThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingGroupsResponse&gt; ListThingGroups(ListThingGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the thing groups in your account. Requires permission to access the ListThingGroups action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingGroups.ListThingGroups(new ListThingGroupsRequest());
    // TODO: Handle 'response' of type ListThingGroupsResponse
}
catch (ApiException<ListThingGroupsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingGroupsRequest](src/AmazonIotCore/Requests/ThingGroups/ListThingGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingGroupsResponse](src/AmazonIotCore/Models/ListThingGroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListThingGroupsError](src/AmazonIotCore/Errors/ListThingGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingGroupsForThingResponse&gt; ListThingGroupsForThing(ListThingGroupsForThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the thing groups to which the specified thing belongs. Requires permission to access the ListThingGroupsForThing action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingGroups.ListThingGroupsForThing(new ListThingGroupsForThingRequest
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type ListThingGroupsForThingResponse
}
catch (ApiException<ListThingGroupsForThingError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingGroupsForThingRequest](src/AmazonIotCore/Requests/ThingGroups/ListThingGroupsForThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingGroupsForThingResponse](src/AmazonIotCore/Models/ListThingGroupsForThingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListThingGroupsForThingError](src/AmazonIotCore/Errors/ListThingGroupsForThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingsInThingGroupResponse&gt; ListThingsInThingGroup(ListThingsInThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the things in the specified group. Requires permission to access the ListThingsInThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingGroups.ListThingsInThingGroup(new ListThingsInThingGroupRequest
    {
        ThingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type ListThingsInThingGroupResponse
}
catch (ApiException<ListThingsInThingGroupError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingsInThingGroupRequest](src/AmazonIotCore/Requests/ThingGroups/ListThingsInThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingsInThingGroupResponse](src/AmazonIotCore/Models/ListThingsInThingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListThingsInThingGroupError](src/AmazonIotCore/Errors/ListThingsInThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RemoveThingFromThingGroup(RemoveThingFromThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove the specified thing from the specified group. You must specify either a thingGroupArn or a thingGroupName to identify the thing group and either a thingArn or a thingName to identify the thing to remove from the thing group. Requires permission to access the RemoveThingFromThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingGroups.RemoveThingFromThingGroup(new RemoveThingFromThingGroupRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RemoveThingFromThingGroupError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveThingFromThingGroupRequest](src/AmazonIotCore/Requests/ThingGroups/RemoveThingFromThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[RemoveThingFromThingGroupError](src/AmazonIotCore/Errors/RemoveThingFromThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateThingGroupResponse&gt; UpdateThingGroup(UpdateThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a thing group. Requires permission to access the UpdateThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingGroups.UpdateThingGroup(new UpdateThingGroupRequest
    {
        ThingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateThingGroupResponse
}
catch (ApiException<UpdateThingGroupError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateThingGroupRequest](src/AmazonIotCore/Requests/ThingGroups/UpdateThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateThingGroupResponse](src/AmazonIotCore/Models/UpdateThingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateThingGroupError](src/AmazonIotCore/Errors/UpdateThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateThingGroupsForThing(UpdateThingGroupsForThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the groups to which the thing belongs. Requires permission to access the UpdateThingGroupsForThing action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingGroups.UpdateThingGroupsForThing(new UpdateThingGroupsForThingRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateThingGroupsForThingError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateThingGroupsForThingRequest](src/AmazonIotCore/Requests/ThingGroups/UpdateThingGroupsForThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateThingGroupsForThingError](src/AmazonIotCore/Errors/UpdateThingGroupsForThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ThingRegistrationTasks

> Source: [ThingRegistrationTasks](src/AmazonIotCore/Api/ThingRegistrationTasks.cs)

<details>
<summary><code>Task&lt;DescribeThingRegistrationTaskResponse&gt; DescribeThingRegistrationTask(DescribeThingRegistrationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a bulk thing provisioning task. Requires permission to access the DescribeThingRegistrationTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingRegistrationTasks.DescribeThingRegistrationTask(
        new DescribeThingRegistrationTaskRequest { TaskId = "some example string" });
    // TODO: Handle 'response' of type DescribeThingRegistrationTaskResponse
}
catch (ApiException<DescribeThingRegistrationTaskError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeThingRegistrationTaskRequest](src/AmazonIotCore/Requests/ThingRegistrationTasks/DescribeThingRegistrationTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeThingRegistrationTaskResponse](src/AmazonIotCore/Models/DescribeThingRegistrationTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeThingRegistrationTaskError](src/AmazonIotCore/Errors/DescribeThingRegistrationTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingRegistrationTaskReportsResponse&gt; ListThingRegistrationTaskReports(ListThingRegistrationTaskReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Information about the thing registration tasks.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingRegistrationTasks.ListThingRegistrationTaskReports(
        new ListThingRegistrationTaskReportsRequest
        {
            TaskId = "some example string",
            ReportType = ReportTypeListThingRegistrationTaskReports.Errors,
        });
    // TODO: Handle 'response' of type ListThingRegistrationTaskReportsResponse
}
catch (ApiException<ListThingRegistrationTaskReportsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingRegistrationTaskReportsRequest](src/AmazonIotCore/Requests/ThingRegistrationTasks/ListThingRegistrationTaskReportsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingRegistrationTaskReportsResponse](src/AmazonIotCore/Models/ListThingRegistrationTaskReportsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListThingRegistrationTaskReportsError](src/AmazonIotCore/Errors/ListThingRegistrationTaskReportsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingRegistrationTasksResponse&gt; ListThingRegistrationTasks(ListThingRegistrationTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List bulk thing provisioning tasks. Requires permission to access the ListThingRegistrationTasks action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingRegistrationTasks.ListThingRegistrationTasks(
        new ListThingRegistrationTasksRequest());
    // TODO: Handle 'response' of type ListThingRegistrationTasksResponse
}
catch (ApiException<ListThingRegistrationTasksError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingRegistrationTasksRequest](src/AmazonIotCore/Requests/ThingRegistrationTasks/ListThingRegistrationTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingRegistrationTasksResponse](src/AmazonIotCore/Models/ListThingRegistrationTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListThingRegistrationTasksError](src/AmazonIotCore/Errors/ListThingRegistrationTasksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartThingRegistrationTaskResponse&gt; StartThingRegistrationTask(StartThingRegistrationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a bulk thing provisioning task. Requires permission to access the StartThingRegistrationTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingRegistrationTasks.StartThingRegistrationTask(
        new StartThingRegistrationTaskRequest());
    // TODO: Handle 'response' of type StartThingRegistrationTaskResponse
}
catch (ApiException<StartThingRegistrationTaskError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartThingRegistrationTaskRequest](src/AmazonIotCore/Requests/ThingRegistrationTasks/StartThingRegistrationTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartThingRegistrationTaskResponse](src/AmazonIotCore/Models/StartThingRegistrationTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[StartThingRegistrationTaskError](src/AmazonIotCore/Errors/StartThingRegistrationTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StopThingRegistrationTask(StopThingRegistrationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a bulk thing provisioning task. Requires permission to access the StopThingRegistrationTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingRegistrationTasks.StopThingRegistrationTask(new StopThingRegistrationTaskRequest
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StopThingRegistrationTaskError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopThingRegistrationTaskRequest](src/AmazonIotCore/Requests/ThingRegistrationTasks/StopThingRegistrationTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[StopThingRegistrationTaskError](src/AmazonIotCore/Errors/StopThingRegistrationTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ThingTypes

> Source: [ThingTypes](src/AmazonIotCore/Api/ThingTypes.cs)

<details>
<summary><code>Task&lt;CreateThingTypeResponse&gt; CreateThingType(CreateThingTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new thing type. If this call is made multiple times using the same thing type name and configuration, the call will succeed. If this call is made with the same thing type name but different configuration a ResourceAlreadyExistsException is thrown. Requires permission to access the CreateThingType action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingTypes.CreateThingType(new CreateThingTypeRequest
    {
        ThingTypeName = "some example string",
    });
    // TODO: Handle 'response' of type CreateThingTypeResponse
}
catch (ApiException<CreateThingTypeError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateThingTypeRequest](src/AmazonIotCore/Requests/ThingTypes/CreateThingTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateThingTypeResponse](src/AmazonIotCore/Models/CreateThingTypeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateThingTypeError](src/AmazonIotCore/Errors/CreateThingTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteThingType(DeleteThingTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified thing type. You cannot delete a thing type if it has things associated with it. To delete a thing type, first mark it as deprecated by calling DeprecateThingType, then remove any associated things by calling UpdateThing to change the thing type on any associated thing, and finally use DeleteThingType to delete the thing type. Requires permission to access the DeleteThingType action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingTypes.DeleteThingType(new DeleteThingTypeRequest
    {
        ThingTypeName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteThingTypeError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteThingTypeRequest](src/AmazonIotCore/Requests/ThingTypes/DeleteThingTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteThingTypeError](src/AmazonIotCore/Errors/DeleteThingTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeprecateThingType(DeprecateThingTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deprecates a thing type. You can not associate new things with deprecated thing type. Requires permission to access the DeprecateThingType action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingTypes.DeprecateThingType(new DeprecateThingTypeRequest
    {
        ThingTypeName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeprecateThingTypeError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeprecateThingTypeRequest](src/AmazonIotCore/Requests/ThingTypes/DeprecateThingTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeprecateThingTypeError](src/AmazonIotCore/Errors/DeprecateThingTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeThingTypeResponse&gt; DescribeThingType(DescribeThingTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified thing type. Requires permission to access the DescribeThingType action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingTypes.DescribeThingType(new DescribeThingTypeRequest
    {
        ThingTypeName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeThingTypeResponse
}
catch (ApiException<DescribeThingTypeError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeThingTypeRequest](src/AmazonIotCore/Requests/ThingTypes/DescribeThingTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeThingTypeResponse](src/AmazonIotCore/Models/DescribeThingTypeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeThingTypeError](src/AmazonIotCore/Errors/DescribeThingTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingTypesResponse&gt; ListThingTypes(ListThingTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the existing thing types. Requires permission to access the ListThingTypes action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingTypes.ListThingTypes(new ListThingTypesRequest());
    // TODO: Handle 'response' of type ListThingTypesResponse
}
catch (ApiException<ListThingTypesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingTypesRequest](src/AmazonIotCore/Requests/ThingTypes/ListThingTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingTypesResponse](src/AmazonIotCore/Models/ListThingTypesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListThingTypesError](src/AmazonIotCore/Errors/ListThingTypesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateThingType(UpdateThingTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a thing type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingTypes.UpdateThingType(new UpdateThingTypeRequest
    {
        ThingTypeName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateThingTypeError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateThingTypeRequest](src/AmazonIotCore/Requests/ThingTypes/UpdateThingTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateThingTypeError](src/AmazonIotCore/Errors/UpdateThingTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Things

> Source: [Things](src/AmazonIotCore/Api/Things.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AssociateWirelessDeviceWithThing(AssociateWirelessDeviceWithThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a wireless device with a thing.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.AssociateWirelessDeviceWithThing(new AssociateWirelessDeviceWithThingRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AssociateWirelessDeviceWithThingError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateWirelessDeviceWithThingRequest](src/AmazonIotCore/Requests/Things/AssociateWirelessDeviceWithThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AssociateWirelessDeviceWithThingError](src/AmazonIotCore/Errors/AssociateWirelessDeviceWithThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AssociateWirelessGatewayWithThing(AssociateWirelessGatewayWithThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a wireless gateway with a thing.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.AssociateWirelessGatewayWithThing(new AssociateWirelessGatewayWithThingRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AssociateWirelessGatewayWithThingError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateWirelessGatewayWithThingRequest](src/AmazonIotCore/Requests/Things/AssociateWirelessGatewayWithThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AssociateWirelessGatewayWithThingError](src/AmazonIotCore/Errors/AssociateWirelessGatewayWithThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AttachThingPrincipal2(AttachThingPrincipal2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches the specified principal to the specified thing. A principal can be X.509 certificates, Amazon Cognito identities or federated identities. Requires permission to access the AttachThingPrincipal action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.AttachThingPrincipal2(new AttachThingPrincipal2Request
    {
        ThingName = "some example string",
        XAmznPrincipal = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AttachThingPrincipal2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachThingPrincipal2Request](src/AmazonIotCore/Requests/Things/AttachThingPrincipal2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AttachThingPrincipal2Error](src/AmazonIotCore/Errors/AttachThingPrincipal2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; CancelJobExecution(CancelJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels the execution of a job for a given thing. Requires permission to access the CancelJobExecution action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.CancelJobExecution(new CancelJobExecutionRequest
    {
        JobId = "some example string",
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<CancelJobExecutionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelJobExecutionRequest](src/AmazonIotCore/Requests/Things/CancelJobExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CancelJobExecutionError](src/AmazonIotCore/Errors/CancelJobExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateThingResponse&gt; CreateThing(CreateThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a thing record in the registry. If this call is made multiple times using the same thing name and configuration, the call will succeed. If this call is made with the same thing name but different configuration a ResourceAlreadyExistsException is thrown. This is a control plane operation. See Authorization for information about authorizing control plane actions. Requires permission to access the CreateThing action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.CreateThing(new CreateThingRequest { ThingName = "some example string" });
    // TODO: Handle 'response' of type CreateThingResponse
}
catch (ApiException<CreateThingError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateThingRequest](src/AmazonIotCore/Requests/Things/CreateThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateThingResponse](src/AmazonIotCore/Models/CreateThingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateThingError](src/AmazonIotCore/Errors/CreateThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteJobExecution(DeleteJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a job execution. Requires permission to access the DeleteJobExecution action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.DeleteJobExecution(new DeleteJobExecutionRequest
    {
        JobId = "some example string",
        ThingName = "some example string",
        ExecutionNumber = 1,
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteJobExecutionError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteJobExecutionRequest](src/AmazonIotCore/Requests/Things/DeleteJobExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteJobExecutionError](src/AmazonIotCore/Errors/DeleteJobExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteThing(DeleteThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified thing. Returns successfully with no error if the deletion is successful or you specify a thing that doesn't exist. Requires permission to access the DeleteThing action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.DeleteThing(new DeleteThingRequest { ThingName = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteThingError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteThingRequest](src/AmazonIotCore/Requests/Things/DeleteThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteThingError](src/AmazonIotCore/Errors/DeleteThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeJobExecutionResponse&gt; DescribeJobExecution2(DescribeJobExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a job execution. Requires permission to access the DescribeJobExecution action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.DescribeJobExecution2(new DescribeJobExecution2Request
    {
        JobId = "some example string",
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeJobExecutionResponse
}
catch (ApiException<DescribeJobExecution2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeJobExecution2Request](src/AmazonIotCore/Requests/Things/DescribeJobExecution2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeJobExecutionResponse](src/AmazonIotCore/Models/DescribeJobExecutionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeJobExecution2Error](src/AmazonIotCore/Errors/DescribeJobExecution2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeThingResponse&gt; DescribeThing(DescribeThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified thing. Requires permission to access the DescribeThing action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.DescribeThing(new DescribeThingRequest { ThingName = "some example string" });
    // TODO: Handle 'response' of type DescribeThingResponse
}
catch (ApiException<DescribeThingError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeThingRequest](src/AmazonIotCore/Requests/Things/DescribeThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeThingResponse](src/AmazonIotCore/Models/DescribeThingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeThingError](src/AmazonIotCore/Errors/DescribeThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DetachThingPrincipal2(DetachThingPrincipal2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Detaches the specified principal from the specified thing. A principal can be X.509 certificates, IAM users, groups, and roles, Amazon Cognito identities or federated identities. This call is asynchronous. It might take several seconds for the detachment to propagate. Requires permission to access the DetachThingPrincipal action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.DetachThingPrincipal2(new DetachThingPrincipal2Request
    {
        ThingName = "some example string",
        XAmznPrincipal = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DetachThingPrincipal2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachThingPrincipal2Request](src/AmazonIotCore/Requests/Things/DetachThingPrincipal2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DetachThingPrincipal2Error](src/AmazonIotCore/Errors/DetachThingPrincipal2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateWirelessDeviceFromThing(DisassociateWirelessDeviceFromThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a wireless device from its currently associated thing.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.DisassociateWirelessDeviceFromThing(
        new DisassociateWirelessDeviceFromThingRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateWirelessDeviceFromThingError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateWirelessDeviceFromThingRequest](src/AmazonIotCore/Requests/Things/DisassociateWirelessDeviceFromThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DisassociateWirelessDeviceFromThingError](src/AmazonIotCore/Errors/DisassociateWirelessDeviceFromThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateWirelessGatewayFromThing(DisassociateWirelessGatewayFromThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a wireless gateway from its currently associated thing.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.DisassociateWirelessGatewayFromThing(
        new DisassociateWirelessGatewayFromThingRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateWirelessGatewayFromThingError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateWirelessGatewayFromThingRequest](src/AmazonIotCore/Requests/Things/DisassociateWirelessGatewayFromThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DisassociateWirelessGatewayFromThingError](src/AmazonIotCore/Errors/DisassociateWirelessGatewayFromThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobExecutionsForJobResponse&gt; ListJobExecutionsForJob2(ListJobExecutionsForJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the job executions for a job. Requires permission to access the ListJobExecutionsForJob action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.ListJobExecutionsForJob2(new ListJobExecutionsForJob2Request
    {
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type ListJobExecutionsForJobResponse
}
catch (ApiException<ListJobExecutionsForJob2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobExecutionsForJob2Request](src/AmazonIotCore/Requests/Things/ListJobExecutionsForJob2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobExecutionsForJobResponse](src/AmazonIotCore/Models/ListJobExecutionsForJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListJobExecutionsForJob2Error](src/AmazonIotCore/Errors/ListJobExecutionsForJob2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobExecutionsForThingResponse&gt; ListJobExecutionsForThing2(ListJobExecutionsForThing2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the job executions for the specified thing. Requires permission to access the ListJobExecutionsForThing action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.ListJobExecutionsForThing2(new ListJobExecutionsForThing2Request
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type ListJobExecutionsForThingResponse
}
catch (ApiException<ListJobExecutionsForThing2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobExecutionsForThing2Request](src/AmazonIotCore/Requests/Things/ListJobExecutionsForThing2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobExecutionsForThingResponse](src/AmazonIotCore/Models/ListJobExecutionsForThingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListJobExecutionsForThing2Error](src/AmazonIotCore/Errors/ListJobExecutionsForThing2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingGroupsForThingResponse&gt; ListThingGroupsForThing2(ListThingGroupsForThing2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the thing groups to which the specified thing belongs. Requires permission to access the ListThingGroupsForThing action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.ListThingGroupsForThing2(new ListThingGroupsForThing2Request
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type ListThingGroupsForThingResponse
}
catch (ApiException<ListThingGroupsForThing2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingGroupsForThing2Request](src/AmazonIotCore/Requests/Things/ListThingGroupsForThing2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingGroupsForThingResponse](src/AmazonIotCore/Models/ListThingGroupsForThingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListThingGroupsForThing2Error](src/AmazonIotCore/Errors/ListThingGroupsForThing2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingPrincipalsResponse&gt; ListThingPrincipals2(ListThingPrincipals2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the principals associated with the specified thing. A principal can be X.509 certificates, IAM users, groups, and roles, Amazon Cognito identities or federated identities. Requires permission to access the ListThingPrincipals action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.ListThingPrincipals2(new ListThingPrincipals2Request
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type ListThingPrincipalsResponse
}
catch (ApiException<ListThingPrincipals2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingPrincipals2Request](src/AmazonIotCore/Requests/Things/ListThingPrincipals2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingPrincipalsResponse](src/AmazonIotCore/Models/ListThingPrincipalsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListThingPrincipals2Error](src/AmazonIotCore/Errors/ListThingPrincipals2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingsResponse&gt; ListThings(ListThingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists your things. Use the attributeName and attributeValue parameters to filter your things. For example, calling ListThings with attributeName=Color and attributeValue=Red retrieves all things in the registry that contain an attribute Color with the value Red. For more information, see List Things from the Amazon Web Services IoT Core Developer Guide. Requires permission to access the ListThings action. You will not be charged for calling this API if an Access denied error is returned. You will also not be charged if no attributes or pagination token was provided in request and no pagination token and no results were returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.ListThings(new ListThingsRequest());
    // TODO: Handle 'response' of type ListThingsResponse
}
catch (ApiException<ListThingsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingsRequest](src/AmazonIotCore/Requests/Things/ListThingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingsResponse](src/AmazonIotCore/Models/ListThingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListThingsError](src/AmazonIotCore/Errors/ListThingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingsInBillingGroupResponse&gt; ListThingsInBillingGroup2(ListThingsInBillingGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the things you have added to the given billing group. Requires permission to access the ListThingsInBillingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.ListThingsInBillingGroup2(new ListThingsInBillingGroup2Request
    {
        BillingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type ListThingsInBillingGroupResponse
}
catch (ApiException<ListThingsInBillingGroup2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingsInBillingGroup2Request](src/AmazonIotCore/Requests/Things/ListThingsInBillingGroup2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingsInBillingGroupResponse](src/AmazonIotCore/Models/ListThingsInBillingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListThingsInBillingGroup2Error](src/AmazonIotCore/Errors/ListThingsInBillingGroup2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingsInThingGroupResponse&gt; ListThingsInThingGroup2(ListThingsInThingGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the things in the specified group. Requires permission to access the ListThingsInThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.ListThingsInThingGroup2(new ListThingsInThingGroup2Request
    {
        ThingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type ListThingsInThingGroupResponse
}
catch (ApiException<ListThingsInThingGroup2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingsInThingGroup2Request](src/AmazonIotCore/Requests/Things/ListThingsInThingGroup2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingsInThingGroupResponse](src/AmazonIotCore/Models/ListThingsInThingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListThingsInThingGroup2Error](src/AmazonIotCore/Errors/ListThingsInThingGroup2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterThingResponse&gt; RegisterThing(RegisterThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provisions a thing in the device registry. RegisterThing calls other IoT control plane APIs. These calls might exceed your account level IoT Throttling Limits and cause throttle errors. Please contact Amazon Web Services Customer Support to raise your throttling limits if necessary. Requires permission to access the RegisterThing action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.RegisterThing(new RegisterThingRequest());
    // TODO: Handle 'response' of type RegisterThingResponse
}
catch (ApiException<RegisterThingError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterThingRequest](src/AmazonIotCore/Requests/Things/RegisterThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterThingResponse](src/AmazonIotCore/Models/RegisterThingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[RegisterThingError](src/AmazonIotCore/Errors/RegisterThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateThing(UpdateThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the data for a thing. Requires permission to access the UpdateThing action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.UpdateThing(new UpdateThingRequest { ThingName = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateThingError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateThingRequest](src/AmazonIotCore/Requests/Things/UpdateThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateThingError](src/AmazonIotCore/Errors/UpdateThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TransferCertificate

> Source: [TransferCertificate](src/AmazonIotCore/Api/TransferCertificate.cs)

<details>
<summary><code>Task&lt;TransferCertificateResponse&gt; TransferCertificateInvoke(TransferCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Transfers the specified certificate to the specified Amazon Web Services account. Requires permission to access the TransferCertificate action. You can cancel the transfer until it is accepted by the recipient. No notification is sent to the transfer destination's account. The caller is responsible for notifying the transfer target. The certificate being transferred must not be in the ACTIVE state. You can use the UpdateCertificate action to deactivate it. The certificate must not have any policies attached to it. You can use the DetachPolicy action to detach them. Customer managed key behavior: When you use a customer managed key to encrypt your data and then transfer the certificate to a customer in a different account using the TransferCertificate operation, the certificates will no longer be encrypted by their customer managed key configuration. During the transfer process, certificates are encrypted using Amazon Web Services IoT Core owned keys. While a certificate is in the PENDING_TRANSFER state, it's always protected by Amazon Web Services IoT Core owned keys, regardless of the customer managed key configuration of either the source or destination account. Once the transfer

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TransferCertificate.TransferCertificateInvoke(new TransferCertificateOperationRequest
    {
        CertificateId = "some example string",
        TargetAwsAccount = "some example string",
    });
    // TODO: Handle 'response' of type TransferCertificateResponse
}
catch (ApiException<TransferCertificateError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TransferCertificateOperationRequest](src/AmazonIotCore/Requests/TransferCertificate/TransferCertificateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TransferCertificateResponse](src/AmazonIotCore/Models/TransferCertificateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[TransferCertificateError](src/AmazonIotCore/Errors/TransferCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Untag

> Source: [Untag](src/AmazonIotCore/Api/Untag.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource2(UntagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the given tags (metadata) from the resource. Requires permission to access the UntagResource action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Untag.UntagResource2(new UntagResource2Request());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResource2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResource2Request](src/AmazonIotCore/Requests/Untag/UntagResource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UntagResource2Error](src/AmazonIotCore/Errors/UntagResource2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## V2LoggingLevel

> Source: [V2LoggingLevel](src/AmazonIotCore/Api/V2LoggingLevel.cs)

<details>
<summary><code>Task&lt;string&gt; DeleteV2LoggingLevel2(DeleteV2LoggingLevel2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a logging level. Requires permission to access the DeleteV2LoggingLevel action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.V2LoggingLevel.DeleteV2LoggingLevel2(new DeleteV2LoggingLevel2Request
    {
        TargetType = TargetTypeVariantQipmwb.Default,
        TargetName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteV2LoggingLevel2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteV2LoggingLevel2Request](src/AmazonIotCore/Requests/V2LoggingLevel/DeleteV2LoggingLevel2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteV2LoggingLevel2Error](src/AmazonIotCore/Errors/DeleteV2LoggingLevel2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListV2LoggingLevelsResponse&gt; ListV2LoggingLevels2(ListV2LoggingLevels2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists logging levels. Requires permission to access the ListV2LoggingLevels action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.V2LoggingLevel.ListV2LoggingLevels2(new ListV2LoggingLevels2Request());
    // TODO: Handle 'response' of type ListV2LoggingLevelsResponse
}
catch (ApiException<ListV2LoggingLevels2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListV2LoggingLevels2Request](src/AmazonIotCore/Requests/V2LoggingLevel/ListV2LoggingLevels2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListV2LoggingLevelsResponse](src/AmazonIotCore/Models/ListV2LoggingLevelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListV2LoggingLevels2Error](src/AmazonIotCore/Errors/ListV2LoggingLevels2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; SetV2LoggingLevel2(SetV2LoggingLevel2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the logging level. Requires permission to access the SetV2LoggingLevel action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.V2LoggingLevel.SetV2LoggingLevel2(new SetV2LoggingLevel2Request());
    // TODO: Handle 'response' of type string
}
catch (ApiException<SetV2LoggingLevel2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetV2LoggingLevel2Request](src/AmazonIotCore/Requests/V2LoggingLevel/SetV2LoggingLevel2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[SetV2LoggingLevel2Error](src/AmazonIotCore/Errors/SetV2LoggingLevel2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## V2LoggingOptions

> Source: [V2LoggingOptions](src/AmazonIotCore/Api/V2LoggingOptions.cs)

<details>
<summary><code>Task&lt;GetV2LoggingOptionsResponse&gt; GetV2LoggingOptions2(GetV2LoggingOptions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the fine grained logging options. Requires permission to access the GetV2LoggingOptions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.V2LoggingOptions.GetV2LoggingOptions2(new GetV2LoggingOptions2Request());
    // TODO: Handle 'response' of type GetV2LoggingOptionsResponse
}
catch (ApiException<GetV2LoggingOptions2Error> ex)
{
    if (ex.Error.TryGetNotConfiguredException(out var error))
    {
        // TODO: Handle 'error' of type NotConfiguredException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV2LoggingOptions2Request](src/AmazonIotCore/Requests/V2LoggingOptions/GetV2LoggingOptions2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetV2LoggingOptionsResponse](src/AmazonIotCore/Models/GetV2LoggingOptionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetV2LoggingOptions2Error](src/AmazonIotCore/Errors/GetV2LoggingOptions2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; SetV2LoggingOptions2(SetV2LoggingOptions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the logging options for the V2 logging service. Requires permission to access the SetV2LoggingOptions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.V2LoggingOptions.SetV2LoggingOptions2(new SetV2LoggingOptions2Request());
    // TODO: Handle 'response' of type string
}
catch (ApiException<SetV2LoggingOptions2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetV2LoggingOptions2Request](src/AmazonIotCore/Requests/V2LoggingOptions/SetV2LoggingOptions2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[SetV2LoggingOptions2Error](src/AmazonIotCore/Errors/SetV2LoggingOptions2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Versions

> Source: [Versions](src/AmazonIotCore/Api/Versions.cs)

<details>
<summary><code>Task&lt;CreatePackageVersionResponse&gt; CreatePackageVersion(CreatePackageVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new version for an existing IoT software package. Requires permission to access the CreatePackageVersion and GetIndexingConfiguration actions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.CreatePackageVersion(new CreatePackageVersionRequest
    {
        PackageName = "some example string",
        VersionName = "some example string",
    });
    // TODO: Handle 'response' of type CreatePackageVersionResponse
}
catch (ApiException<CreatePackageVersionError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePackageVersionRequest](src/AmazonIotCore/Requests/Versions/CreatePackageVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePackageVersionResponse](src/AmazonIotCore/Models/CreatePackageVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreatePackageVersionError](src/AmazonIotCore/Errors/CreatePackageVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreatePolicyVersionResponse&gt; CreatePolicyVersion2(CreatePolicyVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new version of the specified IoT policy. To update a policy, create a new policy version. A managed policy can have up to five versions. If the policy has five versions, you must use DeletePolicyVersion to delete an existing version before you create a new one. Optionally, you can set the new version as the policy's default version. The default version is the operative version (that is, the version that is in effect for the certificates to which the policy is attached). Requires permission to access the CreatePolicyVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.CreatePolicyVersion2(new CreatePolicyVersion2Request
    {
        PolicyName = "some example string",
    });
    // TODO: Handle 'response' of type CreatePolicyVersionResponse
}
catch (ApiException<CreatePolicyVersion2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePolicyVersion2Request](src/AmazonIotCore/Requests/Versions/CreatePolicyVersion2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePolicyVersionResponse](src/AmazonIotCore/Models/CreatePolicyVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreatePolicyVersion2Error](src/AmazonIotCore/Errors/CreatePolicyVersion2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateProvisioningTemplateVersionResponse&gt; CreateProvisioningTemplateVersion2(CreateProvisioningTemplateVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new version of a provisioning template. Requires permission to access the CreateProvisioningTemplateVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.CreateProvisioningTemplateVersion2(
        new CreateProvisioningTemplateVersion2Request { TemplateName = "some example string" });
    // TODO: Handle 'response' of type CreateProvisioningTemplateVersionResponse
}
catch (ApiException<CreateProvisioningTemplateVersion2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProvisioningTemplateVersion2Request](src/AmazonIotCore/Requests/Versions/CreateProvisioningTemplateVersion2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateProvisioningTemplateVersionResponse](src/AmazonIotCore/Models/CreateProvisioningTemplateVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateProvisioningTemplateVersion2Error](src/AmazonIotCore/Errors/CreateProvisioningTemplateVersion2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeletePackageVersion(DeletePackageVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specific version from a software package. Note: If a package version is designated as default, you must remove the designation from the software package using the UpdatePackage action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.DeletePackageVersion(new DeletePackageVersionRequest
    {
        PackageName = "some example string",
        VersionName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeletePackageVersionError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePackageVersionRequest](src/AmazonIotCore/Requests/Versions/DeletePackageVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeletePackageVersionError](src/AmazonIotCore/Errors/DeletePackageVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeletePolicyVersion2(DeletePolicyVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified version of the specified policy. You cannot delete the default version of a policy using this action. To delete the default version of a policy, use DeletePolicy. To find out which version of a policy is marked as the default version, use ListPolicyVersions. Requires permission to access the DeletePolicyVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.DeletePolicyVersion2(new DeletePolicyVersion2Request
    {
        PolicyName = "some example string",
        PolicyVersionId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeletePolicyVersion2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePolicyVersion2Request](src/AmazonIotCore/Requests/Versions/DeletePolicyVersion2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeletePolicyVersion2Error](src/AmazonIotCore/Errors/DeletePolicyVersion2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteProvisioningTemplateVersion2(DeleteProvisioningTemplateVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a provisioning template version. Requires permission to access the DeleteProvisioningTemplateVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.DeleteProvisioningTemplateVersion2(
        new DeleteProvisioningTemplateVersion2Request { TemplateName = "some example string", VersionId = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteProvisioningTemplateVersion2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteProvisioningTemplateVersion2Request](src/AmazonIotCore/Requests/Versions/DeleteProvisioningTemplateVersion2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteProvisioningTemplateVersion2Error](src/AmazonIotCore/Errors/DeleteProvisioningTemplateVersion2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeProvisioningTemplateVersionResponse&gt; DescribeProvisioningTemplateVersion2(DescribeProvisioningTemplateVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a provisioning template version. Requires permission to access the DescribeProvisioningTemplateVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.DescribeProvisioningTemplateVersion2(
        new DescribeProvisioningTemplateVersion2Request { TemplateName = "some example string", VersionId = 1 });
    // TODO: Handle 'response' of type DescribeProvisioningTemplateVersionResponse
}
catch (ApiException<DescribeProvisioningTemplateVersion2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeProvisioningTemplateVersion2Request](src/AmazonIotCore/Requests/Versions/DescribeProvisioningTemplateVersion2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeProvisioningTemplateVersionResponse](src/AmazonIotCore/Models/DescribeProvisioningTemplateVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DescribeProvisioningTemplateVersion2Error](src/AmazonIotCore/Errors/DescribeProvisioningTemplateVersion2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPackageVersionResponse&gt; GetPackageVersion(GetPackageVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified package version. Requires permission to access the GetPackageVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.GetPackageVersion(new GetPackageVersionRequest
    {
        PackageName = "some example string",
        VersionName = "some example string",
    });
    // TODO: Handle 'response' of type GetPackageVersionResponse
}
catch (ApiException<GetPackageVersionError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPackageVersionRequest](src/AmazonIotCore/Requests/Versions/GetPackageVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPackageVersionResponse](src/AmazonIotCore/Models/GetPackageVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetPackageVersionError](src/AmazonIotCore/Errors/GetPackageVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPolicyVersionResponse&gt; GetPolicyVersion2(GetPolicyVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified policy version. Requires permission to access the GetPolicyVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.GetPolicyVersion2(new GetPolicyVersion2Request
    {
        PolicyName = "some example string",
        PolicyVersionId = "some example string",
    });
    // TODO: Handle 'response' of type GetPolicyVersionResponse
}
catch (ApiException<GetPolicyVersion2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolicyVersion2Request](src/AmazonIotCore/Requests/Versions/GetPolicyVersion2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPolicyVersionResponse](src/AmazonIotCore/Models/GetPolicyVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetPolicyVersion2Error](src/AmazonIotCore/Errors/GetPolicyVersion2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPackageVersionsResponse&gt; ListPackageVersions(ListPackageVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the software package versions associated to the account. Requires permission to access the ListPackageVersions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.ListPackageVersions(new ListPackageVersionsRequest
    {
        PackageName = "some example string",
    });
    // TODO: Handle 'response' of type ListPackageVersionsResponse
}
catch (ApiException<ListPackageVersionsError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPackageVersionsRequest](src/AmazonIotCore/Requests/Versions/ListPackageVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPackageVersionsResponse](src/AmazonIotCore/Models/ListPackageVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListPackageVersionsError](src/AmazonIotCore/Errors/ListPackageVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPolicyVersionsResponse&gt; ListPolicyVersions2(ListPolicyVersions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the versions of the specified policy and identifies the default version. Requires permission to access the ListPolicyVersions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.ListPolicyVersions2(new ListPolicyVersions2Request
    {
        PolicyName = "some example string",
    });
    // TODO: Handle 'response' of type ListPolicyVersionsResponse
}
catch (ApiException<ListPolicyVersions2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPolicyVersions2Request](src/AmazonIotCore/Requests/Versions/ListPolicyVersions2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPolicyVersionsResponse](src/AmazonIotCore/Models/ListPolicyVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListPolicyVersions2Error](src/AmazonIotCore/Errors/ListPolicyVersions2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProvisioningTemplateVersionsResponse&gt; ListProvisioningTemplateVersions2(ListProvisioningTemplateVersions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A list of provisioning template versions. Requires permission to access the ListProvisioningTemplateVersions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.ListProvisioningTemplateVersions2(new ListProvisioningTemplateVersions2Request
    {
        TemplateName = "some example string",
    });
    // TODO: Handle 'response' of type ListProvisioningTemplateVersionsResponse
}
catch (ApiException<ListProvisioningTemplateVersions2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProvisioningTemplateVersions2Request](src/AmazonIotCore/Requests/Versions/ListProvisioningTemplateVersions2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProvisioningTemplateVersionsResponse](src/AmazonIotCore/Models/ListProvisioningTemplateVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListProvisioningTemplateVersions2Error](src/AmazonIotCore/Errors/ListProvisioningTemplateVersions2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; SetDefaultPolicyVersion2(SetDefaultPolicyVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the specified version of the specified policy as the policy's default (operative) version. This action affects all certificates to which the policy is attached. To list the principals the policy is attached to, use the ListPrincipalPolicies action. Requires permission to access the SetDefaultPolicyVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.SetDefaultPolicyVersion2(new SetDefaultPolicyVersion2Request
    {
        PolicyName = "some example string",
        PolicyVersionId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<SetDefaultPolicyVersion2Error> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetDefaultPolicyVersion2Request](src/AmazonIotCore/Requests/Versions/SetDefaultPolicyVersion2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[SetDefaultPolicyVersion2Error](src/AmazonIotCore/Errors/SetDefaultPolicyVersion2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdatePackageVersion(UpdatePackageVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the supported fields for a specific package version. Requires permission to access the UpdatePackageVersion and GetIndexingConfiguration actions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.UpdatePackageVersion(new UpdatePackageVersionRequest
    {
        PackageName = "some example string",
        VersionName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdatePackageVersionError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePackageVersionRequest](src/AmazonIotCore/Requests/Versions/UpdatePackageVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdatePackageVersionError](src/AmazonIotCore/Errors/UpdatePackageVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ViolationEvents

> Source: [ViolationEvents](src/AmazonIotCore/Api/ViolationEvents.cs)

<details>
<summary><code>Task&lt;ListViolationEventsResponse&gt; ListViolationEvents(ListViolationEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Lists the Device Defender security profile violations discovered during the given time period. You can use filters to limit the results to those alerts issued for a particular security profile, behavior, or thing (device). Requires permission to access the ListViolationEvents action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ViolationEvents.ListViolationEvents(new ListViolationEventsRequest
    {
        StartTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        EndTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
    });
    // TODO: Handle 'response' of type ListViolationEventsResponse
}
catch (ApiException<ListViolationEventsError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListViolationEventsRequest](src/AmazonIotCore/Requests/ViolationEvents/ListViolationEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListViolationEventsResponse](src/AmazonIotCore/Models/ListViolationEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListViolationEventsError](src/AmazonIotCore/Errors/ListViolationEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Violations

> Source: [Violations](src/AmazonIotCore/Api/Violations.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; PutVerificationStateOnViolation(PutVerificationStateOnViolationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Set a verification state and provide a description of that verification state on a violation (detect alarm).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Violations.PutVerificationStateOnViolation(new PutVerificationStateOnViolationRequest
    {
        ViolationId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<PutVerificationStateOnViolationError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutVerificationStateOnViolationRequest](src/AmazonIotCore/Requests/Violations/PutVerificationStateOnViolationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[PutVerificationStateOnViolationError](src/AmazonIotCore/Errors/PutVerificationStateOnViolationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WirelessDeviceImportTaskApi

> Source: [WirelessDeviceImportTaskApi](src/AmazonIotCore/Api/WirelessDeviceImportTaskApi.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteWirelessDeviceImportTask(DeleteWirelessDeviceImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an import task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessDeviceImportTaskApi.DeleteWirelessDeviceImportTask(
        new DeleteWirelessDeviceImportTaskRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteWirelessDeviceImportTaskError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWirelessDeviceImportTaskRequest](src/AmazonIotCore/Requests/WirelessDeviceImportTaskApi/DeleteWirelessDeviceImportTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteWirelessDeviceImportTaskError](src/AmazonIotCore/Errors/DeleteWirelessDeviceImportTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWirelessDeviceImportTaskResponse&gt; GetWirelessDeviceImportTask(GetWirelessDeviceImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get information about an import task and count of device onboarding summary information for the import task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessDeviceImportTaskApi.GetWirelessDeviceImportTask(
        new GetWirelessDeviceImportTaskRequest { Id = "some example string" });
    // TODO: Handle 'response' of type GetWirelessDeviceImportTaskResponse
}
catch (ApiException<GetWirelessDeviceImportTaskError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWirelessDeviceImportTaskRequest](src/AmazonIotCore/Requests/WirelessDeviceImportTaskApi/GetWirelessDeviceImportTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWirelessDeviceImportTaskResponse](src/AmazonIotCore/Models/GetWirelessDeviceImportTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetWirelessDeviceImportTaskError](src/AmazonIotCore/Errors/GetWirelessDeviceImportTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDevicesForWirelessDeviceImportTaskResponse&gt; ListDevicesForWirelessDeviceImportTask(ListDevicesForWirelessDeviceImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the Sidewalk devices in an import task and their onboarding status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessDeviceImportTaskApi.ListDevicesForWirelessDeviceImportTask(
        new ListDevicesForWirelessDeviceImportTaskRequest { Id = "some example string" });
    // TODO: Handle 'response' of type ListDevicesForWirelessDeviceImportTaskResponse
}
catch (ApiException<ListDevicesForWirelessDeviceImportTaskError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDevicesForWirelessDeviceImportTaskRequest](src/AmazonIotCore/Requests/WirelessDeviceImportTaskApi/ListDevicesForWirelessDeviceImportTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDevicesForWirelessDeviceImportTaskResponse](src/AmazonIotCore/Models/ListDevicesForWirelessDeviceImportTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListDevicesForWirelessDeviceImportTaskError](src/AmazonIotCore/Errors/ListDevicesForWirelessDeviceImportTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListWirelessDeviceImportTasksResponse&gt; ListWirelessDeviceImportTasks2(ListWirelessDeviceImportTasks2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List of import tasks and summary information of onboarding status of devices in each import task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessDeviceImportTaskApi.ListWirelessDeviceImportTasks2(
        new ListWirelessDeviceImportTasks2Request());
    // TODO: Handle 'response' of type ListWirelessDeviceImportTasksResponse
}
catch (ApiException<ListWirelessDeviceImportTasks2Error> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWirelessDeviceImportTasks2Request](src/AmazonIotCore/Requests/WirelessDeviceImportTaskApi/ListWirelessDeviceImportTasks2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListWirelessDeviceImportTasksResponse](src/AmazonIotCore/Models/ListWirelessDeviceImportTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListWirelessDeviceImportTasks2Error](src/AmazonIotCore/Errors/ListWirelessDeviceImportTasks2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartWirelessDeviceImportTaskResponse&gt; StartWirelessDeviceImportTask(StartWirelessDeviceImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Start import task for provisioning Sidewalk devices in bulk using an S3 CSV file.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessDeviceImportTaskApi.StartWirelessDeviceImportTask(
        new StartWirelessDeviceImportTaskRequest());
    // TODO: Handle 'response' of type StartWirelessDeviceImportTaskResponse
}
catch (ApiException<StartWirelessDeviceImportTaskError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartWirelessDeviceImportTaskRequest](src/AmazonIotCore/Requests/WirelessDeviceImportTaskApi/StartWirelessDeviceImportTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartWirelessDeviceImportTaskResponse](src/AmazonIotCore/Models/StartWirelessDeviceImportTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[StartWirelessDeviceImportTaskError](src/AmazonIotCore/Errors/StartWirelessDeviceImportTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateWirelessDeviceImportTask(UpdateWirelessDeviceImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an import task to add more devices to the task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessDeviceImportTaskApi.UpdateWirelessDeviceImportTask(
        new UpdateWirelessDeviceImportTaskRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateWirelessDeviceImportTaskError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWirelessDeviceImportTaskRequest](src/AmazonIotCore/Requests/WirelessDeviceImportTaskApi/UpdateWirelessDeviceImportTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateWirelessDeviceImportTaskError](src/AmazonIotCore/Errors/UpdateWirelessDeviceImportTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WirelessDevices

> Source: [WirelessDevices](src/AmazonIotCore/Api/WirelessDevices.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AssociateWirelessDeviceWithFuotaTask2(AssociateWirelessDeviceWithFuotaTask2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associate a wireless device with a FUOTA task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessDevices.AssociateWirelessDeviceWithFuotaTask2(
        new AssociateWirelessDeviceWithFuotaTask2Request { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AssociateWirelessDeviceWithFuotaTask2Error> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateWirelessDeviceWithFuotaTask2Request](src/AmazonIotCore/Requests/WirelessDevices/AssociateWirelessDeviceWithFuotaTask2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AssociateWirelessDeviceWithFuotaTask2Error](src/AmazonIotCore/Errors/AssociateWirelessDeviceWithFuotaTask2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AssociateWirelessDeviceWithMulticastGroup2(AssociateWirelessDeviceWithMulticastGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a wireless device with a multicast group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessDevices.AssociateWirelessDeviceWithMulticastGroup2(
        new AssociateWirelessDeviceWithMulticastGroup2Request { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AssociateWirelessDeviceWithMulticastGroup2Error> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateWirelessDeviceWithMulticastGroup2Request](src/AmazonIotCore/Requests/WirelessDevices/AssociateWirelessDeviceWithMulticastGroup2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[AssociateWirelessDeviceWithMulticastGroup2Error](src/AmazonIotCore/Errors/AssociateWirelessDeviceWithMulticastGroup2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateWirelessDeviceResponse&gt; CreateWirelessDevice(CreateWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provisions a wireless device.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessDevices.CreateWirelessDevice(new CreateWirelessDeviceRequest());
    // TODO: Handle 'response' of type CreateWirelessDeviceResponse
}
catch (ApiException<CreateWirelessDeviceError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWirelessDeviceRequest](src/AmazonIotCore/Requests/WirelessDevices/CreateWirelessDeviceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateWirelessDeviceResponse](src/AmazonIotCore/Models/CreateWirelessDeviceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateWirelessDeviceError](src/AmazonIotCore/Errors/CreateWirelessDeviceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteWirelessDevice(DeleteWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a wireless device.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessDevices.DeleteWirelessDevice(new DeleteWirelessDeviceRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteWirelessDeviceError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWirelessDeviceRequest](src/AmazonIotCore/Requests/WirelessDevices/DeleteWirelessDeviceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteWirelessDeviceError](src/AmazonIotCore/Errors/DeleteWirelessDeviceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateWirelessDeviceFromFuotaTask(DisassociateWirelessDeviceFromFuotaTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a wireless device from a FUOTA task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessDevices.DisassociateWirelessDeviceFromFuotaTask(
        new DisassociateWirelessDeviceFromFuotaTaskRequest
        {
            Id = "some example string",
            WirelessDeviceId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateWirelessDeviceFromFuotaTaskError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateWirelessDeviceFromFuotaTaskRequest](src/AmazonIotCore/Requests/WirelessDevices/DisassociateWirelessDeviceFromFuotaTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DisassociateWirelessDeviceFromFuotaTaskError](src/AmazonIotCore/Errors/DisassociateWirelessDeviceFromFuotaTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateWirelessDeviceFromMulticastGroup(DisassociateWirelessDeviceFromMulticastGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a wireless device from a multicast group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessDevices.DisassociateWirelessDeviceFromMulticastGroup(
        new DisassociateWirelessDeviceFromMulticastGroupRequest
        {
            Id = "some example string",
            WirelessDeviceId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateWirelessDeviceFromMulticastGroupError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateWirelessDeviceFromMulticastGroupRequest](src/AmazonIotCore/Requests/WirelessDevices/DisassociateWirelessDeviceFromMulticastGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DisassociateWirelessDeviceFromMulticastGroupError](src/AmazonIotCore/Errors/DisassociateWirelessDeviceFromMulticastGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWirelessDeviceResponse&gt; GetWirelessDevice(GetWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a wireless device.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessDevices.GetWirelessDevice(new GetWirelessDeviceRequest
    {
        Identifier = "some example string",
        IdentifierType = IdentifierTypeAwsIoTWirelessDevicesApi.WirelessDeviceId,
    });
    // TODO: Handle 'response' of type GetWirelessDeviceResponse
}
catch (ApiException<GetWirelessDeviceError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWirelessDeviceRequest](src/AmazonIotCore/Requests/WirelessDevices/GetWirelessDeviceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWirelessDeviceResponse](src/AmazonIotCore/Models/GetWirelessDeviceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetWirelessDeviceError](src/AmazonIotCore/Errors/GetWirelessDeviceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListWirelessDevicesResponse&gt; ListWirelessDevices(ListWirelessDevicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the wireless devices registered to your AWS account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessDevices.ListWirelessDevices(new ListWirelessDevicesRequest());
    // TODO: Handle 'response' of type ListWirelessDevicesResponse
}
catch (ApiException<ListWirelessDevicesError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWirelessDevicesRequest](src/AmazonIotCore/Requests/WirelessDevices/ListWirelessDevicesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListWirelessDevicesResponse](src/AmazonIotCore/Models/ListWirelessDevicesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListWirelessDevicesError](src/AmazonIotCore/Errors/ListWirelessDevicesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateWirelessDevice(UpdateWirelessDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates properties of a wireless device.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessDevices.UpdateWirelessDevice(new UpdateWirelessDeviceRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateWirelessDeviceError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWirelessDeviceRequest](src/AmazonIotCore/Requests/WirelessDevices/UpdateWirelessDeviceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateWirelessDeviceError](src/AmazonIotCore/Errors/UpdateWirelessDeviceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WirelessGatewayTaskDefinitions

> Source: [WirelessGatewayTaskDefinitions](src/AmazonIotCore/Api/WirelessGatewayTaskDefinitions.cs)

<details>
<summary><code>Task&lt;CreateWirelessGatewayTaskDefinitionResponse&gt; CreateWirelessGatewayTaskDefinition(CreateWirelessGatewayTaskDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a gateway task definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessGatewayTaskDefinitions.CreateWirelessGatewayTaskDefinition(
        new CreateWirelessGatewayTaskDefinitionRequest());
    // TODO: Handle 'response' of type CreateWirelessGatewayTaskDefinitionResponse
}
catch (ApiException<CreateWirelessGatewayTaskDefinitionError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWirelessGatewayTaskDefinitionRequest](src/AmazonIotCore/Requests/WirelessGatewayTaskDefinitions/CreateWirelessGatewayTaskDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateWirelessGatewayTaskDefinitionResponse](src/AmazonIotCore/Models/CreateWirelessGatewayTaskDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateWirelessGatewayTaskDefinitionError](src/AmazonIotCore/Errors/CreateWirelessGatewayTaskDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteWirelessGatewayTaskDefinition(DeleteWirelessGatewayTaskDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a wireless gateway task definition. Deleting this task definition does not affect tasks that are currently in progress.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessGatewayTaskDefinitions.DeleteWirelessGatewayTaskDefinition(
        new DeleteWirelessGatewayTaskDefinitionRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteWirelessGatewayTaskDefinitionError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWirelessGatewayTaskDefinitionRequest](src/AmazonIotCore/Requests/WirelessGatewayTaskDefinitions/DeleteWirelessGatewayTaskDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteWirelessGatewayTaskDefinitionError](src/AmazonIotCore/Errors/DeleteWirelessGatewayTaskDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWirelessGatewayTaskDefinitionResponse&gt; GetWirelessGatewayTaskDefinition(GetWirelessGatewayTaskDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a wireless gateway task definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessGatewayTaskDefinitions.GetWirelessGatewayTaskDefinition(
        new GetWirelessGatewayTaskDefinitionRequest { Id = "some example string" });
    // TODO: Handle 'response' of type GetWirelessGatewayTaskDefinitionResponse
}
catch (ApiException<GetWirelessGatewayTaskDefinitionError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWirelessGatewayTaskDefinitionRequest](src/AmazonIotCore/Requests/WirelessGatewayTaskDefinitions/GetWirelessGatewayTaskDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWirelessGatewayTaskDefinitionResponse](src/AmazonIotCore/Models/GetWirelessGatewayTaskDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetWirelessGatewayTaskDefinitionError](src/AmazonIotCore/Errors/GetWirelessGatewayTaskDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListWirelessGatewayTaskDefinitionsResponse&gt; ListWirelessGatewayTaskDefinitions(ListWirelessGatewayTaskDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the wireless gateway tasks definitions registered to your AWS account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessGatewayTaskDefinitions.ListWirelessGatewayTaskDefinitions(
        new ListWirelessGatewayTaskDefinitionsRequest());
    // TODO: Handle 'response' of type ListWirelessGatewayTaskDefinitionsResponse
}
catch (ApiException<ListWirelessGatewayTaskDefinitionsError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWirelessGatewayTaskDefinitionsRequest](src/AmazonIotCore/Requests/WirelessGatewayTaskDefinitions/ListWirelessGatewayTaskDefinitionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListWirelessGatewayTaskDefinitionsResponse](src/AmazonIotCore/Models/ListWirelessGatewayTaskDefinitionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListWirelessGatewayTaskDefinitionsError](src/AmazonIotCore/Errors/ListWirelessGatewayTaskDefinitionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WirelessGateways

> Source: [WirelessGateways](src/AmazonIotCore/Api/WirelessGateways.cs)

<details>
<summary><code>Task&lt;CreateWirelessGatewayResponse&gt; CreateWirelessGateway(CreateWirelessGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provisions a wireless gateway. When provisioning a wireless gateway, you might run into duplication errors for the following reasons. If you specify a GatewayEui value that already exists. If you used a ClientRequestToken with the same parameters within the last 10 minutes. To avoid this error, make sure that you use unique identifiers and parameters for each request within the specified time period.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessGateways.CreateWirelessGateway(new CreateWirelessGatewayRequest());
    // TODO: Handle 'response' of type CreateWirelessGatewayResponse
}
catch (ApiException<CreateWirelessGatewayError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWirelessGatewayRequest](src/AmazonIotCore/Requests/WirelessGateways/CreateWirelessGatewayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateWirelessGatewayResponse](src/AmazonIotCore/Models/CreateWirelessGatewayResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[CreateWirelessGatewayError](src/AmazonIotCore/Errors/CreateWirelessGatewayError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteWirelessGateway(DeleteWirelessGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a wireless gateway. When deleting a wireless gateway, you might run into duplication errors for the following reasons. If you specify a GatewayEui value that already exists. If you used a ClientRequestToken with the same parameters within the last 10 minutes. To avoid this error, make sure that you use unique identifiers and parameters for each request within the specified time period.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessGateways.DeleteWirelessGateway(new DeleteWirelessGatewayRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteWirelessGatewayError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWirelessGatewayRequest](src/AmazonIotCore/Requests/WirelessGateways/DeleteWirelessGatewayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[DeleteWirelessGatewayError](src/AmazonIotCore/Errors/DeleteWirelessGatewayError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWirelessGatewayResponse&gt; GetWirelessGateway(GetWirelessGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a wireless gateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessGateways.GetWirelessGateway(new GetWirelessGatewayRequest
    {
        Identifier = "some example string",
        IdentifierType = IdentifierTypeAwsIoTWirelessGatewaysApi.GatewayEui,
    });
    // TODO: Handle 'response' of type GetWirelessGatewayResponse
}
catch (ApiException<GetWirelessGatewayError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWirelessGatewayRequest](src/AmazonIotCore/Requests/WirelessGateways/GetWirelessGatewayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWirelessGatewayResponse](src/AmazonIotCore/Models/GetWirelessGatewayResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[GetWirelessGatewayError](src/AmazonIotCore/Errors/GetWirelessGatewayError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListWirelessGatewaysResponse&gt; ListWirelessGateways(ListWirelessGatewaysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the wireless gateways registered to your AWS account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessGateways.ListWirelessGateways(new ListWirelessGatewaysRequest());
    // TODO: Handle 'response' of type ListWirelessGatewaysResponse
}
catch (ApiException<ListWirelessGatewaysError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWirelessGatewaysRequest](src/AmazonIotCore/Requests/WirelessGateways/ListWirelessGatewaysRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListWirelessGatewaysResponse](src/AmazonIotCore/Models/ListWirelessGatewaysResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[ListWirelessGatewaysError](src/AmazonIotCore/Errors/ListWirelessGatewaysError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateWirelessGateway(UpdateWirelessGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates properties of a wireless gateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WirelessGateways.UpdateWirelessGateway(new UpdateWirelessGatewayRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateWirelessGatewayError> ex)
{
    if (ex.Error.TryGetApiIotwirelessValidationException(out var error))
    {
        // TODO: Handle 'error' of type ApiIotwirelessValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWirelessGatewayRequest](src/AmazonIotCore/Requests/WirelessGateways/UpdateWirelessGatewayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotCore/Core/Exceptions/ApiException.cs)&lt;[UpdateWirelessGatewayError](src/AmazonIotCore/Errors/UpdateWirelessGatewayError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

