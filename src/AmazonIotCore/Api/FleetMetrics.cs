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
using AmazonIotCore.Requests.FleetMetrics;

namespace AmazonIotCore.Api;

public sealed class FleetMetrics
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal FleetMetrics(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Fleet Metrics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListFleetMetricsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFleetMetrics2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all your fleet metrics. Requires permission to access the ListFleetMetrics action.
    /// </remarks>
    public Task<ListFleetMetricsResponse> ListFleetMetrics2(ListFleetMetrics2Request request,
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
            ListFleetMetrics2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Fleet Metrics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListFleetMetricsResponse"/> of <see cref="ListFleetMetrics2Error"/> instance.</returns>
    /// <remarks>
    /// Lists all your fleet metrics. Requires permission to access the ListFleetMetrics action.
    /// </remarks>
    public Task<ApiResult<ListFleetMetricsResponse, ListFleetMetrics2Error>> ListFleetMetrics2AsResult(ListFleetMetrics2Request request,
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
            ListFleetMetrics2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
