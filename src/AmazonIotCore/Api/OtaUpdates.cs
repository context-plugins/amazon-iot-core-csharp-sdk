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
using AmazonIotCore.Requests.OtaUpdates;

namespace AmazonIotCore.Api;

public sealed class OtaUpdates
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal OtaUpdates(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create OTAUpdate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateOtaUpdateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateOtaUpdateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an IoT OTA update on a target group of things or groups. Requires permission to access the CreateOTAUpdate action.
    /// </remarks>
    public Task<CreateOtaUpdateResponse> CreateOtaUpdate(CreateOtaUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/otaUpdates/{otaUpdateId}"),
            [new TemplateParam("otaUpdateId", request.OtaUpdateId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateOtaUpdateResponse>(),
            CreateOtaUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create OTAUpdate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateOtaUpdateResponse"/> of <see cref="CreateOtaUpdateError"/> instance.</returns>
    /// <remarks>
    /// Creates an IoT OTA update on a target group of things or groups. Requires permission to access the CreateOTAUpdate action.
    /// </remarks>
    public Task<ApiResult<CreateOtaUpdateResponse, CreateOtaUpdateError>> CreateOtaUpdateAsResult(CreateOtaUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/otaUpdates/{otaUpdateId}"),
            [new TemplateParam("otaUpdateId", request.OtaUpdateId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateOtaUpdateResponse>(),
            CreateOtaUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete OTAUpdate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteOtaUpdateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an OTA update. Requires permission to access the DeleteOTAUpdate action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteOtaUpdate(DeleteOtaUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/otaUpdates/{otaUpdateId}"),
            [new TemplateParam("otaUpdateId", request.OtaUpdateId)],
            [
                new Param("deleteStream", request.DeleteStream),
                new Param("forceDeleteAWSJob", request.ForceDeleteAwsJob),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteOtaUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete OTAUpdate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteOtaUpdateError"/> instance.</returns>
    /// <remarks>
    /// Delete an OTA update. Requires permission to access the DeleteOTAUpdate action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteOtaUpdateError>> DeleteOtaUpdateAsResult(DeleteOtaUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/otaUpdates/{otaUpdateId}"),
            [new TemplateParam("otaUpdateId", request.OtaUpdateId)],
            [
                new Param("deleteStream", request.DeleteStream),
                new Param("forceDeleteAWSJob", request.ForceDeleteAwsJob),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteOtaUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get OTAUpdate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetOtaUpdateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetOtaUpdateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets an OTA update. Requires permission to access the GetOTAUpdate action.
    /// </remarks>
    public Task<GetOtaUpdateResponse> GetOtaUpdate(GetOtaUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/otaUpdates/{otaUpdateId}"),
            [new TemplateParam("otaUpdateId", request.OtaUpdateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetOtaUpdateResponse>(),
            GetOtaUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get OTAUpdate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetOtaUpdateResponse"/> of <see cref="GetOtaUpdateError"/> instance.</returns>
    /// <remarks>
    /// Gets an OTA update. Requires permission to access the GetOTAUpdate action.
    /// </remarks>
    public Task<ApiResult<GetOtaUpdateResponse, GetOtaUpdateError>> GetOtaUpdateAsResult(GetOtaUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/otaUpdates/{otaUpdateId}"),
            [new TemplateParam("otaUpdateId", request.OtaUpdateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetOtaUpdateResponse>(),
            GetOtaUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List OTAUpdates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListOtaUpdatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListOtaUpdatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists OTA updates. Requires permission to access the ListOTAUpdates action.
    /// </remarks>
    public Task<ListOtaUpdatesResponse> ListOtaUpdates(ListOtaUpdatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/otaUpdates"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("otaUpdateStatus", request.OtaUpdateStatus),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListOtaUpdatesResponse>(),
            ListOtaUpdatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List OTAUpdates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListOtaUpdatesResponse"/> of <see cref="ListOtaUpdatesError"/> instance.</returns>
    /// <remarks>
    /// Lists OTA updates. Requires permission to access the ListOTAUpdates action.
    /// </remarks>
    public Task<ApiResult<ListOtaUpdatesResponse, ListOtaUpdatesError>> ListOtaUpdatesAsResult(ListOtaUpdatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/otaUpdates"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("otaUpdateStatus", request.OtaUpdateStatus),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListOtaUpdatesResponse>(),
            ListOtaUpdatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
