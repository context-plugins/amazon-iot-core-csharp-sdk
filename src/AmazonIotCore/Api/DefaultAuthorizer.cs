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
using AmazonIotCore.Requests.DefaultAuthorizer;

namespace AmazonIotCore.Api;

public sealed class DefaultAuthorizer
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DefaultAuthorizer(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Clear Default Authorizer
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ClearDefaultAuthorizerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Clears the default authorizer. Requires permission to access the ClearDefaultAuthorizer action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> ClearDefaultAuthorizer(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/default-authorizer"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ClearDefaultAuthorizerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Clear Default Authorizer
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="ClearDefaultAuthorizerError"/> instance.</returns>
    /// <remarks>
    /// Clears the default authorizer. Requires permission to access the ClearDefaultAuthorizer action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, ClearDefaultAuthorizerError>> ClearDefaultAuthorizerAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/default-authorizer"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ClearDefaultAuthorizerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Default Authorizer
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeDefaultAuthorizerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeDefaultAuthorizerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the default authorizer. Requires permission to access the DescribeDefaultAuthorizer action.
    /// </remarks>
    public Task<DescribeDefaultAuthorizerResponse> DescribeDefaultAuthorizer(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/default-authorizer"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDefaultAuthorizerResponse>(),
            DescribeDefaultAuthorizerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Default Authorizer
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeDefaultAuthorizerResponse"/> of <see cref="DescribeDefaultAuthorizerError"/> instance.</returns>
    /// <remarks>
    /// Describes the default authorizer. Requires permission to access the DescribeDefaultAuthorizer action.
    /// </remarks>
    public Task<ApiResult<DescribeDefaultAuthorizerResponse, DescribeDefaultAuthorizerError>> DescribeDefaultAuthorizerAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/default-authorizer"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDefaultAuthorizerResponse>(),
            DescribeDefaultAuthorizerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set Default Authorizer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SetDefaultAuthorizerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SetDefaultAuthorizerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sets the default authorizer. This will be used if a websocket connection is made without specifying an authorizer. Requires permission to access the SetDefaultAuthorizer action.
    /// </remarks>
    public Task<SetDefaultAuthorizerResponse> SetDefaultAuthorizer(SetDefaultAuthorizerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/default-authorizer"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SetDefaultAuthorizerResponse>(),
            SetDefaultAuthorizerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set Default Authorizer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SetDefaultAuthorizerResponse"/> of <see cref="SetDefaultAuthorizerError"/> instance.</returns>
    /// <remarks>
    /// Sets the default authorizer. This will be used if a websocket connection is made without specifying an authorizer. Requires permission to access the SetDefaultAuthorizer action.
    /// </remarks>
    public Task<ApiResult<SetDefaultAuthorizerResponse, SetDefaultAuthorizerError>> SetDefaultAuthorizerAsResult(SetDefaultAuthorizerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/default-authorizer"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SetDefaultAuthorizerResponse>(),
            SetDefaultAuthorizerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
