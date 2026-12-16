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
using AmazonIotCore.Requests.PrincipalPolicies;

namespace AmazonIotCore.Api;

public sealed class PrincipalPolicies
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal PrincipalPolicies(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Attach Principal Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AttachPrincipalPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Attaches the specified policy to the specified principal (certificate or other credential). Note: This action is deprecated and works as expected for backward compatibility, but we won't add enhancements. Use AttachPolicy instead. Requires permission to access the AttachPrincipalPolicy action.
    /// </remarks>
    public Task<string> AttachPrincipalPolicy(AttachPrincipalPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/principal-policies/{policyName}"),
            [new TemplateParam("policyName", request.PolicyName)],
            [],
            [
                new HeaderParam("x-amzn-iot-principal", request.XAmznIotPrincipal),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            AttachPrincipalPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Attach Principal Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="AttachPrincipalPolicyError"/> instance.</returns>
    /// <remarks>
    /// Attaches the specified policy to the specified principal (certificate or other credential). Note: This action is deprecated and works as expected for backward compatibility, but we won't add enhancements. Use AttachPolicy instead. Requires permission to access the AttachPrincipalPolicy action.
    /// </remarks>
    public Task<ApiResult<string, AttachPrincipalPolicyError>> AttachPrincipalPolicyAsResult(AttachPrincipalPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/principal-policies/{policyName}"),
            [new TemplateParam("policyName", request.PolicyName)],
            [],
            [
                new HeaderParam("x-amzn-iot-principal", request.XAmznIotPrincipal),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            AttachPrincipalPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Detach Principal Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DetachPrincipalPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes the specified policy from the specified certificate. Note: This action is deprecated and works as expected for backward compatibility, but we won't add enhancements. Use DetachPolicy instead. Requires permission to access the DetachPrincipalPolicy action.
    /// </remarks>
    public Task<string> DetachPrincipalPolicy(DetachPrincipalPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/principal-policies/{policyName}"),
            [new TemplateParam("policyName", request.PolicyName)],
            [],
            [
                new HeaderParam("x-amzn-iot-principal", request.XAmznIotPrincipal),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DetachPrincipalPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Detach Principal Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DetachPrincipalPolicyError"/> instance.</returns>
    /// <remarks>
    /// Removes the specified policy from the specified certificate. Note: This action is deprecated and works as expected for backward compatibility, but we won't add enhancements. Use DetachPolicy instead. Requires permission to access the DetachPrincipalPolicy action.
    /// </remarks>
    public Task<ApiResult<string, DetachPrincipalPolicyError>> DetachPrincipalPolicyAsResult(DetachPrincipalPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/principal-policies/{policyName}"),
            [new TemplateParam("policyName", request.PolicyName)],
            [],
            [
                new HeaderParam("x-amzn-iot-principal", request.XAmznIotPrincipal),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DetachPrincipalPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Principal Policies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPrincipalPoliciesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPrincipalPoliciesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the policies attached to the specified principal. If you use an Cognito identity, the ID must be in AmazonCognito Identity format. Note: This action is deprecated and works as expected for backward compatibility, but we won't add enhancements. Use ListAttachedPolicies instead. Requires permission to access the ListPrincipalPolicies action.
    /// </remarks>
    public Task<ListPrincipalPoliciesResponse> ListPrincipalPolicies(ListPrincipalPoliciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/principal-policies"),
            [],
            [
                new Param("marker", request.Marker),
                new Param("pageSize", request.PageSize),
                new Param("isAscendingOrder", request.IsAscendingOrder),
            ],
            [new HeaderParam("x-amzn-iot-principal", request.XAmznIotPrincipal)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPrincipalPoliciesResponse>(),
            ListPrincipalPoliciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Principal Policies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListPrincipalPoliciesResponse"/> of <see cref="ListPrincipalPoliciesError"/> instance.</returns>
    /// <remarks>
    /// Lists the policies attached to the specified principal. If you use an Cognito identity, the ID must be in AmazonCognito Identity format. Note: This action is deprecated and works as expected for backward compatibility, but we won't add enhancements. Use ListAttachedPolicies instead. Requires permission to access the ListPrincipalPolicies action.
    /// </remarks>
    public Task<ApiResult<ListPrincipalPoliciesResponse, ListPrincipalPoliciesError>> ListPrincipalPoliciesAsResult(ListPrincipalPoliciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/principal-policies"),
            [],
            [
                new Param("marker", request.Marker),
                new Param("pageSize", request.PageSize),
                new Param("isAscendingOrder", request.IsAscendingOrder),
            ],
            [new HeaderParam("x-amzn-iot-principal", request.XAmznIotPrincipal)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPrincipalPoliciesResponse>(),
            ListPrincipalPoliciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
