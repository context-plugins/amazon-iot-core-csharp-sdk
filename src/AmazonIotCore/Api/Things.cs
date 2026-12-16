using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonIotCore.Core;
using AmazonIotCore.Core.Exceptions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Core.Request;
using AmazonIotCore.Core.Response;
using AmazonIotCore.Errors;
using AmazonIotCore.Models;
using AmazonIotCore.Requests.Things;

namespace AmazonIotCore.Api;

public sealed class Things
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Things(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Wireless Device With Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateWirelessDeviceWithThingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a wireless device with a thing.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AssociateWirelessDeviceWithThing(AssociateWirelessDeviceWithThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-devices/{Id}/thing"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateWirelessDeviceWithThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Wireless Device With Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="AssociateWirelessDeviceWithThingError"/> instance.</returns>
    /// <remarks>
    /// Associates a wireless device with a thing.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateWirelessDeviceWithThingError>> AssociateWirelessDeviceWithThingAsResult(AssociateWirelessDeviceWithThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-devices/{Id}/thing"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateWirelessDeviceWithThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Wireless Gateway With Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateWirelessGatewayWithThingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a wireless gateway with a thing.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AssociateWirelessGatewayWithThing(AssociateWirelessGatewayWithThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-gateways/{Id}/thing"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateWirelessGatewayWithThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Wireless Gateway With Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="AssociateWirelessGatewayWithThingError"/> instance.</returns>
    /// <remarks>
    /// Associates a wireless gateway with a thing.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateWirelessGatewayWithThingError>> AssociateWirelessGatewayWithThingAsResult(AssociateWirelessGatewayWithThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-gateways/{Id}/thing"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateWirelessGatewayWithThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Attach Thing Principal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AttachThingPrincipal2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Attaches the specified principal to the specified thing. A principal can be X.509 certificates, Amazon Cognito identities or federated identities. Requires permission to access the AttachThingPrincipal action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AttachThingPrincipal2(AttachThingPrincipal2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things/{thingName}/principals"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("thingPrincipalType", request.ThingPrincipalType)],
            [
                new HeaderParam("x-amzn-principal", request.XAmznPrincipal),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AttachThingPrincipal2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Attach Thing Principal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="AttachThingPrincipal2Error"/> instance.</returns>
    /// <remarks>
    /// Attaches the specified principal to the specified thing. A principal can be X.509 certificates, Amazon Cognito identities or federated identities. Requires permission to access the AttachThingPrincipal action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AttachThingPrincipal2Error>> AttachThingPrincipal2AsResult(AttachThingPrincipal2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things/{thingName}/principals"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("thingPrincipalType", request.ThingPrincipalType)],
            [
                new HeaderParam("x-amzn-principal", request.XAmznPrincipal),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AttachThingPrincipal2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Job Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelJobExecutionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels the execution of a job for a given thing. Requires permission to access the CancelJobExecution action.
    /// </remarks>
    public Task<string> CancelJobExecution(CancelJobExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things/{thingName}/jobs/{jobId}/cancel"),
            [new TemplateParam("jobId", request.JobId), new TemplateParam("thingName", request.ThingName)],
            [new Param("force", request.Force)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            CancelJobExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Job Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="CancelJobExecutionError"/> instance.</returns>
    /// <remarks>
    /// Cancels the execution of a job for a given thing. Requires permission to access the CancelJobExecution action.
    /// </remarks>
    public Task<ApiResult<string, CancelJobExecutionError>> CancelJobExecutionAsResult(CancelJobExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things/{thingName}/jobs/{jobId}/cancel"),
            [new TemplateParam("jobId", request.JobId), new TemplateParam("thingName", request.ThingName)],
            [new Param("force", request.Force)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            CancelJobExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateThingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateThingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a thing record in the registry. If this call is made multiple times using the same thing name and configuration, the call will succeed. If this call is made with the same thing name but different configuration a ResourceAlreadyExistsException is thrown. This is a control plane operation. See Authorization for information about authorizing control plane actions. Requires permission to access the CreateThing action.
    /// </remarks>
    public Task<CreateThingResponse> CreateThing(CreateThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things/{thingName}"),
            [new TemplateParam("thingName", request.ThingName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateThingResponse>(),
            CreateThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateThingResponse"/> of <see cref="CreateThingError"/> instance.</returns>
    /// <remarks>
    /// Creates a thing record in the registry. If this call is made multiple times using the same thing name and configuration, the call will succeed. If this call is made with the same thing name but different configuration a ResourceAlreadyExistsException is thrown. This is a control plane operation. See Authorization for information about authorizing control plane actions. Requires permission to access the CreateThing action.
    /// </remarks>
    public Task<ApiResult<CreateThingResponse, CreateThingError>> CreateThingAsResult(CreateThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things/{thingName}"),
            [new TemplateParam("thingName", request.ThingName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateThingResponse>(),
            CreateThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Job Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteJobExecutionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a job execution. Requires permission to access the DeleteJobExecution action.
    /// </remarks>
    public Task<string> DeleteJobExecution(DeleteJobExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things/{thingName}/jobs/{jobId}/executionNumber/{executionNumber}"),
            [
                new TemplateParam("jobId", request.JobId),
                new TemplateParam("thingName", request.ThingName),
                new TemplateParam("executionNumber", request.ExecutionNumber),
            ],
            [new Param("force", request.Force), new Param("namespaceId", request.NamespaceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteJobExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Job Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteJobExecutionError"/> instance.</returns>
    /// <remarks>
    /// Deletes a job execution. Requires permission to access the DeleteJobExecution action.
    /// </remarks>
    public Task<ApiResult<string, DeleteJobExecutionError>> DeleteJobExecutionAsResult(DeleteJobExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things/{thingName}/jobs/{jobId}/executionNumber/{executionNumber}"),
            [
                new TemplateParam("jobId", request.JobId),
                new TemplateParam("thingName", request.ThingName),
                new TemplateParam("executionNumber", request.ExecutionNumber),
            ],
            [new Param("force", request.Force), new Param("namespaceId", request.NamespaceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteJobExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteThingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified thing. Returns successfully with no error if the deletion is successful or you specify a thing that doesn't exist. Requires permission to access the DeleteThing action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteThing(DeleteThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things/{thingName}"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("expectedVersion", request.ExpectedVersion)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteThingError"/> instance.</returns>
    /// <remarks>
    /// Deletes the specified thing. Returns successfully with no error if the deletion is successful or you specify a thing that doesn't exist. Requires permission to access the DeleteThing action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteThingError>> DeleteThingAsResult(DeleteThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things/{thingName}"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("expectedVersion", request.ExpectedVersion)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Job Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeJobExecutionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeJobExecution2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes a job execution. Requires permission to access the DescribeJobExecution action.
    /// </remarks>
    public Task<DescribeJobExecutionResponse> DescribeJobExecution2(DescribeJobExecution2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things/{thingName}/jobs/{jobId}"),
            [new TemplateParam("jobId", request.JobId), new TemplateParam("thingName", request.ThingName)],
            [new Param("executionNumber", request.ExecutionNumber)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeJobExecutionResponse>(),
            DescribeJobExecution2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Job Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeJobExecutionResponse"/> of <see cref="DescribeJobExecution2Error"/> instance.</returns>
    /// <remarks>
    /// Describes a job execution. Requires permission to access the DescribeJobExecution action.
    /// </remarks>
    public Task<ApiResult<DescribeJobExecutionResponse, DescribeJobExecution2Error>> DescribeJobExecution2AsResult(DescribeJobExecution2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things/{thingName}/jobs/{jobId}"),
            [new TemplateParam("jobId", request.JobId), new TemplateParam("thingName", request.ThingName)],
            [new Param("executionNumber", request.ExecutionNumber)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeJobExecutionResponse>(),
            DescribeJobExecution2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeThingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeThingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about the specified thing. Requires permission to access the DescribeThing action.
    /// </remarks>
    public Task<DescribeThingResponse> DescribeThing(DescribeThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things/{thingName}"),
            [new TemplateParam("thingName", request.ThingName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeThingResponse>(),
            DescribeThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeThingResponse"/> of <see cref="DescribeThingError"/> instance.</returns>
    /// <remarks>
    /// Gets information about the specified thing. Requires permission to access the DescribeThing action.
    /// </remarks>
    public Task<ApiResult<DescribeThingResponse, DescribeThingError>> DescribeThingAsResult(DescribeThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things/{thingName}"),
            [new TemplateParam("thingName", request.ThingName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeThingResponse>(),
            DescribeThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Detach Thing Principal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DetachThingPrincipal2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Detaches the specified principal from the specified thing. A principal can be X.509 certificates, IAM users, groups, and roles, Amazon Cognito identities or federated identities. This call is asynchronous. It might take several seconds for the detachment to propagate. Requires permission to access the DetachThingPrincipal action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DetachThingPrincipal2(DetachThingPrincipal2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things/{thingName}/principals"),
            [new TemplateParam("thingName", request.ThingName)],
            [],
            [
                new HeaderParam("x-amzn-principal", request.XAmznPrincipal),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DetachThingPrincipal2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Detach Thing Principal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DetachThingPrincipal2Error"/> instance.</returns>
    /// <remarks>
    /// Detaches the specified principal from the specified thing. A principal can be X.509 certificates, IAM users, groups, and roles, Amazon Cognito identities or federated identities. This call is asynchronous. It might take several seconds for the detachment to propagate. Requires permission to access the DetachThingPrincipal action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DetachThingPrincipal2Error>> DetachThingPrincipal2AsResult(DetachThingPrincipal2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things/{thingName}/principals"),
            [new TemplateParam("thingName", request.ThingName)],
            [],
            [
                new HeaderParam("x-amzn-principal", request.XAmznPrincipal),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DetachThingPrincipal2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Wireless Device From Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateWirelessDeviceFromThingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a wireless device from its currently associated thing.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DisassociateWirelessDeviceFromThing(DisassociateWirelessDeviceFromThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-devices/{Id}/thing"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateWirelessDeviceFromThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Wireless Device From Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DisassociateWirelessDeviceFromThingError"/> instance.</returns>
    /// <remarks>
    /// Disassociates a wireless device from its currently associated thing.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateWirelessDeviceFromThingError>> DisassociateWirelessDeviceFromThingAsResult(DisassociateWirelessDeviceFromThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-devices/{Id}/thing"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateWirelessDeviceFromThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Wireless Gateway From Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateWirelessGatewayFromThingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a wireless gateway from its currently associated thing.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DisassociateWirelessGatewayFromThing(DisassociateWirelessGatewayFromThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-gateways/{Id}/thing"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateWirelessGatewayFromThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Wireless Gateway From Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DisassociateWirelessGatewayFromThingError"/> instance.</returns>
    /// <remarks>
    /// Disassociates a wireless gateway from its currently associated thing.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateWirelessGatewayFromThingError>> DisassociateWirelessGatewayFromThingAsResult(DisassociateWirelessGatewayFromThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-gateways/{Id}/thing"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateWirelessGatewayFromThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Job Executions For Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListJobExecutionsForJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListJobExecutionsForJob2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the job executions for a job. Requires permission to access the ListJobExecutionsForJob action.
    /// </remarks>
    public Task<ListJobExecutionsForJobResponse> ListJobExecutionsForJob2(ListJobExecutionsForJob2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/jobs/{jobId}/things"),
            [new TemplateParam("jobId", request.JobId)],
            [
                new Param("status", request.Status),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobExecutionsForJobResponse>(),
            ListJobExecutionsForJob2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Job Executions For Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListJobExecutionsForJobResponse"/> of <see cref="ListJobExecutionsForJob2Error"/> instance.</returns>
    /// <remarks>
    /// Lists the job executions for a job. Requires permission to access the ListJobExecutionsForJob action.
    /// </remarks>
    public Task<ApiResult<ListJobExecutionsForJobResponse, ListJobExecutionsForJob2Error>> ListJobExecutionsForJob2AsResult(ListJobExecutionsForJob2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/jobs/{jobId}/things"),
            [new TemplateParam("jobId", request.JobId)],
            [
                new Param("status", request.Status),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobExecutionsForJobResponse>(),
            ListJobExecutionsForJob2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Job Executions For Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListJobExecutionsForThingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListJobExecutionsForThing2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the job executions for the specified thing. Requires permission to access the ListJobExecutionsForThing action.
    /// </remarks>
    public Task<ListJobExecutionsForThingResponse> ListJobExecutionsForThing2(ListJobExecutionsForThing2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things/{thingName}/jobs"),
            [new TemplateParam("thingName", request.ThingName)],
            [
                new Param("status", request.Status),
                new Param("namespaceId", request.NamespaceId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("jobId", request.JobId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobExecutionsForThingResponse>(),
            ListJobExecutionsForThing2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Job Executions For Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListJobExecutionsForThingResponse"/> of <see cref="ListJobExecutionsForThing2Error"/> instance.</returns>
    /// <remarks>
    /// Lists the job executions for the specified thing. Requires permission to access the ListJobExecutionsForThing action.
    /// </remarks>
    public Task<ApiResult<ListJobExecutionsForThingResponse, ListJobExecutionsForThing2Error>> ListJobExecutionsForThing2AsResult(ListJobExecutionsForThing2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things/{thingName}/jobs"),
            [new TemplateParam("thingName", request.ThingName)],
            [
                new Param("status", request.Status),
                new Param("namespaceId", request.NamespaceId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("jobId", request.JobId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobExecutionsForThingResponse>(),
            ListJobExecutionsForThing2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Thing Groups For Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListThingGroupsForThingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListThingGroupsForThing2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List the thing groups to which the specified thing belongs. Requires permission to access the ListThingGroupsForThing action.
    /// </remarks>
    public Task<ListThingGroupsForThingResponse> ListThingGroupsForThing2(ListThingGroupsForThing2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things/{thingName}/thing-groups"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingGroupsForThingResponse>(),
            ListThingGroupsForThing2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Thing Groups For Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListThingGroupsForThingResponse"/> of <see cref="ListThingGroupsForThing2Error"/> instance.</returns>
    /// <remarks>
    /// List the thing groups to which the specified thing belongs. Requires permission to access the ListThingGroupsForThing action.
    /// </remarks>
    public Task<ApiResult<ListThingGroupsForThingResponse, ListThingGroupsForThing2Error>> ListThingGroupsForThing2AsResult(ListThingGroupsForThing2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things/{thingName}/thing-groups"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingGroupsForThingResponse>(),
            ListThingGroupsForThing2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Thing Principals
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListThingPrincipalsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListThingPrincipals2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the principals associated with the specified thing. A principal can be X.509 certificates, IAM users, groups, and roles, Amazon Cognito identities or federated identities. Requires permission to access the ListThingPrincipals action.
    /// </remarks>
    public Task<ListThingPrincipalsResponse> ListThingPrincipals2(ListThingPrincipals2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things/{thingName}/principals"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingPrincipalsResponse>(),
            ListThingPrincipals2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Thing Principals
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListThingPrincipalsResponse"/> of <see cref="ListThingPrincipals2Error"/> instance.</returns>
    /// <remarks>
    /// Lists the principals associated with the specified thing. A principal can be X.509 certificates, IAM users, groups, and roles, Amazon Cognito identities or federated identities. Requires permission to access the ListThingPrincipals action.
    /// </remarks>
    public Task<ApiResult<ListThingPrincipalsResponse, ListThingPrincipals2Error>> ListThingPrincipals2AsResult(ListThingPrincipals2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things/{thingName}/principals"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingPrincipalsResponse>(),
            ListThingPrincipals2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Things
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListThingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListThingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists your things. Use the attributeName and attributeValue parameters to filter your things. For example, calling ListThings with attributeName=Color and attributeValue=Red retrieves all things in the registry that contain an attribute Color with the value Red. For more information, see List Things from the Amazon Web Services IoT Core Developer Guide. Requires permission to access the ListThings action. You will not be charged for calling this API if an Access denied error is returned. You will also not be charged if no attributes or pagination token was provided in request and no pagination token and no results were returned.
    /// </remarks>
    public Task<ListThingsResponse> ListThings(ListThingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("attributeName", request.AttributeName),
                new Param("attributeValue", request.AttributeValue),
                new Param("thingTypeName", request.ThingTypeName),
                new Param("usePrefixAttributeValue", request.UsePrefixAttributeValue),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingsResponse>(),
            ListThingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Things
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListThingsResponse"/> of <see cref="ListThingsError"/> instance.</returns>
    /// <remarks>
    /// Lists your things. Use the attributeName and attributeValue parameters to filter your things. For example, calling ListThings with attributeName=Color and attributeValue=Red retrieves all things in the registry that contain an attribute Color with the value Red. For more information, see List Things from the Amazon Web Services IoT Core Developer Guide. Requires permission to access the ListThings action. You will not be charged for calling this API if an Access denied error is returned. You will also not be charged if no attributes or pagination token was provided in request and no pagination token and no results were returned.
    /// </remarks>
    public Task<ApiResult<ListThingsResponse, ListThingsError>> ListThingsAsResult(ListThingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("attributeName", request.AttributeName),
                new Param("attributeValue", request.AttributeValue),
                new Param("thingTypeName", request.ThingTypeName),
                new Param("usePrefixAttributeValue", request.UsePrefixAttributeValue),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingsResponse>(),
            ListThingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Things In Billing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListThingsInBillingGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListThingsInBillingGroup2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the things you have added to the given billing group. Requires permission to access the ListThingsInBillingGroup action.
    /// </remarks>
    public Task<ListThingsInBillingGroupResponse> ListThingsInBillingGroup2(ListThingsInBillingGroup2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/billing-groups/{billingGroupName}/things"),
            [new TemplateParam("billingGroupName", request.BillingGroupName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingsInBillingGroupResponse>(),
            ListThingsInBillingGroup2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Things In Billing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListThingsInBillingGroupResponse"/> of <see cref="ListThingsInBillingGroup2Error"/> instance.</returns>
    /// <remarks>
    /// Lists the things you have added to the given billing group. Requires permission to access the ListThingsInBillingGroup action.
    /// </remarks>
    public Task<ApiResult<ListThingsInBillingGroupResponse, ListThingsInBillingGroup2Error>> ListThingsInBillingGroup2AsResult(ListThingsInBillingGroup2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/billing-groups/{billingGroupName}/things"),
            [new TemplateParam("billingGroupName", request.BillingGroupName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingsInBillingGroupResponse>(),
            ListThingsInBillingGroup2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Things In Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListThingsInThingGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListThingsInThingGroup2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the things in the specified group. Requires permission to access the ListThingsInThingGroup action.
    /// </remarks>
    public Task<ListThingsInThingGroupResponse> ListThingsInThingGroup2(ListThingsInThingGroup2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-groups/{thingGroupName}/things"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
            [
                new Param("recursive", request.Recursive),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingsInThingGroupResponse>(),
            ListThingsInThingGroup2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Things In Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListThingsInThingGroupResponse"/> of <see cref="ListThingsInThingGroup2Error"/> instance.</returns>
    /// <remarks>
    /// Lists the things in the specified group. Requires permission to access the ListThingsInThingGroup action.
    /// </remarks>
    public Task<ApiResult<ListThingsInThingGroupResponse, ListThingsInThingGroup2Error>> ListThingsInThingGroup2AsResult(ListThingsInThingGroup2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/thing-groups/{thingGroupName}/things"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
            [
                new Param("recursive", request.Recursive),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingsInThingGroupResponse>(),
            ListThingsInThingGroup2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RegisterThingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RegisterThingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provisions a thing in the device registry. RegisterThing calls other IoT control plane APIs. These calls might exceed your account level IoT Throttling Limits and cause throttle errors. Please contact Amazon Web Services Customer Support to raise your throttling limits if necessary. Requires permission to access the RegisterThing action.
    /// </remarks>
    public Task<RegisterThingResponse> RegisterThing(RegisterThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RegisterThingResponse>(),
            RegisterThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RegisterThingResponse"/> of <see cref="RegisterThingError"/> instance.</returns>
    /// <remarks>
    /// Provisions a thing in the device registry. RegisterThing calls other IoT control plane APIs. These calls might exceed your account level IoT Throttling Limits and cause throttle errors. Please contact Amazon Web Services Customer Support to raise your throttling limits if necessary. Requires permission to access the RegisterThing action.
    /// </remarks>
    public Task<ApiResult<RegisterThingResponse, RegisterThingError>> RegisterThingAsResult(RegisterThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RegisterThingResponse>(),
            RegisterThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateThingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the data for a thing. Requires permission to access the UpdateThing action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateThing(UpdateThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things/{thingName}"),
            [new TemplateParam("thingName", request.ThingName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateThingError"/> instance.</returns>
    /// <remarks>
    /// Updates the data for a thing. Requires permission to access the UpdateThing action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateThingError>> UpdateThingAsResult(UpdateThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things/{thingName}"),
            [new TemplateParam("thingName", request.ThingName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
