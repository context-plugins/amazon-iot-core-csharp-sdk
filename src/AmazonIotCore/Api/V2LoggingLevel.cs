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
using AmazonIotCore.Requests.V2LoggingLevel;

namespace AmazonIotCore.Api;

public sealed class V2LoggingLevel
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal V2LoggingLevel(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete V2Logging Level
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteV2LoggingLevel2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a logging level. Requires permission to access the DeleteV2LoggingLevel action.
    /// </remarks>
    public Task<string> DeleteV2LoggingLevel2(DeleteV2LoggingLevel2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2LoggingLevel"),
            [],
            [new Param("targetType", request.TargetType), new Param("targetName", request.TargetName)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteV2LoggingLevel2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete V2Logging Level
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteV2LoggingLevel2Error"/> instance.</returns>
    /// <remarks>
    /// Deletes a logging level. Requires permission to access the DeleteV2LoggingLevel action.
    /// </remarks>
    public Task<ApiResult<string, DeleteV2LoggingLevel2Error>> DeleteV2LoggingLevel2AsResult(DeleteV2LoggingLevel2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2LoggingLevel"),
            [],
            [new Param("targetType", request.TargetType), new Param("targetName", request.TargetName)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteV2LoggingLevel2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List V2Logging Levels
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListV2LoggingLevelsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListV2LoggingLevels2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists logging levels. Requires permission to access the ListV2LoggingLevels action.
    /// </remarks>
    public Task<ListV2LoggingLevelsResponse> ListV2LoggingLevels2(ListV2LoggingLevels2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2LoggingLevel"),
            [],
            [
                new Param("targetType", request.TargetType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListV2LoggingLevelsResponse>(),
            ListV2LoggingLevels2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List V2Logging Levels
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListV2LoggingLevelsResponse"/> of <see cref="ListV2LoggingLevels2Error"/> instance.</returns>
    /// <remarks>
    /// Lists logging levels. Requires permission to access the ListV2LoggingLevels action.
    /// </remarks>
    public Task<ApiResult<ListV2LoggingLevelsResponse, ListV2LoggingLevels2Error>> ListV2LoggingLevels2AsResult(ListV2LoggingLevels2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2LoggingLevel"),
            [],
            [
                new Param("targetType", request.TargetType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListV2LoggingLevelsResponse>(),
            ListV2LoggingLevels2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set V2Logging Level
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SetV2LoggingLevel2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sets the logging level. Requires permission to access the SetV2LoggingLevel action.
    /// </remarks>
    public Task<string> SetV2LoggingLevel2(SetV2LoggingLevel2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2LoggingLevel"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            SetV2LoggingLevel2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set V2Logging Level
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="SetV2LoggingLevel2Error"/> instance.</returns>
    /// <remarks>
    /// Sets the logging level. Requires permission to access the SetV2LoggingLevel action.
    /// </remarks>
    public Task<ApiResult<string, SetV2LoggingLevel2Error>> SetV2LoggingLevel2AsResult(SetV2LoggingLevel2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2LoggingLevel"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            SetV2LoggingLevel2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
