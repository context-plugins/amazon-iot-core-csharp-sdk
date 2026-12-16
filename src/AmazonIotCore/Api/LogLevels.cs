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
using AmazonIotCore.Requests.LogLevels;

namespace AmazonIotCore.Api;

public sealed class LogLevels
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LogLevels(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Log Levels By Resource Types
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetLogLevelsByResourceTypesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLogLevelsByResourceTypesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns current default log levels or log levels by resource types. Based on the resource type, log levels can be returned for wireless device, wireless gateway, or FUOTA task log options.
    /// </remarks>
    public Task<GetLogLevelsByResourceTypesResponse> GetLogLevelsByResourceTypes(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/log-levels"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetLogLevelsByResourceTypesResponse>(),
            GetLogLevelsByResourceTypesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Log Levels By Resource Types
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetLogLevelsByResourceTypesResponse"/> of <see cref="GetLogLevelsByResourceTypesError"/> instance.</returns>
    /// <remarks>
    /// Returns current default log levels or log levels by resource types. Based on the resource type, log levels can be returned for wireless device, wireless gateway, or FUOTA task log options.
    /// </remarks>
    public Task<ApiResult<GetLogLevelsByResourceTypesResponse, GetLogLevelsByResourceTypesError>> GetLogLevelsByResourceTypesAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/log-levels"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetLogLevelsByResourceTypesResponse>(),
            GetLogLevelsByResourceTypesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Resource Log Level
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetResourceLogLevelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetResourceLogLevelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetches the log-level override, if any, for a given resource ID and resource type..
    /// </remarks>
    public Task<GetResourceLogLevelResponse> GetResourceLogLevel(GetResourceLogLevelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/log-levels/{ResourceIdentifier}"),
            [new TemplateParam("ResourceIdentifier", request.ResourceIdentifier)],
            [new Param("resourceType", request.ResourceType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetResourceLogLevelResponse>(),
            GetResourceLogLevelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Resource Log Level
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetResourceLogLevelResponse"/> of <see cref="GetResourceLogLevelError"/> instance.</returns>
    /// <remarks>
    /// Fetches the log-level override, if any, for a given resource ID and resource type..
    /// </remarks>
    public Task<ApiResult<GetResourceLogLevelResponse, GetResourceLogLevelError>> GetResourceLogLevelAsResult(GetResourceLogLevelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/log-levels/{ResourceIdentifier}"),
            [new TemplateParam("ResourceIdentifier", request.ResourceIdentifier)],
            [new Param("resourceType", request.ResourceType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetResourceLogLevelResponse>(),
            GetResourceLogLevelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Resource Log Level
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutResourceLogLevelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sets the log-level override for a resource ID and resource type. A limit of 200 log level override can be set per account.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> PutResourceLogLevel(PutResourceLogLevelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/log-levels/{ResourceIdentifier}"),
            [new TemplateParam("ResourceIdentifier", request.ResourceIdentifier)],
            [new Param("resourceType", request.ResourceType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            PutResourceLogLevelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Resource Log Level
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="PutResourceLogLevelError"/> instance.</returns>
    /// <remarks>
    /// Sets the log-level override for a resource ID and resource type. A limit of 200 log level override can be set per account.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, PutResourceLogLevelError>> PutResourceLogLevelAsResult(PutResourceLogLevelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/log-levels/{ResourceIdentifier}"),
            [new TemplateParam("ResourceIdentifier", request.ResourceIdentifier)],
            [new Param("resourceType", request.ResourceType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            PutResourceLogLevelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reset All Resource Log Levels
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ResetAllResourceLogLevelsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes the log-level overrides for all resources; wireless devices, wireless gateways, and FUOTA tasks.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> ResetAllResourceLogLevels(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/log-levels"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ResetAllResourceLogLevelsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reset All Resource Log Levels
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="ResetAllResourceLogLevelsError"/> instance.</returns>
    /// <remarks>
    /// Removes the log-level overrides for all resources; wireless devices, wireless gateways, and FUOTA tasks.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, ResetAllResourceLogLevelsError>> ResetAllResourceLogLevelsAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/log-levels"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ResetAllResourceLogLevelsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reset Resource Log Level
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ResetResourceLogLevelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes the log-level override, if any, for a specific resource ID and resource type. It can be used for a wireless device, a wireless gateway, or a FUOTA task.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> ResetResourceLogLevel(ResetResourceLogLevelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/log-levels/{ResourceIdentifier}"),
            [new TemplateParam("ResourceIdentifier", request.ResourceIdentifier)],
            [new Param("resourceType", request.ResourceType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ResetResourceLogLevelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reset Resource Log Level
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="ResetResourceLogLevelError"/> instance.</returns>
    /// <remarks>
    /// Removes the log-level override, if any, for a specific resource ID and resource type. It can be used for a wireless device, a wireless gateway, or a FUOTA task.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, ResetResourceLogLevelError>> ResetResourceLogLevelAsResult(ResetResourceLogLevelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/log-levels/{ResourceIdentifier}"),
            [new TemplateParam("ResourceIdentifier", request.ResourceIdentifier)],
            [new Param("resourceType", request.ResourceType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ResetResourceLogLevelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Log Levels By Resource Types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateLogLevelsByResourceTypesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Set default log level, or log levels by resource types. This can be for wireless device, wireless gateway, or FUOTA task log options, and is used to control the log messages that'll be displayed in CloudWatch.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateLogLevelsByResourceTypes(UpdateLogLevelsByResourceTypesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/log-levels"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateLogLevelsByResourceTypesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Log Levels By Resource Types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateLogLevelsByResourceTypesError"/> instance.</returns>
    /// <remarks>
    /// Set default log level, or log levels by resource types. This can be for wireless device, wireless gateway, or FUOTA task log options, and is used to control the log messages that'll be displayed in CloudWatch.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateLogLevelsByResourceTypesError>> UpdateLogLevelsByResourceTypesAsResult(UpdateLogLevelsByResourceTypesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/log-levels"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateLogLevelsByResourceTypesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
