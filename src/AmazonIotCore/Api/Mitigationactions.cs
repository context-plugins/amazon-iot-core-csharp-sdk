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
using AmazonIotCore.Requests.Mitigationactions;

namespace AmazonIotCore.Api;

public sealed class Mitigationactions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Mitigationactions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Mitigation Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateMitigationActionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateMitigationActionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Defines an action that can be applied to audit findings by using StartAuditMitigationActionsTask. Only certain types of mitigation actions can be applied to specific check names. For more information, see Mitigation actions. Each mitigation action can apply only one type of change. Requires permission to access the CreateMitigationAction action.
    /// </remarks>
    public Task<CreateMitigationActionResponse> CreateMitigationAction(CreateMitigationActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mitigationactions/actions/{actionName}"),
            [new TemplateParam("actionName", request.ActionName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateMitigationActionResponse>(),
            CreateMitigationActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Mitigation Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateMitigationActionResponse"/> of <see cref="CreateMitigationActionError"/> instance.</returns>
    /// <remarks>
    /// Defines an action that can be applied to audit findings by using StartAuditMitigationActionsTask. Only certain types of mitigation actions can be applied to specific check names. For more information, see Mitigation actions. Each mitigation action can apply only one type of change. Requires permission to access the CreateMitigationAction action.
    /// </remarks>
    public Task<ApiResult<CreateMitigationActionResponse, CreateMitigationActionError>> CreateMitigationActionAsResult(CreateMitigationActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/mitigationactions/actions/{actionName}"),
            [new TemplateParam("actionName", request.ActionName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateMitigationActionResponse>(),
            CreateMitigationActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Mitigation Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteMitigationActionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a defined mitigation action from your Amazon Web Services accounts. Requires permission to access the DeleteMitigationAction action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteMitigationAction(DeleteMitigationActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mitigationactions/actions/{actionName}"),
            [new TemplateParam("actionName", request.ActionName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteMitigationActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Mitigation Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteMitigationActionError"/> instance.</returns>
    /// <remarks>
    /// Deletes a defined mitigation action from your Amazon Web Services accounts. Requires permission to access the DeleteMitigationAction action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteMitigationActionError>> DeleteMitigationActionAsResult(DeleteMitigationActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/mitigationactions/actions/{actionName}"),
            [new TemplateParam("actionName", request.ActionName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteMitigationActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Mitigation Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeMitigationActionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeMitigationActionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a mitigation action. Requires permission to access the DescribeMitigationAction action.
    /// </remarks>
    public Task<DescribeMitigationActionResponse> DescribeMitigationAction(DescribeMitigationActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mitigationactions/actions/{actionName}"),
            [new TemplateParam("actionName", request.ActionName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeMitigationActionResponse>(),
            DescribeMitigationActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Mitigation Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeMitigationActionResponse"/> of <see cref="DescribeMitigationActionError"/> instance.</returns>
    /// <remarks>
    /// Gets information about a mitigation action. Requires permission to access the DescribeMitigationAction action.
    /// </remarks>
    public Task<ApiResult<DescribeMitigationActionResponse, DescribeMitigationActionError>> DescribeMitigationActionAsResult(DescribeMitigationActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/mitigationactions/actions/{actionName}"),
            [new TemplateParam("actionName", request.ActionName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeMitigationActionResponse>(),
            DescribeMitigationActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Mitigation Actions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListMitigationActionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListMitigationActionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a list of all mitigation actions that match the specified filter criteria. Requires permission to access the ListMitigationActions action.
    /// </remarks>
    public Task<ListMitigationActionsResponse> ListMitigationActions(ListMitigationActionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mitigationactions/actions"),
            [],
            [
                new Param("actionType", request.ActionType),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMitigationActionsResponse>(),
            ListMitigationActionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Mitigation Actions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListMitigationActionsResponse"/> of <see cref="ListMitigationActionsError"/> instance.</returns>
    /// <remarks>
    /// Gets a list of all mitigation actions that match the specified filter criteria. Requires permission to access the ListMitigationActions action.
    /// </remarks>
    public Task<ApiResult<ListMitigationActionsResponse, ListMitigationActionsError>> ListMitigationActionsAsResult(ListMitigationActionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/mitigationactions/actions"),
            [],
            [
                new Param("actionType", request.ActionType),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMitigationActionsResponse>(),
            ListMitigationActionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Mitigation Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateMitigationActionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateMitigationActionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the definition for the specified mitigation action. Requires permission to access the UpdateMitigationAction action.
    /// </remarks>
    public Task<UpdateMitigationActionResponse> UpdateMitigationAction(UpdateMitigationActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mitigationactions/actions/{actionName}"),
            [new TemplateParam("actionName", request.ActionName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateMitigationActionResponse>(),
            UpdateMitigationActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Mitigation Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateMitigationActionResponse"/> of <see cref="UpdateMitigationActionError"/> instance.</returns>
    /// <remarks>
    /// Updates the definition for the specified mitigation action. Requires permission to access the UpdateMitigationAction action.
    /// </remarks>
    public Task<ApiResult<UpdateMitigationActionResponse, UpdateMitigationActionError>> UpdateMitigationActionAsResult(UpdateMitigationActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/mitigationactions/actions/{actionName}"),
            [new TemplateParam("actionName", request.ActionName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateMitigationActionResponse>(),
            UpdateMitigationActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
