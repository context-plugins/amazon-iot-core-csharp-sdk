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
using AmazonIotCore.Requests.PolicyTargets;

namespace AmazonIotCore.Api;

public sealed class PolicyTargets
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal PolicyTargets(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Targets For Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTargetsForPolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTargetsForPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List targets for the specified policy. Requires permission to access the ListTargetsForPolicy action.
    /// </remarks>
    public Task<ListTargetsForPolicyResponse> ListTargetsForPolicy(ListTargetsForPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policy-targets/{policyName}"),
            [new TemplateParam("policyName", request.PolicyName)],
            [new Param("marker", request.Marker), new Param("pageSize", request.PageSize)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListTargetsForPolicyResponse>(),
            ListTargetsForPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Targets For Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListTargetsForPolicyResponse"/> of <see cref="ListTargetsForPolicyError"/> instance.</returns>
    /// <remarks>
    /// List targets for the specified policy. Requires permission to access the ListTargetsForPolicy action.
    /// </remarks>
    public Task<ApiResult<ListTargetsForPolicyResponse, ListTargetsForPolicyError>> ListTargetsForPolicyAsResult(ListTargetsForPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policy-targets/{policyName}"),
            [new TemplateParam("policyName", request.PolicyName)],
            [new Param("marker", request.Marker), new Param("pageSize", request.PageSize)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListTargetsForPolicyResponse>(),
            ListTargetsForPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
