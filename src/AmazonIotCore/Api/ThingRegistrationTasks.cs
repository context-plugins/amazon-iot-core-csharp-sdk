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
using AmazonIotCore.Requests.ThingRegistrationTasks;

namespace AmazonIotCore.Api;

public sealed class ThingRegistrationTasks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ThingRegistrationTasks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Thing Registration Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeThingRegistrationTaskResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeThingRegistrationTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes a bulk thing provisioning task. Requires permission to access the DescribeThingRegistrationTask action.
    /// </remarks>
    public Task<DescribeThingRegistrationTaskResponse> DescribeThingRegistrationTask(DescribeThingRegistrationTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-registration-tasks/{taskId}"),
            [new TemplateParam("taskId", request.TaskId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeThingRegistrationTaskResponse>(),
            DescribeThingRegistrationTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Thing Registration Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeThingRegistrationTaskResponse"/> of <see cref="DescribeThingRegistrationTaskError"/> instance.</returns>
    /// <remarks>
    /// Describes a bulk thing provisioning task. Requires permission to access the DescribeThingRegistrationTask action.
    /// </remarks>
    public Task<ApiResult<DescribeThingRegistrationTaskResponse, DescribeThingRegistrationTaskError>> DescribeThingRegistrationTaskAsResult(DescribeThingRegistrationTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/thing-registration-tasks/{taskId}"),
            [new TemplateParam("taskId", request.TaskId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeThingRegistrationTaskResponse>(),
            DescribeThingRegistrationTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Thing Registration Task Reports
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListThingRegistrationTaskReportsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListThingRegistrationTaskReportsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Information about the thing registration tasks.
    /// </remarks>
    public Task<ListThingRegistrationTaskReportsResponse> ListThingRegistrationTaskReports(ListThingRegistrationTaskReportsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-registration-tasks/{taskId}/reports"),
            [new TemplateParam("taskId", request.TaskId)],
            [
                new Param("reportType", request.ReportType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingRegistrationTaskReportsResponse>(),
            ListThingRegistrationTaskReportsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Thing Registration Task Reports
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListThingRegistrationTaskReportsResponse"/> of <see cref="ListThingRegistrationTaskReportsError"/> instance.</returns>
    /// <remarks>
    /// Information about the thing registration tasks.
    /// </remarks>
    public Task<ApiResult<ListThingRegistrationTaskReportsResponse, ListThingRegistrationTaskReportsError>> ListThingRegistrationTaskReportsAsResult(ListThingRegistrationTaskReportsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/thing-registration-tasks/{taskId}/reports"),
            [new TemplateParam("taskId", request.TaskId)],
            [
                new Param("reportType", request.ReportType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingRegistrationTaskReportsResponse>(),
            ListThingRegistrationTaskReportsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Thing Registration Tasks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListThingRegistrationTasksResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListThingRegistrationTasksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List bulk thing provisioning tasks. Requires permission to access the ListThingRegistrationTasks action.
    /// </remarks>
    public Task<ListThingRegistrationTasksResponse> ListThingRegistrationTasks(ListThingRegistrationTasksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-registration-tasks"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("status", request.Status),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingRegistrationTasksResponse>(),
            ListThingRegistrationTasksError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Thing Registration Tasks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListThingRegistrationTasksResponse"/> of <see cref="ListThingRegistrationTasksError"/> instance.</returns>
    /// <remarks>
    /// List bulk thing provisioning tasks. Requires permission to access the ListThingRegistrationTasks action.
    /// </remarks>
    public Task<ApiResult<ListThingRegistrationTasksResponse, ListThingRegistrationTasksError>> ListThingRegistrationTasksAsResult(ListThingRegistrationTasksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/thing-registration-tasks"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("status", request.Status),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingRegistrationTasksResponse>(),
            ListThingRegistrationTasksError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Thing Registration Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartThingRegistrationTaskResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartThingRegistrationTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a bulk thing provisioning task. Requires permission to access the StartThingRegistrationTask action.
    /// </remarks>
    public Task<StartThingRegistrationTaskResponse> StartThingRegistrationTask(StartThingRegistrationTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-registration-tasks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartThingRegistrationTaskResponse>(),
            StartThingRegistrationTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Thing Registration Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartThingRegistrationTaskResponse"/> of <see cref="StartThingRegistrationTaskError"/> instance.</returns>
    /// <remarks>
    /// Creates a bulk thing provisioning task. Requires permission to access the StartThingRegistrationTask action.
    /// </remarks>
    public Task<ApiResult<StartThingRegistrationTaskResponse, StartThingRegistrationTaskError>> StartThingRegistrationTaskAsResult(StartThingRegistrationTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/thing-registration-tasks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartThingRegistrationTaskResponse>(),
            StartThingRegistrationTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Thing Registration Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopThingRegistrationTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels a bulk thing provisioning task. Requires permission to access the StopThingRegistrationTask action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> StopThingRegistrationTask(StopThingRegistrationTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/thing-registration-tasks/{taskId}/cancel"),
            [new TemplateParam("taskId", request.TaskId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StopThingRegistrationTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Thing Registration Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="StopThingRegistrationTaskError"/> instance.</returns>
    /// <remarks>
    /// Cancels a bulk thing provisioning task. Requires permission to access the StopThingRegistrationTask action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopThingRegistrationTaskError>> StopThingRegistrationTaskAsResult(StopThingRegistrationTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/thing-registration-tasks/{taskId}/cancel"),
            [new TemplateParam("taskId", request.TaskId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StopThingRegistrationTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
