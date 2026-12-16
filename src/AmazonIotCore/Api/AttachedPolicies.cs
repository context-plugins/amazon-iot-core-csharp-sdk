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
using AmazonIotCore.Requests.AttachedPolicies;

namespace AmazonIotCore.Api;

public sealed class AttachedPolicies
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AttachedPolicies(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Attached Policies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAttachedPoliciesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAttachedPoliciesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the policies attached to the specified thing group. Requires permission to access the ListAttachedPolicies action.
    /// </remarks>
    public Task<ListAttachedPoliciesResponse> ListAttachedPolicies(ListAttachedPoliciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/attached-policies/{target}"),
            [new TemplateParam("target", request.Target)],
            [
                new Param("recursive", request.Recursive),
                new Param("marker", request.Marker),
                new Param("pageSize", request.PageSize),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListAttachedPoliciesResponse>(),
            ListAttachedPoliciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Attached Policies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAttachedPoliciesResponse"/> of <see cref="ListAttachedPoliciesError"/> instance.</returns>
    /// <remarks>
    /// Lists the policies attached to the specified thing group. Requires permission to access the ListAttachedPolicies action.
    /// </remarks>
    public Task<ApiResult<ListAttachedPoliciesResponse, ListAttachedPoliciesError>> ListAttachedPoliciesAsResult(ListAttachedPoliciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/attached-policies/{target}"),
            [new TemplateParam("target", request.Target)],
            [
                new Param("recursive", request.Recursive),
                new Param("marker", request.Marker),
                new Param("pageSize", request.PageSize),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListAttachedPoliciesResponse>(),
            ListAttachedPoliciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
