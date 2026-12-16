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
using AmazonIotCore.Requests.ServiceProfiles;

namespace AmazonIotCore.Api;

public sealed class ServiceProfiles
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ServiceProfiles(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Service Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateServiceProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateServiceProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new service profile.
    /// </remarks>
    public Task<CreateServiceProfileResponse> CreateServiceProfile(CreateServiceProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/service-profiles"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateServiceProfileResponse>(),
            CreateServiceProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Service Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateServiceProfileResponse"/> of <see cref="CreateServiceProfileError"/> instance.</returns>
    /// <remarks>
    /// Creates a new service profile.
    /// </remarks>
    public Task<ApiResult<CreateServiceProfileResponse, CreateServiceProfileError>> CreateServiceProfileAsResult(CreateServiceProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/service-profiles"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateServiceProfileResponse>(),
            CreateServiceProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Service Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteServiceProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a service profile.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteServiceProfile(DeleteServiceProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/service-profiles/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteServiceProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Service Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteServiceProfileError"/> instance.</returns>
    /// <remarks>
    /// Deletes a service profile.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteServiceProfileError>> DeleteServiceProfileAsResult(DeleteServiceProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/service-profiles/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteServiceProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Service Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetServiceProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetServiceProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a service profile.
    /// </remarks>
    public Task<GetServiceProfileResponse> GetServiceProfile(GetServiceProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/service-profiles/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetServiceProfileResponse>(),
            GetServiceProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Service Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetServiceProfileResponse"/> of <see cref="GetServiceProfileError"/> instance.</returns>
    /// <remarks>
    /// Gets information about a service profile.
    /// </remarks>
    public Task<ApiResult<GetServiceProfileResponse, GetServiceProfileError>> GetServiceProfileAsResult(GetServiceProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/service-profiles/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetServiceProfileResponse>(),
            GetServiceProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Service Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListServiceProfilesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListServiceProfilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the service profiles registered to your AWS account.
    /// </remarks>
    public Task<ListServiceProfilesResponse> ListServiceProfiles(ListServiceProfilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/service-profiles"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListServiceProfilesResponse>(),
            ListServiceProfilesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Service Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListServiceProfilesResponse"/> of <see cref="ListServiceProfilesError"/> instance.</returns>
    /// <remarks>
    /// Lists the service profiles registered to your AWS account.
    /// </remarks>
    public Task<ApiResult<ListServiceProfilesResponse, ListServiceProfilesError>> ListServiceProfilesAsResult(ListServiceProfilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/service-profiles"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListServiceProfilesResponse>(),
            ListServiceProfilesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
