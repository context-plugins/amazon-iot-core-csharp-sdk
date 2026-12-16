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
using AmazonIotCore.Requests.Suitedefinitions;

namespace AmazonIotCore.Api;

public sealed class Suitedefinitions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Suitedefinitions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Suite Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateSuiteDefinitionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSuiteDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a Device Advisor test suite. Requires permission to access the CreateSuiteDefinition action.
    /// </remarks>
    public Task<CreateSuiteDefinitionResponse> CreateSuiteDefinition(CreateSuiteDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quinary("/suiteDefinitions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSuiteDefinitionResponse>(),
            CreateSuiteDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Suite Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateSuiteDefinitionResponse"/> of <see cref="CreateSuiteDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Creates a Device Advisor test suite. Requires permission to access the CreateSuiteDefinition action.
    /// </remarks>
    public Task<ApiResult<CreateSuiteDefinitionResponse, CreateSuiteDefinitionError>> CreateSuiteDefinitionAsResult(CreateSuiteDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quinary("/suiteDefinitions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSuiteDefinitionResponse>(),
            CreateSuiteDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Suite Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteSuiteDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a Device Advisor test suite. Requires permission to access the DeleteSuiteDefinition action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteSuiteDefinition(DeleteSuiteDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quinary("/suiteDefinitions/{suiteDefinitionId}"),
            [new TemplateParam("suiteDefinitionId", request.SuiteDefinitionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteSuiteDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Suite Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteSuiteDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Deletes a Device Advisor test suite. Requires permission to access the DeleteSuiteDefinition action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteSuiteDefinitionError>> DeleteSuiteDefinitionAsResult(DeleteSuiteDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quinary("/suiteDefinitions/{suiteDefinitionId}"),
            [new TemplateParam("suiteDefinitionId", request.SuiteDefinitionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteSuiteDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Suite Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSuiteDefinitionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSuiteDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a Device Advisor test suite. Requires permission to access the GetSuiteDefinition action.
    /// </remarks>
    public Task<GetSuiteDefinitionResponse> GetSuiteDefinition(GetSuiteDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quinary("/suiteDefinitions/{suiteDefinitionId}"),
            [new TemplateParam("suiteDefinitionId", request.SuiteDefinitionId)],
            [new Param("suiteDefinitionVersion", request.SuiteDefinitionVersion)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSuiteDefinitionResponse>(),
            GetSuiteDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Suite Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSuiteDefinitionResponse"/> of <see cref="GetSuiteDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Gets information about a Device Advisor test suite. Requires permission to access the GetSuiteDefinition action.
    /// </remarks>
    public Task<ApiResult<GetSuiteDefinitionResponse, GetSuiteDefinitionError>> GetSuiteDefinitionAsResult(GetSuiteDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quinary("/suiteDefinitions/{suiteDefinitionId}"),
            [new TemplateParam("suiteDefinitionId", request.SuiteDefinitionId)],
            [new Param("suiteDefinitionVersion", request.SuiteDefinitionVersion)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSuiteDefinitionResponse>(),
            GetSuiteDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Suite Definitions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSuiteDefinitionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSuiteDefinitionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the Device Advisor test suites you have created. Requires permission to access the ListSuiteDefinitions action.
    /// </remarks>
    public Task<ListSuiteDefinitionsResponse> ListSuiteDefinitions(ListSuiteDefinitionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quinary("/suiteDefinitions"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSuiteDefinitionsResponse>(),
            ListSuiteDefinitionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Suite Definitions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListSuiteDefinitionsResponse"/> of <see cref="ListSuiteDefinitionsError"/> instance.</returns>
    /// <remarks>
    /// Lists the Device Advisor test suites you have created. Requires permission to access the ListSuiteDefinitions action.
    /// </remarks>
    public Task<ApiResult<ListSuiteDefinitionsResponse, ListSuiteDefinitionsError>> ListSuiteDefinitionsAsResult(ListSuiteDefinitionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quinary("/suiteDefinitions"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSuiteDefinitionsResponse>(),
            ListSuiteDefinitionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Suite Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateSuiteDefinitionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateSuiteDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a Device Advisor test suite. Requires permission to access the UpdateSuiteDefinition action.
    /// </remarks>
    public Task<UpdateSuiteDefinitionResponse> UpdateSuiteDefinition(UpdateSuiteDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quinary("/suiteDefinitions/{suiteDefinitionId}"),
            [new TemplateParam("suiteDefinitionId", request.SuiteDefinitionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateSuiteDefinitionResponse>(),
            UpdateSuiteDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Suite Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateSuiteDefinitionResponse"/> of <see cref="UpdateSuiteDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Updates a Device Advisor test suite. Requires permission to access the UpdateSuiteDefinition action.
    /// </remarks>
    public Task<ApiResult<UpdateSuiteDefinitionResponse, UpdateSuiteDefinitionError>> UpdateSuiteDefinitionAsResult(UpdateSuiteDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quinary("/suiteDefinitions/{suiteDefinitionId}"),
            [new TemplateParam("suiteDefinitionId", request.SuiteDefinitionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateSuiteDefinitionResponse>(),
            UpdateSuiteDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
