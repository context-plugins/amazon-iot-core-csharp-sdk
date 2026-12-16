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
using AmazonIotCore.Requests.ProvisioningTemplates;

namespace AmazonIotCore.Api;

public sealed class ProvisioningTemplates
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ProvisioningTemplates(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Provisioning Claim
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateProvisioningClaimResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateProvisioningClaimError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a provisioning claim. Requires permission to access the CreateProvisioningClaim action.
    /// </remarks>
    public Task<CreateProvisioningClaimResponse> CreateProvisioningClaim(CreateProvisioningClaimRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates/{templateName}/provisioning-claim"),
            [new TemplateParam("templateName", request.TemplateName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<CreateProvisioningClaimResponse>(),
            CreateProvisioningClaimError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Provisioning Claim
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateProvisioningClaimResponse"/> of <see cref="CreateProvisioningClaimError"/> instance.</returns>
    /// <remarks>
    /// Creates a provisioning claim. Requires permission to access the CreateProvisioningClaim action.
    /// </remarks>
    public Task<ApiResult<CreateProvisioningClaimResponse, CreateProvisioningClaimError>> CreateProvisioningClaimAsResult(CreateProvisioningClaimRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/provisioning-templates/{templateName}/provisioning-claim"),
            [new TemplateParam("templateName", request.TemplateName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<CreateProvisioningClaimResponse>(),
            CreateProvisioningClaimError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Provisioning Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateProvisioningTemplateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateProvisioningTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a provisioning template. Requires permission to access the CreateProvisioningTemplate action.
    /// </remarks>
    public Task<CreateProvisioningTemplateResponse> CreateProvisioningTemplate(CreateProvisioningTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateProvisioningTemplateResponse>(),
            CreateProvisioningTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Provisioning Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateProvisioningTemplateResponse"/> of <see cref="CreateProvisioningTemplateError"/> instance.</returns>
    /// <remarks>
    /// Creates a provisioning template. Requires permission to access the CreateProvisioningTemplate action.
    /// </remarks>
    public Task<ApiResult<CreateProvisioningTemplateResponse, CreateProvisioningTemplateError>> CreateProvisioningTemplateAsResult(CreateProvisioningTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/provisioning-templates"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateProvisioningTemplateResponse>(),
            CreateProvisioningTemplateError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="CreateProvisioningTemplateVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new version of a provisioning template. Requires permission to access the CreateProvisioningTemplateVersion action.
    /// </remarks>
    public Task<CreateProvisioningTemplateVersionResponse> CreateProvisioningTemplateVersion(CreateProvisioningTemplateVersionRequest request,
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
            CreateProvisioningTemplateVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Provisioning Template Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateProvisioningTemplateVersionResponse"/> of <see cref="CreateProvisioningTemplateVersionError"/> instance.</returns>
    /// <remarks>
    /// Creates a new version of a provisioning template. Requires permission to access the CreateProvisioningTemplateVersion action.
    /// </remarks>
    public Task<ApiResult<CreateProvisioningTemplateVersionResponse, CreateProvisioningTemplateVersionError>> CreateProvisioningTemplateVersionAsResult(CreateProvisioningTemplateVersionRequest request,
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
            CreateProvisioningTemplateVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Provisioning Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteProvisioningTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a provisioning template. Requires permission to access the DeleteProvisioningTemplate action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteProvisioningTemplate(DeleteProvisioningTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates/{templateName}"),
            [new TemplateParam("templateName", request.TemplateName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteProvisioningTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Provisioning Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteProvisioningTemplateError"/> instance.</returns>
    /// <remarks>
    /// Deletes a provisioning template. Requires permission to access the DeleteProvisioningTemplate action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteProvisioningTemplateError>> DeleteProvisioningTemplateAsResult(DeleteProvisioningTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/provisioning-templates/{templateName}"),
            [new TemplateParam("templateName", request.TemplateName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteProvisioningTemplateError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteProvisioningTemplateVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a provisioning template version. Requires permission to access the DeleteProvisioningTemplateVersion action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteProvisioningTemplateVersion(DeleteProvisioningTemplateVersionRequest request,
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
            DeleteProvisioningTemplateVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Provisioning Template Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteProvisioningTemplateVersionError"/> instance.</returns>
    /// <remarks>
    /// Deletes a provisioning template version. Requires permission to access the DeleteProvisioningTemplateVersion action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteProvisioningTemplateVersionError>> DeleteProvisioningTemplateVersionAsResult(DeleteProvisioningTemplateVersionRequest request,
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
            DeleteProvisioningTemplateVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Provisioning Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeProvisioningTemplateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeProvisioningTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a provisioning template. Requires permission to access the DescribeProvisioningTemplate action.
    /// </remarks>
    public Task<DescribeProvisioningTemplateResponse> DescribeProvisioningTemplate(DescribeProvisioningTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates/{templateName}"),
            [new TemplateParam("templateName", request.TemplateName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeProvisioningTemplateResponse>(),
            DescribeProvisioningTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Provisioning Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeProvisioningTemplateResponse"/> of <see cref="DescribeProvisioningTemplateError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a provisioning template. Requires permission to access the DescribeProvisioningTemplate action.
    /// </remarks>
    public Task<ApiResult<DescribeProvisioningTemplateResponse, DescribeProvisioningTemplateError>> DescribeProvisioningTemplateAsResult(DescribeProvisioningTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/provisioning-templates/{templateName}"),
            [new TemplateParam("templateName", request.TemplateName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeProvisioningTemplateResponse>(),
            DescribeProvisioningTemplateError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeProvisioningTemplateVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a provisioning template version. Requires permission to access the DescribeProvisioningTemplateVersion action.
    /// </remarks>
    public Task<DescribeProvisioningTemplateVersionResponse> DescribeProvisioningTemplateVersion(DescribeProvisioningTemplateVersionRequest request,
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
            DescribeProvisioningTemplateVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Provisioning Template Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeProvisioningTemplateVersionResponse"/> of <see cref="DescribeProvisioningTemplateVersionError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a provisioning template version. Requires permission to access the DescribeProvisioningTemplateVersion action.
    /// </remarks>
    public Task<ApiResult<DescribeProvisioningTemplateVersionResponse, DescribeProvisioningTemplateVersionError>> DescribeProvisioningTemplateVersionAsResult(DescribeProvisioningTemplateVersionRequest request,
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
            DescribeProvisioningTemplateVersionError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListProvisioningTemplateVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of provisioning template versions. Requires permission to access the ListProvisioningTemplateVersions action.
    /// </remarks>
    public Task<ListProvisioningTemplateVersionsResponse> ListProvisioningTemplateVersions(ListProvisioningTemplateVersionsRequest request,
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
            ListProvisioningTemplateVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Provisioning Template Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListProvisioningTemplateVersionsResponse"/> of <see cref="ListProvisioningTemplateVersionsError"/> instance.</returns>
    /// <remarks>
    /// A list of provisioning template versions. Requires permission to access the ListProvisioningTemplateVersions action.
    /// </remarks>
    public Task<ApiResult<ListProvisioningTemplateVersionsResponse, ListProvisioningTemplateVersionsError>> ListProvisioningTemplateVersionsAsResult(ListProvisioningTemplateVersionsRequest request,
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
            ListProvisioningTemplateVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Provisioning Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListProvisioningTemplatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProvisioningTemplatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the provisioning templates in your Amazon Web Services account. Requires permission to access the ListProvisioningTemplates action.
    /// </remarks>
    public Task<ListProvisioningTemplatesResponse> ListProvisioningTemplates(ListProvisioningTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProvisioningTemplatesResponse>(),
            ListProvisioningTemplatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Provisioning Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListProvisioningTemplatesResponse"/> of <see cref="ListProvisioningTemplatesError"/> instance.</returns>
    /// <remarks>
    /// Lists the provisioning templates in your Amazon Web Services account. Requires permission to access the ListProvisioningTemplates action.
    /// </remarks>
    public Task<ApiResult<ListProvisioningTemplatesResponse, ListProvisioningTemplatesError>> ListProvisioningTemplatesAsResult(ListProvisioningTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/provisioning-templates"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProvisioningTemplatesResponse>(),
            ListProvisioningTemplatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Provisioning Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateProvisioningTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a provisioning template. Requires permission to access the UpdateProvisioningTemplate action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateProvisioningTemplate(UpdateProvisioningTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/provisioning-templates/{templateName}"),
            [new TemplateParam("templateName", request.TemplateName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateProvisioningTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Provisioning Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateProvisioningTemplateError"/> instance.</returns>
    /// <remarks>
    /// Updates a provisioning template. Requires permission to access the UpdateProvisioningTemplate action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateProvisioningTemplateError>> UpdateProvisioningTemplateAsResult(UpdateProvisioningTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/provisioning-templates/{templateName}"),
            [new TemplateParam("templateName", request.TemplateName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateProvisioningTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
