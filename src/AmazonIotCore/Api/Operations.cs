using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonIotCore.Core;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Exceptions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Core.Request;
using AmazonIotCore.Core.Response;
using AmazonIotCore.Errors;
using AmazonIotCore.Models;
using AmazonIotCore.Requests.Operations;

namespace AmazonIotCore.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Multicast Group With Fuota Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateMulticastGroupWithFuotaTask2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associate a multicast group with a FUOTA task.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AssociateMulticastGroupWithFuotaTask2(AssociateMulticastGroupWithFuotaTask2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/fuota-tasks/{Id}/multicast-group"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateMulticastGroupWithFuotaTask2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Multicast Group With Fuota Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="AssociateMulticastGroupWithFuotaTask2Error"/> instance.</returns>
    /// <remarks>
    /// Associate a multicast group with a FUOTA task.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateMulticastGroupWithFuotaTask2Error>> AssociateMulticastGroupWithFuotaTask2AsResult(AssociateMulticastGroupWithFuotaTask2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/fuota-tasks/{Id}/multicast-group"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateMulticastGroupWithFuotaTask2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Sbom With Package Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssociateSbomWithPackageVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateSbomWithPackageVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates the selected software bill of materials (SBOM) with a specific software package version. Requires permission to access the AssociateSbomWithPackageVersion action.
    /// </remarks>
    public Task<AssociateSbomWithPackageVersionResponse> AssociateSbomWithPackageVersion(AssociateSbomWithPackageVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/packages/{packageName}/versions/{versionName}/sbom"),
            [
                new TemplateParam("packageName", request.PackageName),
                new TemplateParam("versionName", request.VersionName),
            ],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateSbomWithPackageVersionResponse>(),
            AssociateSbomWithPackageVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Sbom With Package Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssociateSbomWithPackageVersionResponse"/> of <see cref="AssociateSbomWithPackageVersionError"/> instance.</returns>
    /// <remarks>
    /// Associates the selected software bill of materials (SBOM) with a specific software package version. Requires permission to access the AssociateSbomWithPackageVersion action.
    /// </remarks>
    public Task<ApiResult<AssociateSbomWithPackageVersionResponse, AssociateSbomWithPackageVersionError>> AssociateSbomWithPackageVersionAsResult(AssociateSbomWithPackageVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/packages/{packageName}/versions/{versionName}/sbom"),
            [
                new TemplateParam("packageName", request.PackageName),
                new TemplateParam("versionName", request.VersionName),
            ],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateSbomWithPackageVersionResponse>(),
            AssociateSbomWithPackageVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Wireless Device With Fuota Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateWirelessDeviceWithFuotaTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associate a wireless device with a FUOTA task.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AssociateWirelessDeviceWithFuotaTask(AssociateWirelessDeviceWithFuotaTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/fuota-tasks/{Id}/wireless-device"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateWirelessDeviceWithFuotaTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Wireless Device With Fuota Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="AssociateWirelessDeviceWithFuotaTaskError"/> instance.</returns>
    /// <remarks>
    /// Associate a wireless device with a FUOTA task.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateWirelessDeviceWithFuotaTaskError>> AssociateWirelessDeviceWithFuotaTaskAsResult(AssociateWirelessDeviceWithFuotaTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/fuota-tasks/{Id}/wireless-device"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateWirelessDeviceWithFuotaTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Wireless Device With Multicast Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateWirelessDeviceWithMulticastGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a wireless device with a multicast group.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AssociateWirelessDeviceWithMulticastGroup(AssociateWirelessDeviceWithMulticastGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/multicast-groups/{Id}/wireless-device"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateWirelessDeviceWithMulticastGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Wireless Device With Multicast Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="AssociateWirelessDeviceWithMulticastGroupError"/> instance.</returns>
    /// <remarks>
    /// Associates a wireless device with a multicast group.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateWirelessDeviceWithMulticastGroupError>> AssociateWirelessDeviceWithMulticastGroupAsResult(AssociateWirelessDeviceWithMulticastGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/multicast-groups/{Id}/wireless-device"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateWirelessDeviceWithMulticastGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Close Tunnel
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CloseTunnelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Closes a tunnel identified by the unique tunnel id. When a CloseTunnel request is received, we close the WebSocket connections between the client and proxy server so no data can be transmitted. Requires permission to access the CloseTunnel action.
    /// </remarks>
    public Task CloseTunnel(CloseTunnelOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Tertiary("/#CloseTunnel"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            CloseTunnelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Close Tunnel
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="CloseTunnelError"/> instance.</returns>
    /// <remarks>
    /// Closes a tunnel identified by the unique tunnel id. When a CloseTunnel request is received, we close the WebSocket connections between the client and proxy server so no data can be transmitted. Requires permission to access the CloseTunnel action.
    /// </remarks>
    public Task<ApiResult<VoidResponse, CloseTunnelError>> CloseTunnelAsResult(CloseTunnelOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Tertiary("/#CloseTunnel"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            CloseTunnelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteConnectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disconnects a connected MQTT client from Amazon Web Services IoT Core. When you disconnect a client, Amazon Web Services IoT Core closes the client's network connection and optionally cleans the session state. Requires permission to access the DeleteConnection action.
    /// </remarks>
    public Task<string> DeleteConnection(DeleteConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quaternary("/connections/{clientId}"),
            [new TemplateParam("clientId", request.ClientId)],
            [
                new Param("cleanSession", request.CleanSession),
                new Param("preventWillMessage", request.PreventWillMessage),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteConnectionError"/> instance.</returns>
    /// <remarks>
    /// Disconnects a connected MQTT client from Amazon Web Services IoT Core. When you disconnect a client, Amazon Web Services IoT Core closes the client's network connection and optionally cleans the session state. Requires permission to access the DeleteConnection action.
    /// </remarks>
    public Task<ApiResult<string, DeleteConnectionError>> DeleteConnectionAsResult(DeleteConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quaternary("/connections/{clientId}"),
            [new TemplateParam("clientId", request.ClientId)],
            [
                new Param("cleanSession", request.CleanSession),
                new Param("preventWillMessage", request.PreventWillMessage),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete V2Logging Level
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteV2LoggingLevelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a logging level. Requires permission to access the DeleteV2LoggingLevel action.
    /// </remarks>
    public Task<string> DeleteV2LoggingLevel(DeleteV2LoggingLevelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2LoggingLevel"),
            [],
            [new Param("targetType", request.TargetType), new Param("targetName", request.TargetName)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteV2LoggingLevelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete V2Logging Level
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteV2LoggingLevelError"/> instance.</returns>
    /// <remarks>
    /// Deletes a logging level. Requires permission to access the DeleteV2LoggingLevel action.
    /// </remarks>
    public Task<ApiResult<string, DeleteV2LoggingLevelError>> DeleteV2LoggingLevelAsResult(DeleteV2LoggingLevelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2LoggingLevel"),
            [],
            [new Param("targetType", request.TargetType), new Param("targetName", request.TargetName)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteV2LoggingLevelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deregister Wireless Device
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeregisterWirelessDeviceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deregister a wireless device from AWS IoT Wireless.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeregisterWirelessDevice(DeregisterWirelessDeviceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-devices/{Identifier}/deregister"),
            [new TemplateParam("Identifier", request.Identifier)],
            [new Param("WirelessDeviceType", request.WirelessDeviceType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeregisterWirelessDeviceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deregister Wireless Device
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeregisterWirelessDeviceError"/> instance.</returns>
    /// <remarks>
    /// Deregister a wireless device from AWS IoT Wireless.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeregisterWirelessDeviceError>> DeregisterWirelessDeviceAsResult(DeregisterWirelessDeviceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-devices/{Identifier}/deregister"),
            [new TemplateParam("Identifier", request.Identifier)],
            [new Param("WirelessDeviceType", request.WirelessDeviceType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeregisterWirelessDeviceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Encryption Configuration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeEncryptionConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeEncryptionConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the encryption configuration for resources and data of your Amazon Web Services account in Amazon Web Services IoT Core. For more information, see Data encryption at rest in the Amazon Web Services IoT Core Developer Guide.
    /// </remarks>
    public Task<DescribeEncryptionConfigurationResponse> DescribeEncryptionConfiguration(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/encryption-configuration"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeEncryptionConfigurationResponse>(),
            DescribeEncryptionConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Encryption Configuration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeEncryptionConfigurationResponse"/> of <see cref="DescribeEncryptionConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the encryption configuration for resources and data of your Amazon Web Services account in Amazon Web Services IoT Core. For more information, see Data encryption at rest in the Amazon Web Services IoT Core Developer Guide.
    /// </remarks>
    public Task<ApiResult<DescribeEncryptionConfigurationResponse, DescribeEncryptionConfigurationError>> DescribeEncryptionConfigurationAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/encryption-configuration"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeEncryptionConfigurationResponse>(),
            DescribeEncryptionConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Tunnel
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeTunnelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a tunnel identified by the unique tunnel id. Requires permission to access the DescribeTunnel action.
    /// </remarks>
    public Task DescribeTunnel(DescribeTunnelOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Tertiary("/#DescribeTunnel"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DescribeTunnelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Tunnel
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DescribeTunnelError"/> instance.</returns>
    /// <remarks>
    /// Gets information about a tunnel identified by the unique tunnel id. Requires permission to access the DescribeTunnel action.
    /// </remarks>
    public Task<ApiResult<VoidResponse, DescribeTunnelError>> DescribeTunnelAsResult(DescribeTunnelOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Tertiary("/#DescribeTunnel"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DescribeTunnelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Sbom From Package Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateSbomFromPackageVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates the selected software bill of materials (SBOM) from a specific software package version. Requires permission to access the DisassociateSbomWithPackageVersion action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DisassociateSbomFromPackageVersion(DisassociateSbomFromPackageVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/packages/{packageName}/versions/{versionName}/sbom"),
            [
                new TemplateParam("packageName", request.PackageName),
                new TemplateParam("versionName", request.VersionName),
            ],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateSbomFromPackageVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Sbom From Package Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DisassociateSbomFromPackageVersionError"/> instance.</returns>
    /// <remarks>
    /// Disassociates the selected software bill of materials (SBOM) from a specific software package version. Requires permission to access the DisassociateSbomWithPackageVersion action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateSbomFromPackageVersionError>> DisassociateSbomFromPackageVersionAsResult(DisassociateSbomFromPackageVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/packages/{packageName}/versions/{versionName}/sbom"),
            [
                new TemplateParam("packageName", request.PackageName),
                new TemplateParam("versionName", request.VersionName),
            ],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateSbomFromPackageVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetConnectionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetConnectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves connection information for the specified MQTT client. Requires permission to access the GetConnection action.
    /// </remarks>
    public Task<GetConnectionResponse> GetConnection(GetConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quaternary("/connections/{clientId}"),
            [new TemplateParam("clientId", request.ClientId)],
            [new Param("includeSocketInformation", request.IncludeSocketInformation)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConnectionResponse>(),
            GetConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetConnectionResponse"/> of <see cref="GetConnectionError"/> instance.</returns>
    /// <remarks>
    /// Retrieves connection information for the specified MQTT client. Requires permission to access the GetConnection action.
    /// </remarks>
    public Task<ApiResult<GetConnectionResponse, GetConnectionError>> GetConnectionAsResult(GetConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quaternary("/connections/{clientId}"),
            [new TemplateParam("clientId", request.ClientId)],
            [new Param("includeSocketInformation", request.IncludeSocketInformation)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConnectionResponse>(),
            GetConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Event Configuration By Resource Types
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEventConfigurationByResourceTypesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEventConfigurationByResourceTypesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the event configuration based on resource types.
    /// </remarks>
    public Task<GetEventConfigurationByResourceTypesResponse> GetEventConfigurationByResourceTypes(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/event-configurations-resource-types"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEventConfigurationByResourceTypesResponse>(),
            GetEventConfigurationByResourceTypesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Event Configuration By Resource Types
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetEventConfigurationByResourceTypesResponse"/> of <see cref="GetEventConfigurationByResourceTypesError"/> instance.</returns>
    /// <remarks>
    /// Get the event configuration based on resource types.
    /// </remarks>
    public Task<ApiResult<GetEventConfigurationByResourceTypesResponse, GetEventConfigurationByResourceTypesError>> GetEventConfigurationByResourceTypesAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/event-configurations-resource-types"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEventConfigurationByResourceTypesResponse>(),
            GetEventConfigurationByResourceTypesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Metric Configuration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetMetricConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMetricConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the metric configuration status for this AWS account.
    /// </remarks>
    public Task<GetMetricConfigurationResponse> GetMetricConfiguration(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/metric-configuration"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetMetricConfigurationResponse>(),
            GetMetricConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Metric Configuration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetMetricConfigurationResponse"/> of <see cref="GetMetricConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Get the metric configuration status for this AWS account.
    /// </remarks>
    public Task<ApiResult<GetMetricConfigurationResponse, GetMetricConfigurationError>> GetMetricConfigurationAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/metric-configuration"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetMetricConfigurationResponse>(),
            GetMetricConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Metrics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetMetricsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMetricsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the summary metrics for this AWS account.
    /// </remarks>
    public Task<GetMetricsResponse> GetMetrics(GetMetricsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/metrics"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetMetricsResponse>(),
            GetMetricsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Metrics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetMetricsResponse"/> of <see cref="GetMetricsError"/> instance.</returns>
    /// <remarks>
    /// Get the summary metrics for this AWS account.
    /// </remarks>
    public Task<ApiResult<GetMetricsResponse, GetMetricsError>> GetMetricsAsResult(GetMetricsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/metrics"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetMetricsResponse>(),
            GetMetricsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Package Configuration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPackageConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPackageConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about the specified software package's configuration. Requires permission to access the GetPackageConfiguration action.
    /// </remarks>
    public Task<GetPackageConfigurationResponse> GetPackageConfiguration(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/package-configuration"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPackageConfigurationResponse>(),
            GetPackageConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Package Configuration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetPackageConfigurationResponse"/> of <see cref="GetPackageConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Gets information about the specified software package's configuration. Requires permission to access the GetPackageConfiguration action.
    /// </remarks>
    public Task<ApiResult<GetPackageConfigurationResponse, GetPackageConfigurationError>> GetPackageConfigurationAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/package-configuration"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPackageConfigurationResponse>(),
            GetPackageConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Position
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPositionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPositionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the position information for a given resource. This action is no longer supported. Calls to retrieve the position information should use the GetResourcePosition API operation instead.
    /// </remarks>
    public Task<GetPositionResponse> GetPosition(GetPositionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/positions/{ResourceIdentifier}"),
            [new TemplateParam("ResourceIdentifier", request.ResourceIdentifier)],
            [new Param("resourceType", request.ResourceType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPositionResponse>(),
            GetPositionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Position
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetPositionResponse"/> of <see cref="GetPositionError"/> instance.</returns>
    /// <remarks>
    /// Get the position information for a given resource. This action is no longer supported. Calls to retrieve the position information should use the GetResourcePosition API operation instead.
    /// </remarks>
    public Task<ApiResult<GetPositionResponse, GetPositionError>> GetPositionAsResult(GetPositionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/positions/{ResourceIdentifier}"),
            [new TemplateParam("ResourceIdentifier", request.ResourceIdentifier)],
            [new Param("resourceType", request.ResourceType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPositionResponse>(),
            GetPositionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Position Estimate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPositionEstimateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPositionEstimateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get estimated position information as a payload in GeoJSON format. The payload measurement data is resolved using solvers that are provided by third-party vendors.
    /// </remarks>
    public Task<GetPositionEstimateResponse> GetPositionEstimate(GetPositionEstimateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/position-estimate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetPositionEstimateResponse>(),
            GetPositionEstimateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Position Estimate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetPositionEstimateResponse"/> of <see cref="GetPositionEstimateError"/> instance.</returns>
    /// <remarks>
    /// Get estimated position information as a payload in GeoJSON format. The payload measurement data is resolved using solvers that are provided by third-party vendors.
    /// </remarks>
    public Task<ApiResult<GetPositionEstimateResponse, GetPositionEstimateError>> GetPositionEstimateAsResult(GetPositionEstimateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/position-estimate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetPositionEstimateResponse>(),
            GetPositionEstimateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Resource Position
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetResourcePositionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetResourcePositionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the position information for a given wireless device or a wireless gateway resource. The position information uses the World Geodetic System (WGS84).
    /// </remarks>
    public Task<GetResourcePositionResponse> GetResourcePosition(GetResourcePositionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/resource-positions/{ResourceIdentifier}"),
            [new TemplateParam("ResourceIdentifier", request.ResourceIdentifier)],
            [new Param("resourceType", request.ResourceType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetResourcePositionResponse>(),
            GetResourcePositionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Resource Position
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetResourcePositionResponse"/> of <see cref="GetResourcePositionError"/> instance.</returns>
    /// <remarks>
    /// Get the position information for a given wireless device or a wireless gateway resource. The position information uses the World Geodetic System (WGS84).
    /// </remarks>
    public Task<ApiResult<GetResourcePositionResponse, GetResourcePositionError>> GetResourcePositionAsResult(GetResourcePositionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/resource-positions/{ResourceIdentifier}"),
            [new TemplateParam("ResourceIdentifier", request.ResourceIdentifier)],
            [new Param("resourceType", request.ResourceType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetResourcePositionResponse>(),
            GetResourcePositionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Retained Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetRetainedMessageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRetainedMessageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the details of a single retained message for the specified topic. This action returns the message payload of the retained message, which can incur messaging costs. To list only the topic names of the retained messages, call ListRetainedMessages. Requires permission to access the GetRetainedMessage action. For more information about messaging costs, see Amazon Web Services IoT Core pricing - Messaging.
    /// </remarks>
    public Task<GetRetainedMessageResponse> GetRetainedMessage(GetRetainedMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quaternary("/retainedMessage/{topic}"),
            [new TemplateParam("topic", request.Topic)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRetainedMessageResponse>(),
            GetRetainedMessageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Retained Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetRetainedMessageResponse"/> of <see cref="GetRetainedMessageError"/> instance.</returns>
    /// <remarks>
    /// Gets the details of a single retained message for the specified topic. This action returns the message payload of the retained message, which can incur messaging costs. To list only the topic names of the retained messages, call ListRetainedMessages. Requires permission to access the GetRetainedMessage action. For more information about messaging costs, see Amazon Web Services IoT Core pricing - Messaging.
    /// </remarks>
    public Task<ApiResult<GetRetainedMessageResponse, GetRetainedMessageError>> GetRetainedMessageAsResult(GetRetainedMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quaternary("/retainedMessage/{topic}"),
            [new TemplateParam("topic", request.Topic)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRetainedMessageResponse>(),
            GetRetainedMessageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Service Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetServiceEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetServiceEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the account-specific endpoint for Configuration and Update Server (CUPS) protocol or LoRaWAN Network Server (LNS) connections.
    /// </remarks>
    public Task<GetServiceEndpointResponse> GetServiceEndpoint(GetServiceEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/service-endpoint"),
            [],
            [new Param("serviceType", request.ServiceType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetServiceEndpointResponse>(),
            GetServiceEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Service Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetServiceEndpointResponse"/> of <see cref="GetServiceEndpointError"/> instance.</returns>
    /// <remarks>
    /// Gets the account-specific endpoint for Configuration and Update Server (CUPS) protocol or LoRaWAN Network Server (LNS) connections.
    /// </remarks>
    public Task<ApiResult<GetServiceEndpointResponse, GetServiceEndpointError>> GetServiceEndpointAsResult(GetServiceEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/service-endpoint"),
            [],
            [new Param("serviceType", request.ServiceType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetServiceEndpointResponse>(),
            GetServiceEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Suite Run Report
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSuiteRunReportResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSuiteRunReportError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a report download link for a successful Device Advisor qualifying test suite run. Requires permission to access the GetSuiteRunReport action.
    /// </remarks>
    public Task<GetSuiteRunReportResponse> GetSuiteRunReport(GetSuiteRunReportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quinary("/suiteDefinitions/{suiteDefinitionId}/suiteRuns/{suiteRunId}/report"),
            [
                new TemplateParam("suiteDefinitionId", request.SuiteDefinitionId),
                new TemplateParam("suiteRunId", request.SuiteRunId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSuiteRunReportResponse>(),
            GetSuiteRunReportError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Suite Run Report
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSuiteRunReportResponse"/> of <see cref="GetSuiteRunReportError"/> instance.</returns>
    /// <remarks>
    /// Gets a report download link for a successful Device Advisor qualifying test suite run. Requires permission to access the GetSuiteRunReport action.
    /// </remarks>
    public Task<ApiResult<GetSuiteRunReportResponse, GetSuiteRunReportError>> GetSuiteRunReportAsResult(GetSuiteRunReportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quinary("/suiteDefinitions/{suiteDefinitionId}/suiteRuns/{suiteRunId}/report"),
            [
                new TemplateParam("suiteDefinitionId", request.SuiteDefinitionId),
                new TemplateParam("suiteRunId", request.SuiteRunId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSuiteRunReportResponse>(),
            GetSuiteRunReportError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Thing Connectivity Data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetThingConnectivityDataResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetThingConnectivityDataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the live connectivity status per device. If a device has never connected to IoT Core or was disconnected for more than 1 hour before fleet indexing's thingConnectivityIndexingMode was enabled, the response will have the connected field set to false with no additional session details.
    /// </remarks>
    public Task<GetThingConnectivityDataResponse> GetThingConnectivityData(GetThingConnectivityDataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things/{thingName}/connectivity-data"),
            [new TemplateParam("thingName", request.ThingName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetThingConnectivityDataResponse>(),
            GetThingConnectivityDataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Thing Connectivity Data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetThingConnectivityDataResponse"/> of <see cref="GetThingConnectivityDataError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the live connectivity status per device. If a device has never connected to IoT Core or was disconnected for more than 1 hour before fleet indexing's thingConnectivityIndexingMode was enabled, the response will have the connected field set to false with no additional session details.
    /// </remarks>
    public Task<ApiResult<GetThingConnectivityDataResponse, GetThingConnectivityDataError>> GetThingConnectivityDataAsResult(GetThingConnectivityDataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things/{thingName}/connectivity-data"),
            [new TemplateParam("thingName", request.ThingName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetThingConnectivityDataResponse>(),
            GetThingConnectivityDataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get V2Logging Options
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetV2LoggingOptionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV2LoggingOptionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the fine grained logging options. Requires permission to access the GetV2LoggingOptions action.
    /// </remarks>
    public Task<GetV2LoggingOptionsResponse> GetV2LoggingOptions(GetV2LoggingOptionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2LoggingOptions"),
            [],
            [new Param("verbose", request.Verbose)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetV2LoggingOptionsResponse>(),
            GetV2LoggingOptionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get V2Logging Options
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetV2LoggingOptionsResponse"/> of <see cref="GetV2LoggingOptionsError"/> instance.</returns>
    /// <remarks>
    /// Gets the fine grained logging options. Requires permission to access the GetV2LoggingOptions action.
    /// </remarks>
    public Task<ApiResult<GetV2LoggingOptionsResponse, GetV2LoggingOptionsError>> GetV2LoggingOptionsAsResult(GetV2LoggingOptionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2LoggingOptions"),
            [],
            [new Param("verbose", request.Verbose)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetV2LoggingOptionsResponse>(),
            GetV2LoggingOptionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Wireless Device Statistics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetWirelessDeviceStatisticsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWirelessDeviceStatisticsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets operating information about a wireless device.
    /// </remarks>
    public Task<GetWirelessDeviceStatisticsResponse> GetWirelessDeviceStatistics(GetWirelessDeviceStatisticsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-devices/{WirelessDeviceId}/statistics"),
            [new TemplateParam("WirelessDeviceId", request.WirelessDeviceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWirelessDeviceStatisticsResponse>(),
            GetWirelessDeviceStatisticsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Wireless Device Statistics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetWirelessDeviceStatisticsResponse"/> of <see cref="GetWirelessDeviceStatisticsError"/> instance.</returns>
    /// <remarks>
    /// Gets operating information about a wireless device.
    /// </remarks>
    public Task<ApiResult<GetWirelessDeviceStatisticsResponse, GetWirelessDeviceStatisticsError>> GetWirelessDeviceStatisticsAsResult(GetWirelessDeviceStatisticsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-devices/{WirelessDeviceId}/statistics"),
            [new TemplateParam("WirelessDeviceId", request.WirelessDeviceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWirelessDeviceStatisticsResponse>(),
            GetWirelessDeviceStatisticsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Wireless Gateway Firmware Information
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetWirelessGatewayFirmwareInformationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWirelessGatewayFirmwareInformationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the firmware version and other information about a wireless gateway.
    /// </remarks>
    public Task<GetWirelessGatewayFirmwareInformationResponse> GetWirelessGatewayFirmwareInformation(GetWirelessGatewayFirmwareInformationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-gateways/{Id}/firmware-information"),
            [new TemplateParam("Id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWirelessGatewayFirmwareInformationResponse>(),
            GetWirelessGatewayFirmwareInformationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Wireless Gateway Firmware Information
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetWirelessGatewayFirmwareInformationResponse"/> of <see cref="GetWirelessGatewayFirmwareInformationError"/> instance.</returns>
    /// <remarks>
    /// Gets the firmware version and other information about a wireless gateway.
    /// </remarks>
    public Task<ApiResult<GetWirelessGatewayFirmwareInformationResponse, GetWirelessGatewayFirmwareInformationError>> GetWirelessGatewayFirmwareInformationAsResult(GetWirelessGatewayFirmwareInformationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-gateways/{Id}/firmware-information"),
            [new TemplateParam("Id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWirelessGatewayFirmwareInformationResponse>(),
            GetWirelessGatewayFirmwareInformationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Wireless Gateway Statistics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetWirelessGatewayStatisticsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWirelessGatewayStatisticsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets operating information about a wireless gateway.
    /// </remarks>
    public Task<GetWirelessGatewayStatisticsResponse> GetWirelessGatewayStatistics(GetWirelessGatewayStatisticsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-gateways/{WirelessGatewayId}/statistics"),
            [new TemplateParam("WirelessGatewayId", request.WirelessGatewayId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWirelessGatewayStatisticsResponse>(),
            GetWirelessGatewayStatisticsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Wireless Gateway Statistics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetWirelessGatewayStatisticsResponse"/> of <see cref="GetWirelessGatewayStatisticsError"/> instance.</returns>
    /// <remarks>
    /// Gets operating information about a wireless gateway.
    /// </remarks>
    public Task<ApiResult<GetWirelessGatewayStatisticsResponse, GetWirelessGatewayStatisticsError>> GetWirelessGatewayStatisticsAsResult(GetWirelessGatewayStatisticsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-gateways/{WirelessGatewayId}/statistics"),
            [new TemplateParam("WirelessGatewayId", request.WirelessGatewayId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWirelessGatewayStatisticsResponse>(),
            GetWirelessGatewayStatisticsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Named Shadows For Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNamedShadowsForThingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNamedShadowsForThingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the shadows for the specified thing. Requires permission to access the ListNamedShadowsForThing action.
    /// </remarks>
    public Task<ListNamedShadowsForThingResponse> ListNamedShadowsForThing(ListNamedShadowsForThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quaternary("/api/things/shadow/ListNamedShadowsForThing/{thingName}"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("nextToken", request.NextToken), new Param("pageSize", request.PageSize)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListNamedShadowsForThingResponse>(),
            ListNamedShadowsForThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Named Shadows For Thing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListNamedShadowsForThingResponse"/> of <see cref="ListNamedShadowsForThingError"/> instance.</returns>
    /// <remarks>
    /// Lists the shadows for the specified thing. Requires permission to access the ListNamedShadowsForThing action.
    /// </remarks>
    public Task<ApiResult<ListNamedShadowsForThingResponse, ListNamedShadowsForThingError>> ListNamedShadowsForThingAsResult(ListNamedShadowsForThingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quaternary("/api/things/shadow/ListNamedShadowsForThing/{thingName}"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("nextToken", request.NextToken), new Param("pageSize", request.PageSize)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListNamedShadowsForThingResponse>(),
            ListNamedShadowsForThingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Retained Messages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRetainedMessagesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRetainedMessagesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists summary information about the retained messages stored for the account. This action returns only the topic names of the retained messages. It doesn't return any message payloads. Although this action doesn't return a message payload, it can still incur messaging costs. To get the message payload of a retained message, call GetRetainedMessage with the topic name of the retained message. Requires permission to access the ListRetainedMessages action. For more information about messaging costs, see Amazon Web Services IoT Core pricing - Messaging.
    /// </remarks>
    public Task<ListRetainedMessagesResponse> ListRetainedMessages(ListRetainedMessagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quaternary("/retainedMessage"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRetainedMessagesResponse>(),
            ListRetainedMessagesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Retained Messages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListRetainedMessagesResponse"/> of <see cref="ListRetainedMessagesError"/> instance.</returns>
    /// <remarks>
    /// Lists summary information about the retained messages stored for the account. This action returns only the topic names of the retained messages. It doesn't return any message payloads. Although this action doesn't return a message payload, it can still incur messaging costs. To get the message payload of a retained message, call GetRetainedMessage with the topic name of the retained message. Requires permission to access the ListRetainedMessages action. For more information about messaging costs, see Amazon Web Services IoT Core pricing - Messaging.
    /// </remarks>
    public Task<ApiResult<ListRetainedMessagesResponse, ListRetainedMessagesError>> ListRetainedMessagesAsResult(ListRetainedMessagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quaternary("/retainedMessage"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRetainedMessagesResponse>(),
            ListRetainedMessagesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Sbom Validation Results
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSbomValidationResultsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSbomValidationResultsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The validation results for all software bill of materials (SBOM) attached to a specific software package version. Requires permission to access the ListSbomValidationResults action.
    /// </remarks>
    public Task<ListSbomValidationResultsResponse> ListSbomValidationResults(ListSbomValidationResultsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/packages/{packageName}/versions/{versionName}/sbom-validation-results"),
            [
                new TemplateParam("packageName", request.PackageName),
                new TemplateParam("versionName", request.VersionName),
            ],
            [
                new Param("validationResult", request.ValidationResult),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSbomValidationResultsResponse>(),
            ListSbomValidationResultsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Sbom Validation Results
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListSbomValidationResultsResponse"/> of <see cref="ListSbomValidationResultsError"/> instance.</returns>
    /// <remarks>
    /// The validation results for all software bill of materials (SBOM) attached to a specific software package version. Requires permission to access the ListSbomValidationResults action.
    /// </remarks>
    public Task<ApiResult<ListSbomValidationResultsResponse, ListSbomValidationResultsError>> ListSbomValidationResultsAsResult(ListSbomValidationResultsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/packages/{packageName}/versions/{versionName}/sbom-validation-results"),
            [
                new TemplateParam("packageName", request.PackageName),
                new TemplateParam("versionName", request.VersionName),
            ],
            [
                new Param("validationResult", request.ValidationResult),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSbomValidationResultsResponse>(),
            ListSbomValidationResultsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Subscriptions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSubscriptionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSubscriptionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all subscriptions for MQTT clients with active sessions, including offline clients with persistent sessions. Requires permission to access the ListSubscriptions action.
    /// </remarks>
    public Task<ListSubscriptionsResponse> ListSubscriptions(ListSubscriptionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quaternary("/connections/{clientId}/subscriptions"),
            [new TemplateParam("clientId", request.ClientId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSubscriptionsResponse>(),
            ListSubscriptionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Subscriptions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListSubscriptionsResponse"/> of <see cref="ListSubscriptionsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of all subscriptions for MQTT clients with active sessions, including offline clients with persistent sessions. Requires permission to access the ListSubscriptions action.
    /// </remarks>
    public Task<ApiResult<ListSubscriptionsResponse, ListSubscriptionsError>> ListSubscriptionsAsResult(ListSubscriptionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quaternary("/connections/{clientId}/subscriptions"),
            [new TemplateParam("clientId", request.ClientId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSubscriptionsResponse>(),
            ListSubscriptionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Thing Principals V2
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListThingPrincipalsV2Response"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListThingPrincipalsV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the principals associated with the specified thing. A principal can be an X.509 certificate or an Amazon Cognito ID. Requires permission to access the ListThingPrincipals action.
    /// </remarks>
    public Task<ListThingPrincipalsV2Response> ListThingPrincipalsV2(ListThingPrincipalsV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things/{thingName}/principals-v2"),
            [new TemplateParam("thingName", request.ThingName)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("thingPrincipalType", request.ThingPrincipalType),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingPrincipalsV2Response>(),
            ListThingPrincipalsV2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Thing Principals V2
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListThingPrincipalsV2Response"/> of <see cref="ListThingPrincipalsV2Error"/> instance.</returns>
    /// <remarks>
    /// Lists the principals associated with the specified thing. A principal can be an X.509 certificate or an Amazon Cognito ID. Requires permission to access the ListThingPrincipals action.
    /// </remarks>
    public Task<ApiResult<ListThingPrincipalsV2Response, ListThingPrincipalsV2Error>> ListThingPrincipalsV2AsResult(ListThingPrincipalsV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things/{thingName}/principals-v2"),
            [new TemplateParam("thingName", request.ThingName)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("thingPrincipalType", request.ThingPrincipalType),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingPrincipalsV2Response>(),
            ListThingPrincipalsV2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Tunnels
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all tunnels for an Amazon Web Services account. Tunnels are listed by creation time in descending order, newer tunnels will be listed before older tunnels. Requires permission to access the ListTunnels action.
    /// </remarks>
    public Task ListTunnels(ListTunnelsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Tertiary("/#ListTunnels"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Tunnels
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// List all tunnels for an Amazon Web Services account. Tunnels are listed by creation time in descending order, newer tunnels will be listed before older tunnels. Requires permission to access the ListTunnels action.
    /// </remarks>
    public Task<ApiResult<VoidResponse, RawError>> ListTunnelsAsResult(ListTunnelsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Tertiary("/#ListTunnels"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List V2Logging Levels
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListV2LoggingLevelsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListV2LoggingLevelsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists logging levels. Requires permission to access the ListV2LoggingLevels action.
    /// </remarks>
    public Task<ListV2LoggingLevelsResponse> ListV2LoggingLevels(ListV2LoggingLevelsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2LoggingLevel"),
            [],
            [
                new Param("targetType", request.TargetType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListV2LoggingLevelsResponse>(),
            ListV2LoggingLevelsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List V2Logging Levels
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListV2LoggingLevelsResponse"/> of <see cref="ListV2LoggingLevelsError"/> instance.</returns>
    /// <remarks>
    /// Lists logging levels. Requires permission to access the ListV2LoggingLevels action.
    /// </remarks>
    public Task<ApiResult<ListV2LoggingLevelsResponse, ListV2LoggingLevelsError>> ListV2LoggingLevelsAsResult(ListV2LoggingLevelsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2LoggingLevel"),
            [],
            [
                new Param("targetType", request.TargetType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListV2LoggingLevelsResponse>(),
            ListV2LoggingLevelsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Wireless Device Import Tasks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListWirelessDeviceImportTasksResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWirelessDeviceImportTasksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List of import tasks and summary information of onboarding status of devices in each import task.
    /// </remarks>
    public Task<ListWirelessDeviceImportTasksResponse> ListWirelessDeviceImportTasks(ListWirelessDeviceImportTasksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless_device_import_tasks"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListWirelessDeviceImportTasksResponse>(),
            ListWirelessDeviceImportTasksError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Wireless Device Import Tasks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListWirelessDeviceImportTasksResponse"/> of <see cref="ListWirelessDeviceImportTasksError"/> instance.</returns>
    /// <remarks>
    /// List of import tasks and summary information of onboarding status of devices in each import task.
    /// </remarks>
    public Task<ApiResult<ListWirelessDeviceImportTasksResponse, ListWirelessDeviceImportTasksError>> ListWirelessDeviceImportTasksAsResult(ListWirelessDeviceImportTasksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless_device_import_tasks"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListWirelessDeviceImportTasksResponse>(),
            ListWirelessDeviceImportTasksError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Open Tunnel
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpenTunnelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new tunnel, and returns two client access tokens for clients to use to connect to the IoT Secure Tunneling proxy server. Requires permission to access the OpenTunnel action.
    /// </remarks>
    public Task OpenTunnel(OpenTunnelOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Tertiary("/#OpenTunnel"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            OpenTunnelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Open Tunnel
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="OpenTunnelError"/> instance.</returns>
    /// <remarks>
    /// Creates a new tunnel, and returns two client access tokens for clients to use to connect to the IoT Secure Tunneling proxy server. Requires permission to access the OpenTunnel action.
    /// </remarks>
    public Task<ApiResult<VoidResponse, OpenTunnelError>> OpenTunnelAsResult(OpenTunnelOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Tertiary("/#OpenTunnel"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            OpenTunnelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Publish
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PublishError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Publishes an MQTT message. Requires permission to access the Publish action. For more information about MQTT messages, see MQTT Protocol in the IoT Developer Guide. For more information about messaging costs, see Amazon Web Services IoT Core pricing - Messaging.
    /// </remarks>
    public Task<string> Publish(PublishRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quaternary("/topics/{topic}"),
            [new TemplateParam("topic", request.Topic)],
            [
                new Param("qos", request.Qos),
                new Param("retain", request.Retain),
                new Param("contentType", request.ContentTypeQuery),
                new Param("responseTopic", request.ResponseTopic),
                new Param("messageExpiry", request.MessageExpiry),
            ],
            [
                new HeaderParam("x-amz-mqtt5-user-properties", request.XAmzMqtt5UserProperties),
                new HeaderParam("x-amz-mqtt5-payload-format-indicator", request.XAmzMqtt5PayloadFormatIndicator),
                new HeaderParam("x-amz-mqtt5-correlation-data", request.XAmzMqtt5CorrelationData),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            PublishError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Publish
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="PublishError"/> instance.</returns>
    /// <remarks>
    /// Publishes an MQTT message. Requires permission to access the Publish action. For more information about MQTT messages, see MQTT Protocol in the IoT Developer Guide. For more information about messaging costs, see Amazon Web Services IoT Core pricing - Messaging.
    /// </remarks>
    public Task<ApiResult<string, PublishError>> PublishAsResult(PublishRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quaternary("/topics/{topic}"),
            [new TemplateParam("topic", request.Topic)],
            [
                new Param("qos", request.Qos),
                new Param("retain", request.Retain),
                new Param("contentType", request.ContentTypeQuery),
                new Param("responseTopic", request.ResponseTopic),
                new Param("messageExpiry", request.MessageExpiry),
            ],
            [
                new HeaderParam("x-amz-mqtt5-user-properties", request.XAmzMqtt5UserProperties),
                new HeaderParam("x-amz-mqtt5-payload-format-indicator", request.XAmzMqtt5PayloadFormatIndicator),
                new HeaderParam("x-amz-mqtt5-correlation-data", request.XAmzMqtt5CorrelationData),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            PublishError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Rotate Tunnel Access Token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RotateTunnelAccessTokenError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Revokes the current client access token (CAT) and returns new CAT for clients to use when reconnecting to secure tunneling to access the same tunnel. Requires permission to access the RotateTunnelAccessToken action. Rotating the CAT doesn't extend the tunnel duration. For example, say the tunnel duration is 12 hours and the tunnel has already been open for 4 hours. When you rotate the access tokens, the new tokens that are generated can only be used for the remaining 8 hours.
    /// </remarks>
    public Task RotateTunnelAccessToken(RotateTunnelAccessTokenOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Tertiary("/#RotateTunnelAccessToken"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RotateTunnelAccessTokenError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Rotate Tunnel Access Token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="RotateTunnelAccessTokenError"/> instance.</returns>
    /// <remarks>
    /// Revokes the current client access token (CAT) and returns new CAT for clients to use when reconnecting to secure tunneling to access the same tunnel. Requires permission to access the RotateTunnelAccessToken action. Rotating the CAT doesn't extend the tunnel duration. For example, say the tunnel duration is 12 hours and the tunnel has already been open for 4 hours. When you rotate the access tokens, the new tokens that are generated can only be used for the remaining 8 hours.
    /// </remarks>
    public Task<ApiResult<VoidResponse, RotateTunnelAccessTokenError>> RotateTunnelAccessTokenAsResult(RotateTunnelAccessTokenOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Tertiary("/#RotateTunnelAccessToken"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RotateTunnelAccessTokenError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send Direct Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SendDirectMessageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SendDirectMessageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sends an MQTT message directly to a specific client identified by its client ID. SendDirectMessage targets a single client ID. The receiving client does not need to subscribe to the topic, but the receiver's policy must allow iot:Receive on the specified topic. Requires permission to access the SendDirectMessage action. For more information about messaging costs, see Amazon Web Services IoT Core pricing.
    /// </remarks>
    public Task<SendDirectMessageResponse> SendDirectMessage(SendDirectMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quaternary("/connections/{clientId}/messages"),
            [new TemplateParam("clientId", request.ClientId)],
            [
                new Param("topic", request.Topic),
                new Param("contentType", request.ContentTypeQuery),
                new Param("responseTopic", request.ResponseTopic),
                new Param("confirmation", request.Confirmation),
                new Param("timeout", request.Timeout),
            ],
            [
                new HeaderParam("x-amz-mqtt5-user-properties", request.XAmzMqtt5UserProperties),
                new HeaderParam("x-amz-mqtt5-payload-format-indicator", request.XAmzMqtt5PayloadFormatIndicator),
                new HeaderParam("x-amz-mqtt5-correlation-data", request.XAmzMqtt5CorrelationData),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SendDirectMessageResponse>(),
            SendDirectMessageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send Direct Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SendDirectMessageResponse"/> of <see cref="SendDirectMessageError"/> instance.</returns>
    /// <remarks>
    /// Sends an MQTT message directly to a specific client identified by its client ID. SendDirectMessage targets a single client ID. The receiving client does not need to subscribe to the topic, but the receiver's policy must allow iot:Receive on the specified topic. Requires permission to access the SendDirectMessage action. For more information about messaging costs, see Amazon Web Services IoT Core pricing.
    /// </remarks>
    public Task<ApiResult<SendDirectMessageResponse, SendDirectMessageError>> SendDirectMessageAsResult(SendDirectMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quaternary("/connections/{clientId}/messages"),
            [new TemplateParam("clientId", request.ClientId)],
            [
                new Param("topic", request.Topic),
                new Param("contentType", request.ContentTypeQuery),
                new Param("responseTopic", request.ResponseTopic),
                new Param("confirmation", request.Confirmation),
                new Param("timeout", request.Timeout),
            ],
            [
                new HeaderParam("x-amz-mqtt5-user-properties", request.XAmzMqtt5UserProperties),
                new HeaderParam("x-amz-mqtt5-payload-format-indicator", request.XAmzMqtt5PayloadFormatIndicator),
                new HeaderParam("x-amz-mqtt5-correlation-data", request.XAmzMqtt5CorrelationData),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SendDirectMessageResponse>(),
            SendDirectMessageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set V2Logging Level
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SetV2LoggingLevelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sets the logging level. Requires permission to access the SetV2LoggingLevel action.
    /// </remarks>
    public Task<string> SetV2LoggingLevel(SetV2LoggingLevelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2LoggingLevel"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            SetV2LoggingLevelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set V2Logging Level
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="SetV2LoggingLevelError"/> instance.</returns>
    /// <remarks>
    /// Sets the logging level. Requires permission to access the SetV2LoggingLevel action.
    /// </remarks>
    public Task<ApiResult<string, SetV2LoggingLevelError>> SetV2LoggingLevelAsResult(SetV2LoggingLevelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2LoggingLevel"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            SetV2LoggingLevelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set V2Logging Options
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SetV2LoggingOptionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sets the logging options for the V2 logging service. Requires permission to access the SetV2LoggingOptions action.
    /// </remarks>
    public Task<string> SetV2LoggingOptions(SetV2LoggingOptionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2LoggingOptions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            SetV2LoggingOptionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set V2Logging Options
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="SetV2LoggingOptionsError"/> instance.</returns>
    /// <remarks>
    /// Sets the logging options for the V2 logging service. Requires permission to access the SetV2LoggingOptions action.
    /// </remarks>
    public Task<ApiResult<string, SetV2LoggingOptionsError>> SetV2LoggingOptionsAsResult(SetV2LoggingOptionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v2LoggingOptions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            SetV2LoggingOptionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Bulk Associate Wireless Device With Multicast Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartBulkAssociateWirelessDeviceWithMulticastGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a bulk association of all qualifying wireless devices with a multicast group.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> StartBulkAssociateWirelessDeviceWithMulticastGroup(StartBulkAssociateWirelessDeviceWithMulticastGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/multicast-groups/{Id}/bulk"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StartBulkAssociateWirelessDeviceWithMulticastGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Bulk Associate Wireless Device With Multicast Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="StartBulkAssociateWirelessDeviceWithMulticastGroupError"/> instance.</returns>
    /// <remarks>
    /// Starts a bulk association of all qualifying wireless devices with a multicast group.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StartBulkAssociateWirelessDeviceWithMulticastGroupError>> StartBulkAssociateWirelessDeviceWithMulticastGroupAsResult(StartBulkAssociateWirelessDeviceWithMulticastGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/multicast-groups/{Id}/bulk"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StartBulkAssociateWirelessDeviceWithMulticastGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Bulk Disassociate Wireless Device From Multicast Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartBulkDisassociateWirelessDeviceFromMulticastGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a bulk disassociatin of all qualifying wireless devices from a multicast group.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> StartBulkDisassociateWirelessDeviceFromMulticastGroup(StartBulkDisassociateWirelessDeviceFromMulticastGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/multicast-groups/{Id}/bulk"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StartBulkDisassociateWirelessDeviceFromMulticastGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Bulk Disassociate Wireless Device From Multicast Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="StartBulkDisassociateWirelessDeviceFromMulticastGroupError"/> instance.</returns>
    /// <remarks>
    /// Starts a bulk disassociatin of all qualifying wireless devices from a multicast group.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StartBulkDisassociateWirelessDeviceFromMulticastGroupError>> StartBulkDisassociateWirelessDeviceFromMulticastGroupAsResult(StartBulkDisassociateWirelessDeviceFromMulticastGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/multicast-groups/{Id}/bulk"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StartBulkDisassociateWirelessDeviceFromMulticastGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Single Wireless Device Import Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartSingleWirelessDeviceImportTaskResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartSingleWirelessDeviceImportTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Start import task for a single wireless device.
    /// </remarks>
    public Task<StartSingleWirelessDeviceImportTaskResponse> StartSingleWirelessDeviceImportTask(StartSingleWirelessDeviceImportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless_single_device_import_task"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartSingleWirelessDeviceImportTaskResponse>(),
            StartSingleWirelessDeviceImportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Single Wireless Device Import Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartSingleWirelessDeviceImportTaskResponse"/> of <see cref="StartSingleWirelessDeviceImportTaskError"/> instance.</returns>
    /// <remarks>
    /// Start import task for a single wireless device.
    /// </remarks>
    public Task<ApiResult<StartSingleWirelessDeviceImportTaskResponse, StartSingleWirelessDeviceImportTaskError>> StartSingleWirelessDeviceImportTaskAsResult(StartSingleWirelessDeviceImportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless_single_device_import_task"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartSingleWirelessDeviceImportTaskResponse>(),
            StartSingleWirelessDeviceImportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Suite Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopSuiteRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops a Device Advisor test suite run that is currently running. Requires permission to access the StopSuiteRun action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> StopSuiteRun(StopSuiteRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quinary("/suiteDefinitions/{suiteDefinitionId}/suiteRuns/{suiteRunId}/stop"),
            [
                new TemplateParam("suiteDefinitionId", request.SuiteDefinitionId),
                new TemplateParam("suiteRunId", request.SuiteRunId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StopSuiteRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Suite Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="StopSuiteRunError"/> instance.</returns>
    /// <remarks>
    /// Stops a Device Advisor test suite run that is currently running. Requires permission to access the StopSuiteRun action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopSuiteRunError>> StopSuiteRunAsResult(StopSuiteRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quinary("/suiteDefinitions/{suiteDefinitionId}/suiteRuns/{suiteRunId}/stop"),
            [
                new TemplateParam("suiteDefinitionId", request.SuiteDefinitionId),
                new TemplateParam("suiteRunId", request.SuiteRunId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StopSuiteRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Test Wireless Device
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TestWirelessDeviceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TestWirelessDeviceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Simulates a provisioned device by sending an uplink data payload of Hello.
    /// </remarks>
    public Task<TestWirelessDeviceResponse> TestWirelessDevice(TestWirelessDeviceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-devices/{Id}/test"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<TestWirelessDeviceResponse>(),
            TestWirelessDeviceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Test Wireless Device
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TestWirelessDeviceResponse"/> of <see cref="TestWirelessDeviceError"/> instance.</returns>
    /// <remarks>
    /// Simulates a provisioned device by sending an uplink data payload of Hello.
    /// </remarks>
    public Task<ApiResult<TestWirelessDeviceResponse, TestWirelessDeviceError>> TestWirelessDeviceAsResult(TestWirelessDeviceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-devices/{Id}/test"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<TestWirelessDeviceResponse>(),
            TestWirelessDeviceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Encryption Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateEncryptionConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the encryption configuration. By default, Amazon Web Services IoT Core encrypts your data at rest using Amazon Web Services owned keys. Amazon Web Services IoT Core also supports symmetric customer managed keys from Key Management Service (KMS). With customer managed keys, you create, own, and manage the KMS keys in your Amazon Web Services account. Before using this API, you must set up permissions for Amazon Web Services IoT Core to access KMS. For more information, see Data encryption at rest in the Amazon Web Services IoT Core Developer Guide.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateEncryptionConfiguration(UpdateEncryptionConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/encryption-configuration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateEncryptionConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Encryption Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateEncryptionConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Updates the encryption configuration. By default, Amazon Web Services IoT Core encrypts your data at rest using Amazon Web Services owned keys. Amazon Web Services IoT Core also supports symmetric customer managed keys from Key Management Service (KMS). With customer managed keys, you create, own, and manage the KMS keys in your Amazon Web Services account. Before using this API, you must set up permissions for Amazon Web Services IoT Core to access KMS. For more information, see Data encryption at rest in the Amazon Web Services IoT Core Developer Guide.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateEncryptionConfigurationError>> UpdateEncryptionConfigurationAsResult(UpdateEncryptionConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/encryption-configuration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateEncryptionConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Event Configuration By Resource Types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateEventConfigurationByResourceTypesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update the event configuration based on resource types.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateEventConfigurationByResourceTypes(UpdateEventConfigurationByResourceTypesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/event-configurations-resource-types"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateEventConfigurationByResourceTypesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Event Configuration By Resource Types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateEventConfigurationByResourceTypesError"/> instance.</returns>
    /// <remarks>
    /// Update the event configuration based on resource types.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateEventConfigurationByResourceTypesError>> UpdateEventConfigurationByResourceTypesAsResult(UpdateEventConfigurationByResourceTypesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/event-configurations-resource-types"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateEventConfigurationByResourceTypesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Metric Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateMetricConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update the summary metric configuration.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateMetricConfiguration(UpdateMetricConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/metric-configuration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateMetricConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Metric Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateMetricConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Update the summary metric configuration.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateMetricConfigurationError>> UpdateMetricConfigurationAsResult(UpdateMetricConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/metric-configuration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateMetricConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Package Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePackageConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the software package configuration. Requires permission to access the UpdatePackageConfiguration and iam:PassRole actions.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdatePackageConfiguration(UpdatePackageConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/package-configuration"),
            [],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdatePackageConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Package Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdatePackageConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Updates the software package configuration. Requires permission to access the UpdatePackageConfiguration and iam:PassRole actions.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdatePackageConfigurationError>> UpdatePackageConfigurationAsResult(UpdatePackageConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/package-configuration"),
            [],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdatePackageConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Position
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePositionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update the position information of a resource. This action is no longer supported. Calls to update the position information should use the UpdateResourcePosition API operation instead.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdatePosition(UpdatePositionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/positions/{ResourceIdentifier}"),
            [new TemplateParam("ResourceIdentifier", request.ResourceIdentifier)],
            [new Param("resourceType", request.ResourceType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdatePositionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Position
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdatePositionError"/> instance.</returns>
    /// <remarks>
    /// Update the position information of a resource. This action is no longer supported. Calls to update the position information should use the UpdateResourcePosition API operation instead.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdatePositionError>> UpdatePositionAsResult(UpdatePositionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/positions/{ResourceIdentifier}"),
            [new TemplateParam("ResourceIdentifier", request.ResourceIdentifier)],
            [new Param("resourceType", request.ResourceType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdatePositionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Resource Position
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateResourcePositionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update the position information of a given wireless device or a wireless gateway resource. The position coordinates are based on the World Geodetic System (WGS84).
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateResourcePosition(UpdateResourcePositionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/resource-positions/{ResourceIdentifier}"),
            [new TemplateParam("ResourceIdentifier", request.ResourceIdentifier)],
            [new Param("resourceType", request.ResourceType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateResourcePositionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Resource Position
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateResourcePositionError"/> instance.</returns>
    /// <remarks>
    /// Update the position information of a given wireless device or a wireless gateway resource. The position coordinates are based on the World Geodetic System (WGS84).
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateResourcePositionError>> UpdateResourcePositionAsResult(UpdateResourcePositionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/resource-positions/{ResourceIdentifier}"),
            [new TemplateParam("ResourceIdentifier", request.ResourceIdentifier)],
            [new Param("resourceType", request.ResourceType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateResourcePositionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
