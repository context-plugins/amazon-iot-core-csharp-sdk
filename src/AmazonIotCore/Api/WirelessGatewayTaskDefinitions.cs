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
using AmazonIotCore.Requests.WirelessGatewayTaskDefinitions;

namespace AmazonIotCore.Api;

public sealed class WirelessGatewayTaskDefinitions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal WirelessGatewayTaskDefinitions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Wireless Gateway Task Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateWirelessGatewayTaskDefinitionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateWirelessGatewayTaskDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a gateway task definition.
    /// </remarks>
    public Task<CreateWirelessGatewayTaskDefinitionResponse> CreateWirelessGatewayTaskDefinition(CreateWirelessGatewayTaskDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-gateway-task-definitions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateWirelessGatewayTaskDefinitionResponse>(),
            CreateWirelessGatewayTaskDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Wireless Gateway Task Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateWirelessGatewayTaskDefinitionResponse"/> of <see cref="CreateWirelessGatewayTaskDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Creates a gateway task definition.
    /// </remarks>
    public Task<ApiResult<CreateWirelessGatewayTaskDefinitionResponse, CreateWirelessGatewayTaskDefinitionError>> CreateWirelessGatewayTaskDefinitionAsResult(CreateWirelessGatewayTaskDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-gateway-task-definitions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateWirelessGatewayTaskDefinitionResponse>(),
            CreateWirelessGatewayTaskDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Wireless Gateway Task Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteWirelessGatewayTaskDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a wireless gateway task definition. Deleting this task definition does not affect tasks that are currently in progress.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteWirelessGatewayTaskDefinition(DeleteWirelessGatewayTaskDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-gateway-task-definitions/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteWirelessGatewayTaskDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Wireless Gateway Task Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteWirelessGatewayTaskDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Deletes a wireless gateway task definition. Deleting this task definition does not affect tasks that are currently in progress.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteWirelessGatewayTaskDefinitionError>> DeleteWirelessGatewayTaskDefinitionAsResult(DeleteWirelessGatewayTaskDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-gateway-task-definitions/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteWirelessGatewayTaskDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Wireless Gateway Task Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetWirelessGatewayTaskDefinitionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWirelessGatewayTaskDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a wireless gateway task definition.
    /// </remarks>
    public Task<GetWirelessGatewayTaskDefinitionResponse> GetWirelessGatewayTaskDefinition(GetWirelessGatewayTaskDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-gateway-task-definitions/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWirelessGatewayTaskDefinitionResponse>(),
            GetWirelessGatewayTaskDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Wireless Gateway Task Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetWirelessGatewayTaskDefinitionResponse"/> of <see cref="GetWirelessGatewayTaskDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Gets information about a wireless gateway task definition.
    /// </remarks>
    public Task<ApiResult<GetWirelessGatewayTaskDefinitionResponse, GetWirelessGatewayTaskDefinitionError>> GetWirelessGatewayTaskDefinitionAsResult(GetWirelessGatewayTaskDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-gateway-task-definitions/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWirelessGatewayTaskDefinitionResponse>(),
            GetWirelessGatewayTaskDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Wireless Gateway Task Definitions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListWirelessGatewayTaskDefinitionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWirelessGatewayTaskDefinitionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List the wireless gateway tasks definitions registered to your AWS account.
    /// </remarks>
    public Task<ListWirelessGatewayTaskDefinitionsResponse> ListWirelessGatewayTaskDefinitions(ListWirelessGatewayTaskDefinitionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-gateway-task-definitions"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("taskDefinitionType", request.TaskDefinitionType),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListWirelessGatewayTaskDefinitionsResponse>(),
            ListWirelessGatewayTaskDefinitionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Wireless Gateway Task Definitions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListWirelessGatewayTaskDefinitionsResponse"/> of <see cref="ListWirelessGatewayTaskDefinitionsError"/> instance.</returns>
    /// <remarks>
    /// List the wireless gateway tasks definitions registered to your AWS account.
    /// </remarks>
    public Task<ApiResult<ListWirelessGatewayTaskDefinitionsResponse, ListWirelessGatewayTaskDefinitionsError>> ListWirelessGatewayTaskDefinitionsAsResult(ListWirelessGatewayTaskDefinitionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-gateway-task-definitions"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("taskDefinitionType", request.TaskDefinitionType),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListWirelessGatewayTaskDefinitionsResponse>(),
            ListWirelessGatewayTaskDefinitionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
