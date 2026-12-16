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
using AmazonIotCore.Requests.Authorizer;

namespace AmazonIotCore.Api;

public sealed class Authorizer
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Authorizer(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Authorizer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAuthorizerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAuthorizerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an authorizer. Requires permission to access the CreateAuthorizer action.
    /// </remarks>
    public Task<CreateAuthorizerResponse> CreateAuthorizer(CreateAuthorizerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/authorizer/{authorizerName}"),
            [new TemplateParam("authorizerName", request.AuthorizerName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAuthorizerResponse>(),
            CreateAuthorizerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Authorizer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateAuthorizerResponse"/> of <see cref="CreateAuthorizerError"/> instance.</returns>
    /// <remarks>
    /// Creates an authorizer. Requires permission to access the CreateAuthorizer action.
    /// </remarks>
    public Task<ApiResult<CreateAuthorizerResponse, CreateAuthorizerError>> CreateAuthorizerAsResult(CreateAuthorizerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/authorizer/{authorizerName}"),
            [new TemplateParam("authorizerName", request.AuthorizerName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAuthorizerResponse>(),
            CreateAuthorizerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Authorizer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAuthorizerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an authorizer. Requires permission to access the DeleteAuthorizer action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteAuthorizer(DeleteAuthorizerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/authorizer/{authorizerName}"),
            [new TemplateParam("authorizerName", request.AuthorizerName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteAuthorizerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Authorizer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteAuthorizerError"/> instance.</returns>
    /// <remarks>
    /// Deletes an authorizer. Requires permission to access the DeleteAuthorizer action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteAuthorizerError>> DeleteAuthorizerAsResult(DeleteAuthorizerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/authorizer/{authorizerName}"),
            [new TemplateParam("authorizerName", request.AuthorizerName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteAuthorizerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Authorizer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeAuthorizerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeAuthorizerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes an authorizer. Requires permission to access the DescribeAuthorizer action.
    /// </remarks>
    public Task<DescribeAuthorizerResponse> DescribeAuthorizer(DescribeAuthorizerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/authorizer/{authorizerName}"),
            [new TemplateParam("authorizerName", request.AuthorizerName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAuthorizerResponse>(),
            DescribeAuthorizerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Authorizer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeAuthorizerResponse"/> of <see cref="DescribeAuthorizerError"/> instance.</returns>
    /// <remarks>
    /// Describes an authorizer. Requires permission to access the DescribeAuthorizer action.
    /// </remarks>
    public Task<ApiResult<DescribeAuthorizerResponse, DescribeAuthorizerError>> DescribeAuthorizerAsResult(DescribeAuthorizerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/authorizer/{authorizerName}"),
            [new TemplateParam("authorizerName", request.AuthorizerName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAuthorizerResponse>(),
            DescribeAuthorizerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Authorizers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAuthorizersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAuthorizersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the authorizers registered in your account. Requires permission to access the ListAuthorizers action.
    /// </remarks>
    public Task<ListAuthorizersResponse> ListAuthorizers(ListAuthorizersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/authorizers"),
            [],
            [
                new Param("pageSize", request.PageSize),
                new Param("marker", request.Marker),
                new Param("isAscendingOrder", request.IsAscendingOrder),
                new Param("status", request.Status),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAuthorizersResponse>(),
            ListAuthorizersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Authorizers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAuthorizersResponse"/> of <see cref="ListAuthorizersError"/> instance.</returns>
    /// <remarks>
    /// Lists the authorizers registered in your account. Requires permission to access the ListAuthorizers action.
    /// </remarks>
    public Task<ApiResult<ListAuthorizersResponse, ListAuthorizersError>> ListAuthorizersAsResult(ListAuthorizersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/authorizers"),
            [],
            [
                new Param("pageSize", request.PageSize),
                new Param("marker", request.Marker),
                new Param("isAscendingOrder", request.IsAscendingOrder),
                new Param("status", request.Status),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAuthorizersResponse>(),
            ListAuthorizersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Test Invoke Authorizer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TestInvokeAuthorizerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TestInvokeAuthorizerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Tests a custom authorization behavior by invoking a specified custom authorizer. Use this to test and debug the custom authorization behavior of devices that connect to the IoT device gateway. Requires permission to access the TestInvokeAuthorizer action.
    /// </remarks>
    public Task<TestInvokeAuthorizerResponse> TestInvokeAuthorizer(TestInvokeAuthorizerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/authorizer/{authorizerName}/test"),
            [new TemplateParam("authorizerName", request.AuthorizerName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TestInvokeAuthorizerResponse>(),
            TestInvokeAuthorizerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Test Invoke Authorizer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TestInvokeAuthorizerResponse"/> of <see cref="TestInvokeAuthorizerError"/> instance.</returns>
    /// <remarks>
    /// Tests a custom authorization behavior by invoking a specified custom authorizer. Use this to test and debug the custom authorization behavior of devices that connect to the IoT device gateway. Requires permission to access the TestInvokeAuthorizer action.
    /// </remarks>
    public Task<ApiResult<TestInvokeAuthorizerResponse, TestInvokeAuthorizerError>> TestInvokeAuthorizerAsResult(TestInvokeAuthorizerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/authorizer/{authorizerName}/test"),
            [new TemplateParam("authorizerName", request.AuthorizerName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TestInvokeAuthorizerResponse>(),
            TestInvokeAuthorizerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Authorizer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAuthorizerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAuthorizerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an authorizer. Requires permission to access the UpdateAuthorizer action.
    /// </remarks>
    public Task<UpdateAuthorizerResponse> UpdateAuthorizer(UpdateAuthorizerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/authorizer/{authorizerName}"),
            [new TemplateParam("authorizerName", request.AuthorizerName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAuthorizerResponse>(),
            UpdateAuthorizerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Authorizer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateAuthorizerResponse"/> of <see cref="UpdateAuthorizerError"/> instance.</returns>
    /// <remarks>
    /// Updates an authorizer. Requires permission to access the UpdateAuthorizer action.
    /// </remarks>
    public Task<ApiResult<UpdateAuthorizerResponse, UpdateAuthorizerError>> UpdateAuthorizerAsResult(UpdateAuthorizerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/authorizer/{authorizerName}"),
            [new TemplateParam("authorizerName", request.AuthorizerName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAuthorizerResponse>(),
            UpdateAuthorizerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
