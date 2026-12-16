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
using AmazonIotCore.Requests.Cacertificates;

namespace AmazonIotCore.Api;

public sealed class Cacertificates
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Cacertificates(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete CACertificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCaCertificate2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a registered CA certificate. Requires permission to access the DeleteCACertificate action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteCaCertificate2(DeleteCaCertificate2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cacertificate/{certificateId}"),
            [new TemplateParam("certificateId", request.CertificateId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteCaCertificate2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete CACertificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteCaCertificate2Error"/> instance.</returns>
    /// <remarks>
    /// Deletes a registered CA certificate. Requires permission to access the DeleteCACertificate action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteCaCertificate2Error>> DeleteCaCertificate2AsResult(DeleteCaCertificate2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/cacertificate/{certificateId}"),
            [new TemplateParam("certificateId", request.CertificateId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteCaCertificate2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe CACertificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeCaCertificateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeCaCertificate2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes a registered CA certificate. Requires permission to access the DescribeCACertificate action.
    /// </remarks>
    public Task<DescribeCaCertificateResponse> DescribeCaCertificate2(DescribeCaCertificate2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cacertificate/{certificateId}"),
            [new TemplateParam("certificateId", request.CertificateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeCaCertificateResponse>(),
            DescribeCaCertificate2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe CACertificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeCaCertificateResponse"/> of <see cref="DescribeCaCertificate2Error"/> instance.</returns>
    /// <remarks>
    /// Describes a registered CA certificate. Requires permission to access the DescribeCACertificate action.
    /// </remarks>
    public Task<ApiResult<DescribeCaCertificateResponse, DescribeCaCertificate2Error>> DescribeCaCertificate2AsResult(DescribeCaCertificate2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/cacertificate/{certificateId}"),
            [new TemplateParam("certificateId", request.CertificateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeCaCertificateResponse>(),
            DescribeCaCertificate2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List CACertificates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCaCertificatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCaCertificatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the CA certificates registered for your Amazon Web Services account. The results are paginated with a default page size of 25. You can use the returned marker to retrieve additional results. Requires permission to access the ListCACertificates action.
    /// </remarks>
    public Task<ListCaCertificatesResponse> ListCaCertificates(ListCaCertificatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cacertificates"),
            [],
            [
                new Param("pageSize", request.PageSize),
                new Param("marker", request.Marker),
                new Param("isAscendingOrder", request.IsAscendingOrder),
                new Param("templateName", request.TemplateName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCaCertificatesResponse>(),
            ListCaCertificatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List CACertificates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCaCertificatesResponse"/> of <see cref="ListCaCertificatesError"/> instance.</returns>
    /// <remarks>
    /// Lists the CA certificates registered for your Amazon Web Services account. The results are paginated with a default page size of 25. You can use the returned marker to retrieve additional results. Requires permission to access the ListCACertificates action.
    /// </remarks>
    public Task<ApiResult<ListCaCertificatesResponse, ListCaCertificatesError>> ListCaCertificatesAsResult(ListCaCertificatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/cacertificates"),
            [],
            [
                new Param("pageSize", request.PageSize),
                new Param("marker", request.Marker),
                new Param("isAscendingOrder", request.IsAscendingOrder),
                new Param("templateName", request.TemplateName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCaCertificatesResponse>(),
            ListCaCertificatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register CACertificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RegisterCaCertificateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RegisterCaCertificate2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Registers a CA certificate with Amazon Web Services IoT Core. There is no limit to the number of CA certificates you can register in your Amazon Web Services account. You can register up to 10 CA certificates with the same CA subject field per Amazon Web Services account. Requires permission to access the RegisterCACertificate action.
    /// </remarks>
    public Task<RegisterCaCertificateResponse> RegisterCaCertificate2(RegisterCaCertificate2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cacertificate"),
            [],
            [
                new Param("setAsActive", request.SetAsActive),
                new Param("allowAutoRegistration", request.AllowAutoRegistration),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RegisterCaCertificateResponse>(),
            RegisterCaCertificate2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register CACertificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RegisterCaCertificateResponse"/> of <see cref="RegisterCaCertificate2Error"/> instance.</returns>
    /// <remarks>
    /// Registers a CA certificate with Amazon Web Services IoT Core. There is no limit to the number of CA certificates you can register in your Amazon Web Services account. You can register up to 10 CA certificates with the same CA subject field per Amazon Web Services account. Requires permission to access the RegisterCACertificate action.
    /// </remarks>
    public Task<ApiResult<RegisterCaCertificateResponse, RegisterCaCertificate2Error>> RegisterCaCertificate2AsResult(RegisterCaCertificate2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/cacertificate"),
            [],
            [
                new Param("setAsActive", request.SetAsActive),
                new Param("allowAutoRegistration", request.AllowAutoRegistration),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RegisterCaCertificateResponse>(),
            RegisterCaCertificate2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update CACertificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCaCertificate2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a registered CA certificate. Requires permission to access the UpdateCACertificate action.
    /// </remarks>
    public Task<string> UpdateCaCertificate2(UpdateCaCertificate2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cacertificate/{certificateId}"),
            [new TemplateParam("certificateId", request.CertificateId)],
            [
                new Param("newStatus", request.NewStatus),
                new Param("newAutoRegistrationStatus", request.NewAutoRegistrationStatus),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateCaCertificate2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update CACertificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateCaCertificate2Error"/> instance.</returns>
    /// <remarks>
    /// Updates a registered CA certificate. Requires permission to access the UpdateCACertificate action.
    /// </remarks>
    public Task<ApiResult<string, UpdateCaCertificate2Error>> UpdateCaCertificate2AsResult(UpdateCaCertificate2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/cacertificate/{certificateId}"),
            [new TemplateParam("certificateId", request.CertificateId)],
            [
                new Param("newStatus", request.NewStatus),
                new Param("newAutoRegistrationStatus", request.NewAutoRegistrationStatus),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateCaCertificate2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
