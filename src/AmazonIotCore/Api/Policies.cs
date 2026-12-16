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
using AmazonIotCore.Requests.Policies;

namespace AmazonIotCore.Api;

public sealed class Policies
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Policies(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an IoT policy. The created policy is the default version for the policy. This operation creates a policy version with a version identifier of 1 and sets 1 as the policy's default version. Requires permission to access the CreatePolicy action.
    /// </remarks>
    public Task<CreatePolicyResponse> CreatePolicy(CreatePolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policies/{policyName}"),
            [new TemplateParam("policyName", request.PolicyName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePolicyResponse>(),
            CreatePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreatePolicyResponse"/> of <see cref="CreatePolicyError"/> instance.</returns>
    /// <remarks>
    /// Creates an IoT policy. The created policy is the default version for the policy. This operation creates a policy version with a version identifier of 1 and sets 1 as the policy's default version. Requires permission to access the CreatePolicy action.
    /// </remarks>
    public Task<ApiResult<CreatePolicyResponse, CreatePolicyError>> CreatePolicyAsResult(CreatePolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policies/{policyName}"),
            [new TemplateParam("policyName", request.PolicyName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePolicyResponse>(),
            CreatePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Policy Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePolicyVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePolicyVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new version of the specified IoT policy. To update a policy, create a new policy version. A managed policy can have up to five versions. If the policy has five versions, you must use DeletePolicyVersion to delete an existing version before you create a new one. Optionally, you can set the new version as the policy's default version. The default version is the operative version (that is, the version that is in effect for the certificates to which the policy is attached). Requires permission to access the CreatePolicyVersion action.
    /// </remarks>
    public Task<CreatePolicyVersionResponse> CreatePolicyVersion(CreatePolicyVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policies/{policyName}/version"),
            [new TemplateParam("policyName", request.PolicyName)],
            [new Param("setAsDefault", request.SetAsDefault)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePolicyVersionResponse>(),
            CreatePolicyVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Policy Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreatePolicyVersionResponse"/> of <see cref="CreatePolicyVersionError"/> instance.</returns>
    /// <remarks>
    /// Creates a new version of the specified IoT policy. To update a policy, create a new policy version. A managed policy can have up to five versions. If the policy has five versions, you must use DeletePolicyVersion to delete an existing version before you create a new one. Optionally, you can set the new version as the policy's default version. The default version is the operative version (that is, the version that is in effect for the certificates to which the policy is attached). Requires permission to access the CreatePolicyVersion action.
    /// </remarks>
    public Task<ApiResult<CreatePolicyVersionResponse, CreatePolicyVersionError>> CreatePolicyVersionAsResult(CreatePolicyVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policies/{policyName}/version"),
            [new TemplateParam("policyName", request.PolicyName)],
            [new Param("setAsDefault", request.SetAsDefault)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePolicyVersionResponse>(),
            CreatePolicyVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified policy. A policy cannot be deleted if it has non-default versions or it is attached to any certificate. To delete a policy, use the DeletePolicyVersion action to delete all non-default versions of the policy; use the DetachPolicy action to detach the policy from any certificate; and then use the DeletePolicy action to delete the policy. When a policy is deleted using DeletePolicy, its default version is deleted with it. Because of the distributed nature of Amazon Web Services, it can take up to five minutes after a policy is detached before it's ready to be deleted. Requires permission to access the DeletePolicy action.
    /// </remarks>
    public Task<string> DeletePolicy(DeletePolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policies/{policyName}"),
            [new TemplateParam("policyName", request.PolicyName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeletePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeletePolicyError"/> instance.</returns>
    /// <remarks>
    /// Deletes the specified policy. A policy cannot be deleted if it has non-default versions or it is attached to any certificate. To delete a policy, use the DeletePolicyVersion action to delete all non-default versions of the policy; use the DetachPolicy action to detach the policy from any certificate; and then use the DeletePolicy action to delete the policy. When a policy is deleted using DeletePolicy, its default version is deleted with it. Because of the distributed nature of Amazon Web Services, it can take up to five minutes after a policy is detached before it's ready to be deleted. Requires permission to access the DeletePolicy action.
    /// </remarks>
    public Task<ApiResult<string, DeletePolicyError>> DeletePolicyAsResult(DeletePolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policies/{policyName}"),
            [new TemplateParam("policyName", request.PolicyName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeletePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Policy Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePolicyVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified version of the specified policy. You cannot delete the default version of a policy using this action. To delete the default version of a policy, use DeletePolicy. To find out which version of a policy is marked as the default version, use ListPolicyVersions. Requires permission to access the DeletePolicyVersion action.
    /// </remarks>
    public Task<string> DeletePolicyVersion(DeletePolicyVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policies/{policyName}/version/{policyVersionId}"),
            [
                new TemplateParam("policyName", request.PolicyName),
                new TemplateParam("policyVersionId", request.PolicyVersionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeletePolicyVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Policy Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeletePolicyVersionError"/> instance.</returns>
    /// <remarks>
    /// Deletes the specified version of the specified policy. You cannot delete the default version of a policy using this action. To delete the default version of a policy, use DeletePolicy. To find out which version of a policy is marked as the default version, use ListPolicyVersions. Requires permission to access the DeletePolicyVersion action.
    /// </remarks>
    public Task<ApiResult<string, DeletePolicyVersionError>> DeletePolicyVersionAsResult(DeletePolicyVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policies/{policyName}/version/{policyVersionId}"),
            [
                new TemplateParam("policyName", request.PolicyName),
                new TemplateParam("policyVersionId", request.PolicyVersionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeletePolicyVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about the specified policy with the policy document of the default version. Requires permission to access the GetPolicy action.
    /// </remarks>
    public Task<GetPolicyResponse> GetPolicy(GetPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policies/{policyName}"),
            [new TemplateParam("policyName", request.PolicyName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPolicyResponse>(),
            GetPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetPolicyResponse"/> of <see cref="GetPolicyError"/> instance.</returns>
    /// <remarks>
    /// Gets information about the specified policy with the policy document of the default version. Requires permission to access the GetPolicy action.
    /// </remarks>
    public Task<ApiResult<GetPolicyResponse, GetPolicyError>> GetPolicyAsResult(GetPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policies/{policyName}"),
            [new TemplateParam("policyName", request.PolicyName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPolicyResponse>(),
            GetPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Policy Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPolicyVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPolicyVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about the specified policy version. Requires permission to access the GetPolicyVersion action.
    /// </remarks>
    public Task<GetPolicyVersionResponse> GetPolicyVersion(GetPolicyVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policies/{policyName}/version/{policyVersionId}"),
            [
                new TemplateParam("policyName", request.PolicyName),
                new TemplateParam("policyVersionId", request.PolicyVersionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPolicyVersionResponse>(),
            GetPolicyVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Policy Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetPolicyVersionResponse"/> of <see cref="GetPolicyVersionError"/> instance.</returns>
    /// <remarks>
    /// Gets information about the specified policy version. Requires permission to access the GetPolicyVersion action.
    /// </remarks>
    public Task<ApiResult<GetPolicyVersionResponse, GetPolicyVersionError>> GetPolicyVersionAsResult(GetPolicyVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policies/{policyName}/version/{policyVersionId}"),
            [
                new TemplateParam("policyName", request.PolicyName),
                new TemplateParam("policyVersionId", request.PolicyVersionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPolicyVersionResponse>(),
            GetPolicyVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Policies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPoliciesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPoliciesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists your policies. Requires permission to access the ListPolicies action.
    /// </remarks>
    public Task<ListPoliciesResponse> ListPolicies(ListPoliciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policies"),
            [],
            [
                new Param("marker", request.Marker),
                new Param("pageSize", request.PageSize),
                new Param("isAscendingOrder", request.IsAscendingOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPoliciesResponse>(),
            ListPoliciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Policies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListPoliciesResponse"/> of <see cref="ListPoliciesError"/> instance.</returns>
    /// <remarks>
    /// Lists your policies. Requires permission to access the ListPolicies action.
    /// </remarks>
    public Task<ApiResult<ListPoliciesResponse, ListPoliciesError>> ListPoliciesAsResult(ListPoliciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policies"),
            [],
            [
                new Param("marker", request.Marker),
                new Param("pageSize", request.PageSize),
                new Param("isAscendingOrder", request.IsAscendingOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPoliciesResponse>(),
            ListPoliciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Policy Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPolicyVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPolicyVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the versions of the specified policy and identifies the default version. Requires permission to access the ListPolicyVersions action.
    /// </remarks>
    public Task<ListPolicyVersionsResponse> ListPolicyVersions(ListPolicyVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policies/{policyName}/version"),
            [new TemplateParam("policyName", request.PolicyName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPolicyVersionsResponse>(),
            ListPolicyVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Policy Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListPolicyVersionsResponse"/> of <see cref="ListPolicyVersionsError"/> instance.</returns>
    /// <remarks>
    /// Lists the versions of the specified policy and identifies the default version. Requires permission to access the ListPolicyVersions action.
    /// </remarks>
    public Task<ApiResult<ListPolicyVersionsResponse, ListPolicyVersionsError>> ListPolicyVersionsAsResult(ListPolicyVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policies/{policyName}/version"),
            [new TemplateParam("policyName", request.PolicyName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPolicyVersionsResponse>(),
            ListPolicyVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set Default Policy Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SetDefaultPolicyVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sets the specified version of the specified policy as the policy's default (operative) version. This action affects all certificates to which the policy is attached. To list the principals the policy is attached to, use the ListPrincipalPolicies action. Requires permission to access the SetDefaultPolicyVersion action.
    /// </remarks>
    public Task<string> SetDefaultPolicyVersion(SetDefaultPolicyVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policies/{policyName}/version/{policyVersionId}"),
            [
                new TemplateParam("policyName", request.PolicyName),
                new TemplateParam("policyVersionId", request.PolicyVersionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            SetDefaultPolicyVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set Default Policy Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="SetDefaultPolicyVersionError"/> instance.</returns>
    /// <remarks>
    /// Sets the specified version of the specified policy as the policy's default (operative) version. This action affects all certificates to which the policy is attached. To list the principals the policy is attached to, use the ListPrincipalPolicies action. Requires permission to access the SetDefaultPolicyVersion action.
    /// </remarks>
    public Task<ApiResult<string, SetDefaultPolicyVersionError>> SetDefaultPolicyVersionAsResult(SetDefaultPolicyVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policies/{policyName}/version/{policyVersionId}"),
            [
                new TemplateParam("policyName", request.PolicyName),
                new TemplateParam("policyVersionId", request.PolicyVersionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            SetDefaultPolicyVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
