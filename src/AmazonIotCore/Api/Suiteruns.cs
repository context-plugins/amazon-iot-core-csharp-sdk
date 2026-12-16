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
using AmazonIotCore.Requests.Suiteruns;

namespace AmazonIotCore.Api;

public sealed class Suiteruns
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Suiteruns(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Suite Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSuiteRunResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSuiteRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a Device Advisor test suite run. Requires permission to access the GetSuiteRun action.
    /// </remarks>
    public Task<GetSuiteRunResponse> GetSuiteRun(GetSuiteRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quinary("/suiteDefinitions/{suiteDefinitionId}/suiteRuns/{suiteRunId}"),
            [
                new TemplateParam("suiteDefinitionId", request.SuiteDefinitionId),
                new TemplateParam("suiteRunId", request.SuiteRunId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSuiteRunResponse>(),
            GetSuiteRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Suite Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSuiteRunResponse"/> of <see cref="GetSuiteRunError"/> instance.</returns>
    /// <remarks>
    /// Gets information about a Device Advisor test suite run. Requires permission to access the GetSuiteRun action.
    /// </remarks>
    public Task<ApiResult<GetSuiteRunResponse, GetSuiteRunError>> GetSuiteRunAsResult(GetSuiteRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quinary("/suiteDefinitions/{suiteDefinitionId}/suiteRuns/{suiteRunId}"),
            [
                new TemplateParam("suiteDefinitionId", request.SuiteDefinitionId),
                new TemplateParam("suiteRunId", request.SuiteRunId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSuiteRunResponse>(),
            GetSuiteRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Suite Runs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSuiteRunsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSuiteRunsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists runs of the specified Device Advisor test suite. You can list all runs of the test suite, or the runs of a specific version of the test suite. Requires permission to access the ListSuiteRuns action.
    /// </remarks>
    public Task<ListSuiteRunsResponse> ListSuiteRuns(ListSuiteRunsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quinary("/suiteRuns"),
            [],
            [
                new Param("suiteDefinitionId", request.SuiteDefinitionId),
                new Param("suiteDefinitionVersion", request.SuiteDefinitionVersion),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSuiteRunsResponse>(),
            ListSuiteRunsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Suite Runs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListSuiteRunsResponse"/> of <see cref="ListSuiteRunsError"/> instance.</returns>
    /// <remarks>
    /// Lists runs of the specified Device Advisor test suite. You can list all runs of the test suite, or the runs of a specific version of the test suite. Requires permission to access the ListSuiteRuns action.
    /// </remarks>
    public Task<ApiResult<ListSuiteRunsResponse, ListSuiteRunsError>> ListSuiteRunsAsResult(ListSuiteRunsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quinary("/suiteRuns"),
            [],
            [
                new Param("suiteDefinitionId", request.SuiteDefinitionId),
                new Param("suiteDefinitionVersion", request.SuiteDefinitionVersion),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSuiteRunsResponse>(),
            ListSuiteRunsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Suite Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartSuiteRunResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartSuiteRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a Device Advisor test suite run. Requires permission to access the StartSuiteRun action.
    /// </remarks>
    public Task<StartSuiteRunResponse> StartSuiteRun(StartSuiteRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quinary("/suiteDefinitions/{suiteDefinitionId}/suiteRuns"),
            [new TemplateParam("suiteDefinitionId", request.SuiteDefinitionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartSuiteRunResponse>(),
            StartSuiteRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Suite Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartSuiteRunResponse"/> of <see cref="StartSuiteRunError"/> instance.</returns>
    /// <remarks>
    /// Starts a Device Advisor test suite run. Requires permission to access the StartSuiteRun action.
    /// </remarks>
    public Task<ApiResult<StartSuiteRunResponse, StartSuiteRunError>> StartSuiteRunAsResult(StartSuiteRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quinary("/suiteDefinitions/{suiteDefinitionId}/suiteRuns"),
            [new TemplateParam("suiteDefinitionId", request.SuiteDefinitionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartSuiteRunResponse>(),
            StartSuiteRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
