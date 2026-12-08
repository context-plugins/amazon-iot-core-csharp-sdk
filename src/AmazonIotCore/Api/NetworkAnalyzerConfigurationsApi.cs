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
using AmazonIotCore.Requests.NetworkAnalyzerConfigurationsApi;

namespace AmazonIotCore.Api;

public sealed class NetworkAnalyzerConfigurationsApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NetworkAnalyzerConfigurationsApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Network Analyzer Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateNetworkAnalyzerConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateNetworkAnalyzerConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new network analyzer configuration.
    /// </remarks>
    public Task<CreateNetworkAnalyzerConfigurationResponse> CreateNetworkAnalyzerConfiguration(CreateNetworkAnalyzerConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/network-analyzer-configurations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateNetworkAnalyzerConfigurationResponse>(),
            CreateNetworkAnalyzerConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Network Analyzer Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteNetworkAnalyzerConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a network analyzer configuration.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteNetworkAnalyzerConfiguration(DeleteNetworkAnalyzerConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/network-analyzer-configurations/{ConfigurationName}"),
            [new TemplateParam("ConfigurationName", request.ConfigurationName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteNetworkAnalyzerConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Network Analyzer Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetNetworkAnalyzerConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNetworkAnalyzerConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get network analyzer configuration.
    /// </remarks>
    public Task<GetNetworkAnalyzerConfigurationResponse> GetNetworkAnalyzerConfiguration(GetNetworkAnalyzerConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/network-analyzer-configurations/{ConfigurationName}"),
            [new TemplateParam("ConfigurationName", request.ConfigurationName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetNetworkAnalyzerConfigurationResponse>(),
            GetNetworkAnalyzerConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Analyzer Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNetworkAnalyzerConfigurationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNetworkAnalyzerConfigurationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the network analyzer configurations.
    /// </remarks>
    public Task<ListNetworkAnalyzerConfigurationsResponse> ListNetworkAnalyzerConfigurations(ListNetworkAnalyzerConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/network-analyzer-configurations"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListNetworkAnalyzerConfigurationsResponse>(),
            ListNetworkAnalyzerConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Network Analyzer Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateNetworkAnalyzerConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update network analyzer configuration.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateNetworkAnalyzerConfiguration(UpdateNetworkAnalyzerConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/network-analyzer-configurations/{ConfigurationName}"),
            [new TemplateParam("ConfigurationName", request.ConfigurationName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateNetworkAnalyzerConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
