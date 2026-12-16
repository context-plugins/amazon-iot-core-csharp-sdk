using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonIotCore.Core;
using AmazonIotCore.Core.Exceptions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Core.Request;
using AmazonIotCore.Core.Response;
using AmazonIotCore.Errors;
using AmazonIotCore.Models;
using AmazonIotCore.Requests.Commands;

namespace AmazonIotCore.Api;

public sealed class Commands
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Commands(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Command
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateCommandResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCommandError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a command. A command contains reusable configurations that can be applied before they are sent to the devices.
    /// </remarks>
    public Task<CreateCommandResponse> CreateCommand(CreateCommandRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/commands/{commandId}"),
            [new TemplateParam("commandId", request.CommandId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCommandResponse>(),
            CreateCommandError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Command
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateCommandResponse"/> of <see cref="CreateCommandError"/> instance.</returns>
    /// <remarks>
    /// Creates a command. A command contains reusable configurations that can be applied before they are sent to the devices.
    /// </remarks>
    public Task<ApiResult<CreateCommandResponse, CreateCommandError>> CreateCommandAsResult(CreateCommandRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/commands/{commandId}"),
            [new TemplateParam("commandId", request.CommandId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCommandResponse>(),
            CreateCommandError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Command
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteCommandResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCommandError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a command resource.
    /// </remarks>
    public Task<DeleteCommandResponse> DeleteCommand(DeleteCommandRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/commands/{commandId}"),
            [new TemplateParam("commandId", request.CommandId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteCommandResponse>(),
            DeleteCommandError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Command
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteCommandResponse"/> of <see cref="DeleteCommandError"/> instance.</returns>
    /// <remarks>
    /// Delete a command resource.
    /// </remarks>
    public Task<ApiResult<DeleteCommandResponse, DeleteCommandError>> DeleteCommandAsResult(DeleteCommandRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/commands/{commandId}"),
            [new TemplateParam("commandId", request.CommandId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteCommandResponse>(),
            DeleteCommandError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Command
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCommandResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCommandError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about the specified command.
    /// </remarks>
    public Task<GetCommandResponse> GetCommand(GetCommandRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/commands/{commandId}"),
            [new TemplateParam("commandId", request.CommandId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCommandResponse>(),
            GetCommandError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Command
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCommandResponse"/> of <see cref="GetCommandError"/> instance.</returns>
    /// <remarks>
    /// Gets information about the specified command.
    /// </remarks>
    public Task<ApiResult<GetCommandResponse, GetCommandError>> GetCommandAsResult(GetCommandRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/commands/{commandId}"),
            [new TemplateParam("commandId", request.CommandId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCommandResponse>(),
            GetCommandError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Commands
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCommandsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCommandsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all commands in your account.
    /// </remarks>
    public Task<ListCommandsResponse> ListCommands(ListCommandsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/commands"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("namespace", request.Namespace),
                new Param("commandParameterName", request.CommandParameterName),
                new Param("sortOrder", request.SortOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCommandsResponse>(),
            ListCommandsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Commands
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCommandsResponse"/> of <see cref="ListCommandsError"/> instance.</returns>
    /// <remarks>
    /// List all commands in your account.
    /// </remarks>
    public Task<ApiResult<ListCommandsResponse, ListCommandsError>> ListCommandsAsResult(ListCommandsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/commands"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("namespace", request.Namespace),
                new Param("commandParameterName", request.CommandParameterName),
                new Param("sortOrder", request.SortOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCommandsResponse>(),
            ListCommandsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Command
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateCommandResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCommandError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update information about a command or mark a command for deprecation.
    /// </remarks>
    public Task<UpdateCommandResponse> UpdateCommand(UpdateCommandRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/commands/{commandId}"),
            [new TemplateParam("commandId", request.CommandId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateCommandResponse>(),
            UpdateCommandError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Command
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateCommandResponse"/> of <see cref="UpdateCommandError"/> instance.</returns>
    /// <remarks>
    /// Update information about a command or mark a command for deprecation.
    /// </remarks>
    public Task<ApiResult<UpdateCommandResponse, UpdateCommandError>> UpdateCommandAsResult(UpdateCommandRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/commands/{commandId}"),
            [new TemplateParam("commandId", request.CommandId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateCommandResponse>(),
            UpdateCommandError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
