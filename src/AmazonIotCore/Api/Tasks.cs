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
using AmazonIotCore.Requests.Tasks;

namespace AmazonIotCore.Api;

public sealed class Tasks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Tasks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Wireless Gateway Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateWirelessGatewayTaskResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateWirelessGatewayTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a task for a wireless gateway.
    /// </remarks>
    public Task<CreateWirelessGatewayTaskResponse> CreateWirelessGatewayTask(CreateWirelessGatewayTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-gateways/{Id}/tasks"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateWirelessGatewayTaskResponse>(),
            CreateWirelessGatewayTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Wireless Gateway Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateWirelessGatewayTaskResponse"/> of <see cref="CreateWirelessGatewayTaskError"/> instance.</returns>
    /// <remarks>
    /// Creates a task for a wireless gateway.
    /// </remarks>
    public Task<ApiResult<CreateWirelessGatewayTaskResponse, CreateWirelessGatewayTaskError>> CreateWirelessGatewayTaskAsResult(CreateWirelessGatewayTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-gateways/{Id}/tasks"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateWirelessGatewayTaskResponse>(),
            CreateWirelessGatewayTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Wireless Gateway Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteWirelessGatewayTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a wireless gateway task.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteWirelessGatewayTask(DeleteWirelessGatewayTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-gateways/{Id}/tasks"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteWirelessGatewayTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Wireless Gateway Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteWirelessGatewayTaskError"/> instance.</returns>
    /// <remarks>
    /// Deletes a wireless gateway task.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteWirelessGatewayTaskError>> DeleteWirelessGatewayTaskAsResult(DeleteWirelessGatewayTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-gateways/{Id}/tasks"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteWirelessGatewayTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Wireless Gateway Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetWirelessGatewayTaskResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWirelessGatewayTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a wireless gateway task.
    /// </remarks>
    public Task<GetWirelessGatewayTaskResponse> GetWirelessGatewayTask(GetWirelessGatewayTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-gateways/{Id}/tasks"),
            [new TemplateParam("Id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWirelessGatewayTaskResponse>(),
            GetWirelessGatewayTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Wireless Gateway Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetWirelessGatewayTaskResponse"/> of <see cref="GetWirelessGatewayTaskError"/> instance.</returns>
    /// <remarks>
    /// Gets information about a wireless gateway task.
    /// </remarks>
    public Task<ApiResult<GetWirelessGatewayTaskResponse, GetWirelessGatewayTaskError>> GetWirelessGatewayTaskAsResult(GetWirelessGatewayTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-gateways/{Id}/tasks"),
            [new TemplateParam("Id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWirelessGatewayTaskResponse>(),
            GetWirelessGatewayTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
