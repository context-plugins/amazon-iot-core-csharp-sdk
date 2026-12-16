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
using AmazonIotCore.Requests.CertificateProviders;

namespace AmazonIotCore.Api;

public sealed class CertificateProviders
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CertificateProviders(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Certificate Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateCertificateProviderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCertificateProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an Amazon Web Services IoT Core certificate provider. You can use Amazon Web Services IoT Core certificate provider to customize how to sign a certificate signing request (CSR) in IoT fleet provisioning. For more information, see Customizing certificate signing using Amazon Web Services IoT Core certificate provider from Amazon Web Services IoT Core Developer Guide. Requires permission to access the CreateCertificateProvider action. After you create a certificate provider, the behavior of CreateCertificateFromCsr API for fleet provisioning will change and all API calls to CreateCertificateFromCsr will invoke the certificate provider to create the certificates. It can take up to a few minutes for this behavior to change after a certificate provider is created.
    /// </remarks>
    public Task<CreateCertificateProviderResponse> CreateCertificateProvider(CreateCertificateProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/certificate-providers/{certificateProviderName}"),
            [new TemplateParam("certificateProviderName", request.CertificateProviderName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCertificateProviderResponse>(),
            CreateCertificateProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Certificate Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateCertificateProviderResponse"/> of <see cref="CreateCertificateProviderError"/> instance.</returns>
    /// <remarks>
    /// Creates an Amazon Web Services IoT Core certificate provider. You can use Amazon Web Services IoT Core certificate provider to customize how to sign a certificate signing request (CSR) in IoT fleet provisioning. For more information, see Customizing certificate signing using Amazon Web Services IoT Core certificate provider from Amazon Web Services IoT Core Developer Guide. Requires permission to access the CreateCertificateProvider action. After you create a certificate provider, the behavior of CreateCertificateFromCsr API for fleet provisioning will change and all API calls to CreateCertificateFromCsr will invoke the certificate provider to create the certificates. It can take up to a few minutes for this behavior to change after a certificate provider is created.
    /// </remarks>
    public Task<ApiResult<CreateCertificateProviderResponse, CreateCertificateProviderError>> CreateCertificateProviderAsResult(CreateCertificateProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/certificate-providers/{certificateProviderName}"),
            [new TemplateParam("certificateProviderName", request.CertificateProviderName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCertificateProviderResponse>(),
            CreateCertificateProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Certificate Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCertificateProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a certificate provider. Requires permission to access the DeleteCertificateProvider action. If you delete the certificate provider resource, the behavior of CreateCertificateFromCsr will resume, and IoT will create certificates signed by IoT from a certificate signing request (CSR).
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteCertificateProvider(DeleteCertificateProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/certificate-providers/{certificateProviderName}"),
            [new TemplateParam("certificateProviderName", request.CertificateProviderName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteCertificateProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Certificate Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteCertificateProviderError"/> instance.</returns>
    /// <remarks>
    /// Deletes a certificate provider. Requires permission to access the DeleteCertificateProvider action. If you delete the certificate provider resource, the behavior of CreateCertificateFromCsr will resume, and IoT will create certificates signed by IoT from a certificate signing request (CSR).
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteCertificateProviderError>> DeleteCertificateProviderAsResult(DeleteCertificateProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/certificate-providers/{certificateProviderName}"),
            [new TemplateParam("certificateProviderName", request.CertificateProviderName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteCertificateProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Certificate Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeCertificateProviderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeCertificateProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes a certificate provider. Requires permission to access the DescribeCertificateProvider action.
    /// </remarks>
    public Task<DescribeCertificateProviderResponse> DescribeCertificateProvider(DescribeCertificateProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/certificate-providers/{certificateProviderName}"),
            [new TemplateParam("certificateProviderName", request.CertificateProviderName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeCertificateProviderResponse>(),
            DescribeCertificateProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Certificate Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeCertificateProviderResponse"/> of <see cref="DescribeCertificateProviderError"/> instance.</returns>
    /// <remarks>
    /// Describes a certificate provider. Requires permission to access the DescribeCertificateProvider action.
    /// </remarks>
    public Task<ApiResult<DescribeCertificateProviderResponse, DescribeCertificateProviderError>> DescribeCertificateProviderAsResult(DescribeCertificateProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/certificate-providers/{certificateProviderName}"),
            [new TemplateParam("certificateProviderName", request.CertificateProviderName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeCertificateProviderResponse>(),
            DescribeCertificateProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Certificate Providers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCertificateProvidersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCertificateProvidersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all your certificate providers in your Amazon Web Services account. Requires permission to access the ListCertificateProviders action.
    /// </remarks>
    public Task<ListCertificateProvidersResponse> ListCertificateProviders(ListCertificateProvidersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/certificate-providers"),
            [],
            [new Param("nextToken", request.NextToken), new Param("isAscendingOrder", request.IsAscendingOrder)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCertificateProvidersResponse>(),
            ListCertificateProvidersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Certificate Providers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCertificateProvidersResponse"/> of <see cref="ListCertificateProvidersError"/> instance.</returns>
    /// <remarks>
    /// Lists all your certificate providers in your Amazon Web Services account. Requires permission to access the ListCertificateProviders action.
    /// </remarks>
    public Task<ApiResult<ListCertificateProvidersResponse, ListCertificateProvidersError>> ListCertificateProvidersAsResult(ListCertificateProvidersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/certificate-providers"),
            [],
            [new Param("nextToken", request.NextToken), new Param("isAscendingOrder", request.IsAscendingOrder)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCertificateProvidersResponse>(),
            ListCertificateProvidersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Certificate Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateCertificateProviderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCertificateProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a certificate provider. Requires permission to access the UpdateCertificateProvider action.
    /// </remarks>
    public Task<UpdateCertificateProviderResponse> UpdateCertificateProvider(UpdateCertificateProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/certificate-providers/{certificateProviderName}"),
            [new TemplateParam("certificateProviderName", request.CertificateProviderName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateCertificateProviderResponse>(),
            UpdateCertificateProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Certificate Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateCertificateProviderResponse"/> of <see cref="UpdateCertificateProviderError"/> instance.</returns>
    /// <remarks>
    /// Updates a certificate provider. Requires permission to access the UpdateCertificateProvider action.
    /// </remarks>
    public Task<ApiResult<UpdateCertificateProviderResponse, UpdateCertificateProviderError>> UpdateCertificateProviderAsResult(UpdateCertificateProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/certificate-providers/{certificateProviderName}"),
            [new TemplateParam("certificateProviderName", request.CertificateProviderName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateCertificateProviderResponse>(),
            UpdateCertificateProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
