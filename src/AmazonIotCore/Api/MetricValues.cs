using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonIotCore.Core;
using AmazonIotCore.Core.Exceptions;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Core.Request;
using AmazonIotCore.Core.Response;
using AmazonIotCore.Errors;
using AmazonIotCore.Models;
using AmazonIotCore.Requests.MetricValues;

namespace AmazonIotCore.Api;

public sealed class MetricValues
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal MetricValues(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Metric Values
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListMetricValuesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListMetricValuesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the values reported for an IoT Device Defender metric (device-side metric, cloud-side metric, or custom metric) by the given thing during the specified time period.
    /// </remarks>
    public Task<ListMetricValuesResponse> ListMetricValues(ListMetricValuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/metric-values"),
            [],
            [
                new Param("thingName", request.ThingName),
                new Param("metricName", request.MetricName),
                new Param("startTime", request.StartTime.ToIso8601()),
                new Param("endTime", request.EndTime.ToIso8601()),
                new Param("dimensionName", request.DimensionName),
                new Param("dimensionValueOperator", request.DimensionValueOperator),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMetricValuesResponse>(),
            ListMetricValuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Metric Values
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListMetricValuesResponse"/> of <see cref="ListMetricValuesError"/> instance.</returns>
    /// <remarks>
    /// Lists the values reported for an IoT Device Defender metric (device-side metric, cloud-side metric, or custom metric) by the given thing during the specified time period.
    /// </remarks>
    public Task<ApiResult<ListMetricValuesResponse, ListMetricValuesError>> ListMetricValuesAsResult(ListMetricValuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/metric-values"),
            [],
            [
                new Param("thingName", request.ThingName),
                new Param("metricName", request.MetricName),
                new Param("startTime", request.StartTime.ToIso8601()),
                new Param("endTime", request.EndTime.ToIso8601()),
                new Param("dimensionName", request.DimensionName),
                new Param("dimensionValueOperator", request.DimensionValueOperator),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMetricValuesResponse>(),
            ListMetricValuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
