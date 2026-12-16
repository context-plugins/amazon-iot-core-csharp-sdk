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
using AmazonIotCore.Requests.V2LoggingOptions;

namespace AmazonIotCore.Api;

public sealed class V2LoggingOptions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal V2LoggingOptions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get V2Logging Options
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetV2LoggingOptionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV2LoggingOptions2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the fine grained logging options. Requires permission to access the GetV2LoggingOptions action.
    /// </remarks>
    public Task<GetV2LoggingOptionsResponse> GetV2LoggingOptions2(GetV2LoggingOptions2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2LoggingOptions"),
            [],
            [new Param("verbose", request.Verbose)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetV2LoggingOptionsResponse>(),
            GetV2LoggingOptions2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get V2Logging Options
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetV2LoggingOptionsResponse"/> of <see cref="GetV2LoggingOptions2Error"/> instance.</returns>
    /// <remarks>
    /// Gets the fine grained logging options. Requires permission to access the GetV2LoggingOptions action.
    /// </remarks>
    public Task<ApiResult<GetV2LoggingOptionsResponse, GetV2LoggingOptions2Error>> GetV2LoggingOptions2AsResult(GetV2LoggingOptions2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2LoggingOptions"),
            [],
            [new Param("verbose", request.Verbose)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetV2LoggingOptionsResponse>(),
            GetV2LoggingOptions2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set V2Logging Options
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SetV2LoggingOptions2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sets the logging options for the V2 logging service. Requires permission to access the SetV2LoggingOptions action.
    /// </remarks>
    public Task<string> SetV2LoggingOptions2(SetV2LoggingOptions2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2LoggingOptions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            SetV2LoggingOptions2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set V2Logging Options
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="SetV2LoggingOptions2Error"/> instance.</returns>
    /// <remarks>
    /// Sets the logging options for the V2 logging service. Requires permission to access the SetV2LoggingOptions action.
    /// </remarks>
    public Task<ApiResult<string, SetV2LoggingOptions2Error>> SetV2LoggingOptions2AsResult(SetV2LoggingOptions2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2LoggingOptions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            SetV2LoggingOptions2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
