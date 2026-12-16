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
using AmazonIotCore.Requests.Versions;

namespace AmazonIotCore.Api;

public sealed class Versions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Versions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Package Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePackageVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePackageVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new version for an existing IoT software package. Requires permission to access the CreatePackageVersion and GetIndexingConfiguration actions.
    /// </remarks>
    public Task<CreatePackageVersionResponse> CreatePackageVersion(CreatePackageVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/packages/{packageName}/versions/{versionName}"),
            [
                new TemplateParam("packageName", request.PackageName),
                new TemplateParam("versionName", request.VersionName),
            ],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePackageVersionResponse>(),
            CreatePackageVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Package Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreatePackageVersionResponse"/> of <see cref="CreatePackageVersionError"/> instance.</returns>
    /// <remarks>
    /// Creates a new version for an existing IoT software package. Requires permission to access the CreatePackageVersion and GetIndexingConfiguration actions.
    /// </remarks>
    public Task<ApiResult<CreatePackageVersionResponse, CreatePackageVersionError>> CreatePackageVersionAsResult(CreatePackageVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/packages/{packageName}/versions/{versionName}"),
            [
                new TemplateParam("packageName", request.PackageName),
                new TemplateParam("versionName", request.VersionName),
            ],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePackageVersionResponse>(),
            CreatePackageVersionError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePolicyVersion2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new version of the specified IoT policy. To update a policy, create a new policy version. A managed policy can have up to five versions. If the policy has five versions, you must use DeletePolicyVersion to delete an existing version before you create a new one. Optionally, you can set the new version as the policy's default version. The default version is the operative version (that is, the version that is in effect for the certificates to which the policy is attached). Requires permission to access the CreatePolicyVersion action.
    /// </remarks>
    public Task<CreatePolicyVersionResponse> CreatePolicyVersion2(CreatePolicyVersion2Request request,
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
            CreatePolicyVersion2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Policy Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreatePolicyVersionResponse"/> of <see cref="CreatePolicyVersion2Error"/> instance.</returns>
    /// <remarks>
    /// Creates a new version of the specified IoT policy. To update a policy, create a new policy version. A managed policy can have up to five versions. If the policy has five versions, you must use DeletePolicyVersion to delete an existing version before you create a new one. Optionally, you can set the new version as the policy's default version. The default version is the operative version (that is, the version that is in effect for the certificates to which the policy is attached). Requires permission to access the CreatePolicyVersion action.
    /// </remarks>
    public Task<ApiResult<CreatePolicyVersionResponse, CreatePolicyVersion2Error>> CreatePolicyVersion2AsResult(CreatePolicyVersion2Request request,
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
            CreatePolicyVersion2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Provisioning Template Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateProvisioningTemplateVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateProvisioningTemplateVersion2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new version of a provisioning template. Requires permission to access the CreateProvisioningTemplateVersion action.
    /// </remarks>
    public Task<CreateProvisioningTemplateVersionResponse> CreateProvisioningTemplateVersion2(CreateProvisioningTemplateVersion2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates/{templateName}/versions"),
            [new TemplateParam("templateName", request.TemplateName)],
            [new Param("setAsDefault", request.SetAsDefault)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateProvisioningTemplateVersionResponse>(),
            CreateProvisioningTemplateVersion2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Provisioning Template Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateProvisioningTemplateVersionResponse"/> of <see cref="CreateProvisioningTemplateVersion2Error"/> instance.</returns>
    /// <remarks>
    /// Creates a new version of a provisioning template. Requires permission to access the CreateProvisioningTemplateVersion action.
    /// </remarks>
    public Task<ApiResult<CreateProvisioningTemplateVersionResponse, CreateProvisioningTemplateVersion2Error>> CreateProvisioningTemplateVersion2AsResult(CreateProvisioningTemplateVersion2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/provisioning-templates/{templateName}/versions"),
            [new TemplateParam("templateName", request.TemplateName)],
            [new Param("setAsDefault", request.SetAsDefault)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateProvisioningTemplateVersionResponse>(),
            CreateProvisioningTemplateVersion2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Package Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePackageVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a specific version from a software package. Note: If a package version is designated as default, you must remove the designation from the software package using the UpdatePackage action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeletePackageVersion(DeletePackageVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/packages/{packageName}/versions/{versionName}"),
            [
                new TemplateParam("packageName", request.PackageName),
                new TemplateParam("versionName", request.VersionName),
            ],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeletePackageVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Package Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeletePackageVersionError"/> instance.</returns>
    /// <remarks>
    /// Deletes a specific version from a software package. Note: If a package version is designated as default, you must remove the designation from the software package using the UpdatePackage action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeletePackageVersionError>> DeletePackageVersionAsResult(DeletePackageVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/packages/{packageName}/versions/{versionName}"),
            [
                new TemplateParam("packageName", request.PackageName),
                new TemplateParam("versionName", request.VersionName),
            ],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeletePackageVersionError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePolicyVersion2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified version of the specified policy. You cannot delete the default version of a policy using this action. To delete the default version of a policy, use DeletePolicy. To find out which version of a policy is marked as the default version, use ListPolicyVersions. Requires permission to access the DeletePolicyVersion action.
    /// </remarks>
    public Task<string> DeletePolicyVersion2(DeletePolicyVersion2Request request,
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
            DeletePolicyVersion2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Policy Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeletePolicyVersion2Error"/> instance.</returns>
    /// <remarks>
    /// Deletes the specified version of the specified policy. You cannot delete the default version of a policy using this action. To delete the default version of a policy, use DeletePolicy. To find out which version of a policy is marked as the default version, use ListPolicyVersions. Requires permission to access the DeletePolicyVersion action.
    /// </remarks>
    public Task<ApiResult<string, DeletePolicyVersion2Error>> DeletePolicyVersion2AsResult(DeletePolicyVersion2Request request,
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
            DeletePolicyVersion2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Provisioning Template Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteProvisioningTemplateVersion2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a provisioning template version. Requires permission to access the DeleteProvisioningTemplateVersion action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteProvisioningTemplateVersion2(DeleteProvisioningTemplateVersion2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates/{templateName}/versions/{versionId}"),
            [
                new TemplateParam("templateName", request.TemplateName),
                new TemplateParam("versionId", request.VersionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteProvisioningTemplateVersion2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Provisioning Template Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteProvisioningTemplateVersion2Error"/> instance.</returns>
    /// <remarks>
    /// Deletes a provisioning template version. Requires permission to access the DeleteProvisioningTemplateVersion action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteProvisioningTemplateVersion2Error>> DeleteProvisioningTemplateVersion2AsResult(DeleteProvisioningTemplateVersion2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/provisioning-templates/{templateName}/versions/{versionId}"),
            [
                new TemplateParam("templateName", request.TemplateName),
                new TemplateParam("versionId", request.VersionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteProvisioningTemplateVersion2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Provisioning Template Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeProvisioningTemplateVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeProvisioningTemplateVersion2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a provisioning template version. Requires permission to access the DescribeProvisioningTemplateVersion action.
    /// </remarks>
    public Task<DescribeProvisioningTemplateVersionResponse> DescribeProvisioningTemplateVersion2(DescribeProvisioningTemplateVersion2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates/{templateName}/versions/{versionId}"),
            [
                new TemplateParam("templateName", request.TemplateName),
                new TemplateParam("versionId", request.VersionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeProvisioningTemplateVersionResponse>(),
            DescribeProvisioningTemplateVersion2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Provisioning Template Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeProvisioningTemplateVersionResponse"/> of <see cref="DescribeProvisioningTemplateVersion2Error"/> instance.</returns>
    /// <remarks>
    /// Returns information about a provisioning template version. Requires permission to access the DescribeProvisioningTemplateVersion action.
    /// </remarks>
    public Task<ApiResult<DescribeProvisioningTemplateVersionResponse, DescribeProvisioningTemplateVersion2Error>> DescribeProvisioningTemplateVersion2AsResult(DescribeProvisioningTemplateVersion2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/provisioning-templates/{templateName}/versions/{versionId}"),
            [
                new TemplateParam("templateName", request.TemplateName),
                new TemplateParam("versionId", request.VersionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeProvisioningTemplateVersionResponse>(),
            DescribeProvisioningTemplateVersion2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Package Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPackageVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPackageVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about the specified package version. Requires permission to access the GetPackageVersion action.
    /// </remarks>
    public Task<GetPackageVersionResponse> GetPackageVersion(GetPackageVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/packages/{packageName}/versions/{versionName}"),
            [
                new TemplateParam("packageName", request.PackageName),
                new TemplateParam("versionName", request.VersionName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPackageVersionResponse>(),
            GetPackageVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Package Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetPackageVersionResponse"/> of <see cref="GetPackageVersionError"/> instance.</returns>
    /// <remarks>
    /// Gets information about the specified package version. Requires permission to access the GetPackageVersion action.
    /// </remarks>
    public Task<ApiResult<GetPackageVersionResponse, GetPackageVersionError>> GetPackageVersionAsResult(GetPackageVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/packages/{packageName}/versions/{versionName}"),
            [
                new TemplateParam("packageName", request.PackageName),
                new TemplateParam("versionName", request.VersionName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPackageVersionResponse>(),
            GetPackageVersionError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="GetPolicyVersion2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about the specified policy version. Requires permission to access the GetPolicyVersion action.
    /// </remarks>
    public Task<GetPolicyVersionResponse> GetPolicyVersion2(GetPolicyVersion2Request request,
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
            GetPolicyVersion2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Policy Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetPolicyVersionResponse"/> of <see cref="GetPolicyVersion2Error"/> instance.</returns>
    /// <remarks>
    /// Gets information about the specified policy version. Requires permission to access the GetPolicyVersion action.
    /// </remarks>
    public Task<ApiResult<GetPolicyVersionResponse, GetPolicyVersion2Error>> GetPolicyVersion2AsResult(GetPolicyVersion2Request request,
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
            GetPolicyVersion2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Package Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPackageVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPackageVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the software package versions associated to the account. Requires permission to access the ListPackageVersions action.
    /// </remarks>
    public Task<ListPackageVersionsResponse> ListPackageVersions(ListPackageVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/packages/{packageName}/versions"),
            [new TemplateParam("packageName", request.PackageName)],
            [
                new Param("status", request.Status),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPackageVersionsResponse>(),
            ListPackageVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Package Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListPackageVersionsResponse"/> of <see cref="ListPackageVersionsError"/> instance.</returns>
    /// <remarks>
    /// Lists the software package versions associated to the account. Requires permission to access the ListPackageVersions action.
    /// </remarks>
    public Task<ApiResult<ListPackageVersionsResponse, ListPackageVersionsError>> ListPackageVersionsAsResult(ListPackageVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/packages/{packageName}/versions"),
            [new TemplateParam("packageName", request.PackageName)],
            [
                new Param("status", request.Status),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPackageVersionsResponse>(),
            ListPackageVersionsError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListPolicyVersions2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the versions of the specified policy and identifies the default version. Requires permission to access the ListPolicyVersions action.
    /// </remarks>
    public Task<ListPolicyVersionsResponse> ListPolicyVersions2(ListPolicyVersions2Request request,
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
            ListPolicyVersions2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Policy Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListPolicyVersionsResponse"/> of <see cref="ListPolicyVersions2Error"/> instance.</returns>
    /// <remarks>
    /// Lists the versions of the specified policy and identifies the default version. Requires permission to access the ListPolicyVersions action.
    /// </remarks>
    public Task<ApiResult<ListPolicyVersionsResponse, ListPolicyVersions2Error>> ListPolicyVersions2AsResult(ListPolicyVersions2Request request,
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
            ListPolicyVersions2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Provisioning Template Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListProvisioningTemplateVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProvisioningTemplateVersions2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of provisioning template versions. Requires permission to access the ListProvisioningTemplateVersions action.
    /// </remarks>
    public Task<ListProvisioningTemplateVersionsResponse> ListProvisioningTemplateVersions2(ListProvisioningTemplateVersions2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates/{templateName}/versions"),
            [new TemplateParam("templateName", request.TemplateName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProvisioningTemplateVersionsResponse>(),
            ListProvisioningTemplateVersions2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Provisioning Template Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListProvisioningTemplateVersionsResponse"/> of <see cref="ListProvisioningTemplateVersions2Error"/> instance.</returns>
    /// <remarks>
    /// A list of provisioning template versions. Requires permission to access the ListProvisioningTemplateVersions action.
    /// </remarks>
    public Task<ApiResult<ListProvisioningTemplateVersionsResponse, ListProvisioningTemplateVersions2Error>> ListProvisioningTemplateVersions2AsResult(ListProvisioningTemplateVersions2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/provisioning-templates/{templateName}/versions"),
            [new TemplateParam("templateName", request.TemplateName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProvisioningTemplateVersionsResponse>(),
            ListProvisioningTemplateVersions2Error.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="SetDefaultPolicyVersion2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sets the specified version of the specified policy as the policy's default (operative) version. This action affects all certificates to which the policy is attached. To list the principals the policy is attached to, use the ListPrincipalPolicies action. Requires permission to access the SetDefaultPolicyVersion action.
    /// </remarks>
    public Task<string> SetDefaultPolicyVersion2(SetDefaultPolicyVersion2Request request,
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
            SetDefaultPolicyVersion2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set Default Policy Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="SetDefaultPolicyVersion2Error"/> instance.</returns>
    /// <remarks>
    /// Sets the specified version of the specified policy as the policy's default (operative) version. This action affects all certificates to which the policy is attached. To list the principals the policy is attached to, use the ListPrincipalPolicies action. Requires permission to access the SetDefaultPolicyVersion action.
    /// </remarks>
    public Task<ApiResult<string, SetDefaultPolicyVersion2Error>> SetDefaultPolicyVersion2AsResult(SetDefaultPolicyVersion2Request request,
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
            SetDefaultPolicyVersion2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Package Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePackageVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the supported fields for a specific package version. Requires permission to access the UpdatePackageVersion and GetIndexingConfiguration actions.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdatePackageVersion(UpdatePackageVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/packages/{packageName}/versions/{versionName}"),
            [
                new TemplateParam("packageName", request.PackageName),
                new TemplateParam("versionName", request.VersionName),
            ],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdatePackageVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Package Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdatePackageVersionError"/> instance.</returns>
    /// <remarks>
    /// Updates the supported fields for a specific package version. Requires permission to access the UpdatePackageVersion and GetIndexingConfiguration actions.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdatePackageVersionError>> UpdatePackageVersionAsResult(UpdatePackageVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/packages/{packageName}/versions/{versionName}"),
            [
                new TemplateParam("packageName", request.PackageName),
                new TemplateParam("versionName", request.VersionName),
            ],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdatePackageVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
