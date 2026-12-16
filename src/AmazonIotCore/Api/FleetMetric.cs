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
using AmazonIotCore.Requests.FleetMetric;

namespace AmazonIotCore.Api;

public sealed class FleetMetric
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal FleetMetric(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Fleet Metric
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateFleetMetricResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateFleetMetricError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a fleet metric. Requires permission to access the CreateFleetMetric action.
    /// </remarks>
    public Task<CreateFleetMetricResponse> CreateFleetMetric(CreateFleetMetricRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/fleet-metric/{metricName}"),
            [new TemplateParam("metricName", request.MetricName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateFleetMetricResponse>(),
            CreateFleetMetricError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Fleet Metric
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateFleetMetricResponse"/> of <see cref="CreateFleetMetricError"/> instance.</returns>
    /// <remarks>
    /// Creates a fleet metric. Requires permission to access the CreateFleetMetric action.
    /// </remarks>
    public Task<ApiResult<CreateFleetMetricResponse, CreateFleetMetricError>> CreateFleetMetricAsResult(CreateFleetMetricRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/fleet-metric/{metricName}"),
            [new TemplateParam("metricName", request.MetricName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateFleetMetricResponse>(),
            CreateFleetMetricError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Fleet Metric
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteFleetMetricError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified fleet metric. Returns successfully with no error if the deletion is successful or you specify a fleet metric that doesn't exist. Requires permission to access the DeleteFleetMetric action.
    /// </remarks>
    public Task<string> DeleteFleetMetric(DeleteFleetMetricRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/fleet-metric/{metricName}"),
            [new TemplateParam("metricName", request.MetricName)],
            [new Param("expectedVersion", request.ExpectedVersion)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteFleetMetricError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Fleet Metric
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteFleetMetricError"/> instance.</returns>
    /// <remarks>
    /// Deletes the specified fleet metric. Returns successfully with no error if the deletion is successful or you specify a fleet metric that doesn't exist. Requires permission to access the DeleteFleetMetric action.
    /// </remarks>
    public Task<ApiResult<string, DeleteFleetMetricError>> DeleteFleetMetricAsResult(DeleteFleetMetricRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/fleet-metric/{metricName}"),
            [new TemplateParam("metricName", request.MetricName)],
            [new Param("expectedVersion", request.ExpectedVersion)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteFleetMetricError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Fleet Metric
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeFleetMetricResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeFleetMetricError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about the specified fleet metric. Requires permission to access the DescribeFleetMetric action.
    /// </remarks>
    public Task<DescribeFleetMetricResponse> DescribeFleetMetric(DescribeFleetMetricRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/fleet-metric/{metricName}"),
            [new TemplateParam("metricName", request.MetricName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeFleetMetricResponse>(),
            DescribeFleetMetricError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Fleet Metric
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeFleetMetricResponse"/> of <see cref="DescribeFleetMetricError"/> instance.</returns>
    /// <remarks>
    /// Gets information about the specified fleet metric. Requires permission to access the DescribeFleetMetric action.
    /// </remarks>
    public Task<ApiResult<DescribeFleetMetricResponse, DescribeFleetMetricError>> DescribeFleetMetricAsResult(DescribeFleetMetricRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/fleet-metric/{metricName}"),
            [new TemplateParam("metricName", request.MetricName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeFleetMetricResponse>(),
            DescribeFleetMetricError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Fleet Metrics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListFleetMetricsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFleetMetricsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all your fleet metrics. Requires permission to access the ListFleetMetrics action.
    /// </remarks>
    public Task<ListFleetMetricsResponse> ListFleetMetrics(ListFleetMetricsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/fleet-metrics"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListFleetMetricsResponse>(),
            ListFleetMetricsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Fleet Metrics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListFleetMetricsResponse"/> of <see cref="ListFleetMetricsError"/> instance.</returns>
    /// <remarks>
    /// Lists all your fleet metrics. Requires permission to access the ListFleetMetrics action.
    /// </remarks>
    public Task<ApiResult<ListFleetMetricsResponse, ListFleetMetricsError>> ListFleetMetricsAsResult(ListFleetMetricsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/fleet-metrics"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListFleetMetricsResponse>(),
            ListFleetMetricsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Fleet Metric
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateFleetMetricError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the data for a fleet metric. Requires permission to access the UpdateFleetMetric action.
    /// </remarks>
    public Task<string> UpdateFleetMetric(UpdateFleetMetricRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/fleet-metric/{metricName}"),
            [new TemplateParam("metricName", request.MetricName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateFleetMetricError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Fleet Metric
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateFleetMetricError"/> instance.</returns>
    /// <remarks>
    /// Updates the data for a fleet metric. Requires permission to access the UpdateFleetMetric action.
    /// </remarks>
    public Task<ApiResult<string, UpdateFleetMetricError>> UpdateFleetMetricAsResult(UpdateFleetMetricRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/fleet-metric/{metricName}"),
            [new TemplateParam("metricName", request.MetricName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateFleetMetricError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
