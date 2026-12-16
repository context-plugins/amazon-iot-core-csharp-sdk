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
using AmazonIotCore.Requests.EventConfigurations;

namespace AmazonIotCore.Api;

public sealed class EventConfigurations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal EventConfigurations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Event Configurations
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeEventConfigurationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeEventConfigurationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes event configurations. Requires permission to access the DescribeEventConfigurations action.
    /// </remarks>
    public Task<DescribeEventConfigurationsResponse> DescribeEventConfigurations(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/event-configurations"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeEventConfigurationsResponse>(),
            DescribeEventConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Event Configurations
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeEventConfigurationsResponse"/> of <see cref="DescribeEventConfigurationsError"/> instance.</returns>
    /// <remarks>
    /// Describes event configurations. Requires permission to access the DescribeEventConfigurations action.
    /// </remarks>
    public Task<ApiResult<DescribeEventConfigurationsResponse, DescribeEventConfigurationsError>> DescribeEventConfigurationsAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/event-configurations"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeEventConfigurationsResponse>(),
            DescribeEventConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Resource Event Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetResourceEventConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetResourceEventConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the event configuration for a particular resource identifier.
    /// </remarks>
    public Task<GetResourceEventConfigurationResponse> GetResourceEventConfiguration(GetResourceEventConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/event-configurations/{Identifier}"),
            [new TemplateParam("Identifier", request.Identifier)],
            [new Param("identifierType", request.IdentifierType), new Param("partnerType", request.PartnerType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetResourceEventConfigurationResponse>(),
            GetResourceEventConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Resource Event Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetResourceEventConfigurationResponse"/> of <see cref="GetResourceEventConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Get the event configuration for a particular resource identifier.
    /// </remarks>
    public Task<ApiResult<GetResourceEventConfigurationResponse, GetResourceEventConfigurationError>> GetResourceEventConfigurationAsResult(GetResourceEventConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/event-configurations/{Identifier}"),
            [new TemplateParam("Identifier", request.Identifier)],
            [new Param("identifierType", request.IdentifierType), new Param("partnerType", request.PartnerType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetResourceEventConfigurationResponse>(),
            GetResourceEventConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Event Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateEventConfigurationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the event configurations. Requires permission to access the UpdateEventConfigurations action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateEventConfigurations(UpdateEventConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/event-configurations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateEventConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Event Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateEventConfigurationsError"/> instance.</returns>
    /// <remarks>
    /// Updates the event configurations. Requires permission to access the UpdateEventConfigurations action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateEventConfigurationsError>> UpdateEventConfigurationsAsResult(UpdateEventConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/event-configurations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateEventConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Resource Event Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateResourceEventConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update the event configuration for a particular resource identifier.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateResourceEventConfiguration(UpdateResourceEventConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/event-configurations/{Identifier}"),
            [new TemplateParam("Identifier", request.Identifier)],
            [new Param("identifierType", request.IdentifierType), new Param("partnerType", request.PartnerType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateResourceEventConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Resource Event Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateResourceEventConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Update the event configuration for a particular resource identifier.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateResourceEventConfigurationError>> UpdateResourceEventConfigurationAsResult(UpdateResourceEventConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/event-configurations/{Identifier}"),
            [new TemplateParam("Identifier", request.Identifier)],
            [new Param("identifierType", request.IdentifierType), new Param("partnerType", request.PartnerType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateResourceEventConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
