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
using AmazonIotCore.Requests.PolicyPrincipals;

namespace AmazonIotCore.Api;

public sealed class PolicyPrincipals
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal PolicyPrincipals(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Policy Principals
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPolicyPrincipalsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPolicyPrincipalsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the principals associated with the specified policy. Note: This action is deprecated and works as expected for backward compatibility, but we won't add enhancements. Use ListTargetsForPolicy instead. Requires permission to access the ListPolicyPrincipals action.
    /// </remarks>
    public Task<ListPolicyPrincipalsResponse> ListPolicyPrincipals(ListPolicyPrincipalsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policy-principals"),
            [],
            [
                new Param("marker", request.Marker),
                new Param("pageSize", request.PageSize),
                new Param("isAscendingOrder", request.IsAscendingOrder),
            ],
            [new HeaderParam("x-amzn-iot-policy", request.XAmznIotPolicy)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPolicyPrincipalsResponse>(),
            ListPolicyPrincipalsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Policy Principals
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListPolicyPrincipalsResponse"/> of <see cref="ListPolicyPrincipalsError"/> instance.</returns>
    /// <remarks>
    /// Lists the principals associated with the specified policy. Note: This action is deprecated and works as expected for backward compatibility, but we won't add enhancements. Use ListTargetsForPolicy instead. Requires permission to access the ListPolicyPrincipals action.
    /// </remarks>
    public Task<ApiResult<ListPolicyPrincipalsResponse, ListPolicyPrincipalsError>> ListPolicyPrincipalsAsResult(ListPolicyPrincipalsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policy-principals"),
            [],
            [
                new Param("marker", request.Marker),
                new Param("pageSize", request.PageSize),
                new Param("isAscendingOrder", request.IsAscendingOrder),
            ],
            [new HeaderParam("x-amzn-iot-policy", request.XAmznIotPolicy)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPolicyPrincipalsResponse>(),
            ListPolicyPrincipalsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
