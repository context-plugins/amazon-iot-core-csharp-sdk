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
using AmazonIotCore.Requests.ThingGroups;

namespace AmazonIotCore.Api;

public sealed class ThingGroups
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ThingGroups(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add Thing To Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddThingToThingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds a thing to a thing group. Requires permission to access the AddThingToThingGroup action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AddThingToThingGroup(AddThingToThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-groups/addThingToThingGroup"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AddThingToThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Thing To Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="AddThingToThingGroupError"/> instance.</returns>
    /// <remarks>
    /// Adds a thing to a thing group. Requires permission to access the AddThingToThingGroup action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AddThingToThingGroupError>> AddThingToThingGroupAsResult(AddThingToThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/thing-groups/addThingToThingGroup"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AddThingToThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateThingGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateThingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a thing group. This is a control plane operation. See Authorization for information about authorizing control plane actions. If the ThingGroup that you create has the exact same attributes as an existing ThingGroup, you will get a 200 success response. Requires permission to access the CreateThingGroup action.
    /// </remarks>
    public Task<CreateThingGroupResponse> CreateThingGroup(CreateThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-groups/{thingGroupName}"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateThingGroupResponse>(),
            CreateThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateThingGroupResponse"/> of <see cref="CreateThingGroupError"/> instance.</returns>
    /// <remarks>
    /// Create a thing group. This is a control plane operation. See Authorization for information about authorizing control plane actions. If the ThingGroup that you create has the exact same attributes as an existing ThingGroup, you will get a 200 success response. Requires permission to access the CreateThingGroup action.
    /// </remarks>
    public Task<ApiResult<CreateThingGroupResponse, CreateThingGroupError>> CreateThingGroupAsResult(CreateThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/thing-groups/{thingGroupName}"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateThingGroupResponse>(),
            CreateThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteThingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a thing group. Requires permission to access the DeleteThingGroup action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteThingGroup(DeleteThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-groups/{thingGroupName}"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
            [new Param("expectedVersion", request.ExpectedVersion)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteThingGroupError"/> instance.</returns>
    /// <remarks>
    /// Deletes a thing group. Requires permission to access the DeleteThingGroup action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteThingGroupError>> DeleteThingGroupAsResult(DeleteThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/thing-groups/{thingGroupName}"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
            [new Param("expectedVersion", request.ExpectedVersion)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeThingGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeThingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describe a thing group. Requires permission to access the DescribeThingGroup action.
    /// </remarks>
    public Task<DescribeThingGroupResponse> DescribeThingGroup(DescribeThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-groups/{thingGroupName}"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeThingGroupResponse>(),
            DescribeThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeThingGroupResponse"/> of <see cref="DescribeThingGroupError"/> instance.</returns>
    /// <remarks>
    /// Describe a thing group. Requires permission to access the DescribeThingGroup action.
    /// </remarks>
    public Task<ApiResult<DescribeThingGroupResponse, DescribeThingGroupError>> DescribeThingGroupAsResult(DescribeThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/thing-groups/{thingGroupName}"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeThingGroupResponse>(),
            DescribeThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Thing Groups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListThingGroupsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListThingGroupsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List the thing groups in your account. Requires permission to access the ListThingGroups action.
    /// </remarks>
    public Task<ListThingGroupsResponse> ListThingGroups(ListThingGroupsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-groups"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("parentGroup", request.ParentGroup),
                new Param("namePrefixFilter", request.NamePrefixFilter),
                new Param("recursive", request.Recursive),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingGroupsResponse>(),
            ListThingGroupsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Thing Groups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListThingGroupsResponse"/> of <see cref="ListThingGroupsError"/> instance.</returns>
    /// <remarks>
    /// List the thing groups in your account. Requires permission to access the ListThingGroups action.
    /// </remarks>
    public Task<ApiResult<ListThingGroupsResponse, ListThingGroupsError>> ListThingGroupsAsResult(ListThingGroupsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/thing-groups"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("parentGroup", request.ParentGroup),
                new Param("namePrefixFilter", request.NamePrefixFilter),
                new Param("recursive", request.Recursive),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingGroupsResponse>(),
            ListThingGroupsError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListThingGroupsForThingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List the thing groups to which the specified thing belongs. Requires permission to access the ListThingGroupsForThing action.
    /// </remarks>
    public Task<ListThingGroupsForThingResponse> ListThingGroupsForThing(ListThingGroupsForThingRequest request,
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
            ListThingGroupsForThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Thing Groups For Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListThingGroupsForThingResponse"/> of <see cref="ListThingGroupsForThingError"/> instance.</returns>
    /// <remarks>
    /// List the thing groups to which the specified thing belongs. Requires permission to access the ListThingGroupsForThing action.
    /// </remarks>
    public Task<ApiResult<ListThingGroupsForThingResponse, ListThingGroupsForThingError>> ListThingGroupsForThingAsResult(ListThingGroupsForThingRequest request,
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
            ListThingGroupsForThingError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListThingsInThingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the things in the specified group. Requires permission to access the ListThingsInThingGroup action.
    /// </remarks>
    public Task<ListThingsInThingGroupResponse> ListThingsInThingGroup(ListThingsInThingGroupRequest request,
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
            ListThingsInThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Things In Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListThingsInThingGroupResponse"/> of <see cref="ListThingsInThingGroupError"/> instance.</returns>
    /// <remarks>
    /// Lists the things in the specified group. Requires permission to access the ListThingsInThingGroup action.
    /// </remarks>
    public Task<ApiResult<ListThingsInThingGroupResponse, ListThingsInThingGroupError>> ListThingsInThingGroupAsResult(ListThingsInThingGroupRequest request,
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
            ListThingsInThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Thing From Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveThingFromThingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove the specified thing from the specified group. You must specify either a thingGroupArn or a thingGroupName to identify the thing group and either a thingArn or a thingName to identify the thing to remove from the thing group. Requires permission to access the RemoveThingFromThingGroup action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> RemoveThingFromThingGroup(RemoveThingFromThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-groups/removeThingFromThingGroup"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RemoveThingFromThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Thing From Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="RemoveThingFromThingGroupError"/> instance.</returns>
    /// <remarks>
    /// Remove the specified thing from the specified group. You must specify either a thingGroupArn or a thingGroupName to identify the thing group and either a thingArn or a thingName to identify the thing to remove from the thing group. Requires permission to access the RemoveThingFromThingGroup action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, RemoveThingFromThingGroupError>> RemoveThingFromThingGroupAsResult(RemoveThingFromThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/thing-groups/removeThingFromThingGroup"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RemoveThingFromThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateThingGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateThingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a thing group. Requires permission to access the UpdateThingGroup action.
    /// </remarks>
    public Task<UpdateThingGroupResponse> UpdateThingGroup(UpdateThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-groups/{thingGroupName}"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateThingGroupResponse>(),
            UpdateThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Thing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateThingGroupResponse"/> of <see cref="UpdateThingGroupError"/> instance.</returns>
    /// <remarks>
    /// Update a thing group. Requires permission to access the UpdateThingGroup action.
    /// </remarks>
    public Task<ApiResult<UpdateThingGroupResponse, UpdateThingGroupError>> UpdateThingGroupAsResult(UpdateThingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/thing-groups/{thingGroupName}"),
            [new TemplateParam("thingGroupName", request.ThingGroupName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateThingGroupResponse>(),
            UpdateThingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Thing Groups For Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateThingGroupsForThingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the groups to which the thing belongs. Requires permission to access the UpdateThingGroupsForThing action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateThingGroupsForThing(UpdateThingGroupsForThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-groups/updateThingGroupsForThing"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateThingGroupsForThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Thing Groups For Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateThingGroupsForThingError"/> instance.</returns>
    /// <remarks>
    /// Updates the groups to which the thing belongs. Requires permission to access the UpdateThingGroupsForThing action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateThingGroupsForThingError>> UpdateThingGroupsForThingAsResult(UpdateThingGroupsForThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/thing-groups/updateThingGroupsForThing"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateThingGroupsForThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
