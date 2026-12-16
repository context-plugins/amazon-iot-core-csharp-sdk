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
using AmazonIotCore.Requests.DynamicThingGroups;

namespace AmazonIotCore.Api;

public sealed class DynamicThingGroups
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DynamicThingGroups(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Dynamic Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDynamicThingGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDynamicThingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a dynamic thing group. Requires permission to access the CreateDynamicThingGroup action.
    /// </remarks>
    public Task<CreateDynamicThingGroupResponse> CreateDynamicThingGroup(CreateDynamicThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dynamic-thing-groups/{thingGroupName}"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDynamicThingGroupResponse>(),
            CreateDynamicThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Dynamic Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDynamicThingGroupResponse"/> of <see cref="CreateDynamicThingGroupError"/> instance.</returns>
    /// <remarks>
    /// Creates a dynamic thing group. Requires permission to access the CreateDynamicThingGroup action.
    /// </remarks>
    public Task<ApiResult<CreateDynamicThingGroupResponse, CreateDynamicThingGroupError>> CreateDynamicThingGroupAsResult(CreateDynamicThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/dynamic-thing-groups/{thingGroupName}"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDynamicThingGroupResponse>(),
            CreateDynamicThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Dynamic Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDynamicThingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a dynamic thing group. Requires permission to access the DeleteDynamicThingGroup action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteDynamicThingGroup(DeleteDynamicThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dynamic-thing-groups/{thingGroupName}"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
            [new Param("expectedVersion", request.ExpectedVersion)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteDynamicThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Dynamic Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteDynamicThingGroupError"/> instance.</returns>
    /// <remarks>
    /// Deletes a dynamic thing group. Requires permission to access the DeleteDynamicThingGroup action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteDynamicThingGroupError>> DeleteDynamicThingGroupAsResult(DeleteDynamicThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/dynamic-thing-groups/{thingGroupName}"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
            [new Param("expectedVersion", request.ExpectedVersion)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteDynamicThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Dynamic Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateDynamicThingGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDynamicThingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a dynamic thing group. Requires permission to access the UpdateDynamicThingGroup action.
    /// </remarks>
    public Task<UpdateDynamicThingGroupResponse> UpdateDynamicThingGroup(UpdateDynamicThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dynamic-thing-groups/{thingGroupName}"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDynamicThingGroupResponse>(),
            UpdateDynamicThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Dynamic Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateDynamicThingGroupResponse"/> of <see cref="UpdateDynamicThingGroupError"/> instance.</returns>
    /// <remarks>
    /// Updates a dynamic thing group. Requires permission to access the UpdateDynamicThingGroup action.
    /// </remarks>
    public Task<ApiResult<UpdateDynamicThingGroupResponse, UpdateDynamicThingGroupError>> UpdateDynamicThingGroupAsResult(UpdateDynamicThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/dynamic-thing-groups/{thingGroupName}"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDynamicThingGroupResponse>(),
            UpdateDynamicThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
