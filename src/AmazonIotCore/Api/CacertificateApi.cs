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
using AmazonIotCore.Requests.CacertificateApi;

namespace AmazonIotCore.Api;

public sealed class CacertificateApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CacertificateApi(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCaCertificateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a registered CA certificate. Requires permission to access the DeleteCACertificate action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteCaCertificate(DeleteCaCertificateRequest request,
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
            DeleteCaCertificateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete CACertificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteCaCertificateError"/> instance.</returns>
    /// <remarks>
    /// Deletes a registered CA certificate. Requires permission to access the DeleteCACertificate action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteCaCertificateError>> DeleteCaCertificateAsResult(DeleteCaCertificateRequest request,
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
            DeleteCaCertificateError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeCaCertificateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes a registered CA certificate. Requires permission to access the DescribeCACertificate action.
    /// </remarks>
    public Task<DescribeCaCertificateResponse> DescribeCaCertificate(DescribeCaCertificateRequest request,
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
            DescribeCaCertificateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe CACertificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeCaCertificateResponse"/> of <see cref="DescribeCaCertificateError"/> instance.</returns>
    /// <remarks>
    /// Describes a registered CA certificate. Requires permission to access the DescribeCACertificate action.
    /// </remarks>
    public Task<ApiResult<DescribeCaCertificateResponse, DescribeCaCertificateError>> DescribeCaCertificateAsResult(DescribeCaCertificateRequest request,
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
            DescribeCaCertificateError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="RegisterCaCertificateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Registers a CA certificate with Amazon Web Services IoT Core. There is no limit to the number of CA certificates you can register in your Amazon Web Services account. You can register up to 10 CA certificates with the same CA subject field per Amazon Web Services account. Requires permission to access the RegisterCACertificate action.
    /// </remarks>
    public Task<RegisterCaCertificateResponse> RegisterCaCertificate(RegisterCaCertificateRequest request,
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
            RegisterCaCertificateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register CACertificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RegisterCaCertificateResponse"/> of <see cref="RegisterCaCertificateError"/> instance.</returns>
    /// <remarks>
    /// Registers a CA certificate with Amazon Web Services IoT Core. There is no limit to the number of CA certificates you can register in your Amazon Web Services account. You can register up to 10 CA certificates with the same CA subject field per Amazon Web Services account. Requires permission to access the RegisterCACertificate action.
    /// </remarks>
    public Task<ApiResult<RegisterCaCertificateResponse, RegisterCaCertificateError>> RegisterCaCertificateAsResult(RegisterCaCertificateRequest request,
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
            RegisterCaCertificateError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCaCertificateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a registered CA certificate. Requires permission to access the UpdateCACertificate action.
    /// </remarks>
    public Task<string> UpdateCaCertificate(UpdateCaCertificateRequest request,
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
            UpdateCaCertificateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update CACertificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateCaCertificateError"/> instance.</returns>
    /// <remarks>
    /// Updates a registered CA certificate. Requires permission to access the UpdateCACertificate action.
    /// </remarks>
    public Task<ApiResult<string, UpdateCaCertificateError>> UpdateCaCertificateAsResult(UpdateCaCertificateRequest request,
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
            UpdateCaCertificateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
