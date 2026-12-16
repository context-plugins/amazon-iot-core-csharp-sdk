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
using AmazonIotCore.Requests.ActiveViolations;

namespace AmazonIotCore.Api;

public sealed class ActiveViolations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ActiveViolations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Active Violations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListActiveViolationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListActiveViolationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Lists the active violations for a given Device Defender security profile. Requires permission to access the ListActiveViolations action.
    /// </remarks>
    public Task<ListActiveViolationsResponse> ListActiveViolations(ListActiveViolationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/active-violations"),
            [],
            [
                new Param("thingName", request.ThingName),
                new Param("securityProfileName", request.SecurityProfileName),
                new Param("behaviorCriteriaType", request.BehaviorCriteriaType),
                new Param("listSuppressedAlerts", request.ListSuppressedAlerts),
                new Param("verificationState", request.VerificationState),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListActiveViolationsResponse>(),
            ListActiveViolationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Active Violations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListActiveViolationsResponse"/> of <see cref="ListActiveViolationsError"/> instance.</returns>
    /// <remarks>
    /// The IoT Device Defender detect feature will no longer be available to new customers starting August 31, 2026. If you would like to use the detect feature, sign up prior to August 31, 2026. To learn about alternatives to IoT Device Defender detect, see IoT Device Defender detect feature availability change in the IoT Device Defender Developer Guide. There is no change to IoT Device Defender audit availability. Lists the active violations for a given Device Defender security profile. Requires permission to access the ListActiveViolations action.
    /// </remarks>
    public Task<ApiResult<ListActiveViolationsResponse, ListActiveViolationsError>> ListActiveViolationsAsResult(ListActiveViolationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/active-violations"),
            [],
            [
                new Param("thingName", request.ThingName),
                new Param("securityProfileName", request.SecurityProfileName),
                new Param("behaviorCriteriaType", request.BehaviorCriteriaType),
                new Param("listSuppressedAlerts", request.ListSuppressedAlerts),
                new Param("verificationState", request.VerificationState),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListActiveViolationsResponse>(),
            ListActiveViolationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
