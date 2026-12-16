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
using AmazonIotCore.Requests.WirelessDevices;

namespace AmazonIotCore.Api;

public sealed class WirelessDevices
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal WirelessDevices(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Wireless Device With Fuota Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateWirelessDeviceWithFuotaTask2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associate a wireless device with a FUOTA task.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AssociateWirelessDeviceWithFuotaTask2(AssociateWirelessDeviceWithFuotaTask2Request request,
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
            AssociateWirelessDeviceWithFuotaTask2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Wireless Device With Fuota Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="AssociateWirelessDeviceWithFuotaTask2Error"/> instance.</returns>
    /// <remarks>
    /// Associate a wireless device with a FUOTA task.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateWirelessDeviceWithFuotaTask2Error>> AssociateWirelessDeviceWithFuotaTask2AsResult(AssociateWirelessDeviceWithFuotaTask2Request request,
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
            AssociateWirelessDeviceWithFuotaTask2Error.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateWirelessDeviceWithMulticastGroup2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a wireless device with a multicast group.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AssociateWirelessDeviceWithMulticastGroup2(AssociateWirelessDeviceWithMulticastGroup2Request request,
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
            AssociateWirelessDeviceWithMulticastGroup2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Wireless Device With Multicast Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="AssociateWirelessDeviceWithMulticastGroup2Error"/> instance.</returns>
    /// <remarks>
    /// Associates a wireless device with a multicast group.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateWirelessDeviceWithMulticastGroup2Error>> AssociateWirelessDeviceWithMulticastGroup2AsResult(AssociateWirelessDeviceWithMulticastGroup2Request request,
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
            AssociateWirelessDeviceWithMulticastGroup2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Wireless Device
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateWirelessDeviceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateWirelessDeviceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provisions a wireless device.
    /// </remarks>
    public Task<CreateWirelessDeviceResponse> CreateWirelessDevice(CreateWirelessDeviceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-devices"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateWirelessDeviceResponse>(),
            CreateWirelessDeviceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Wireless Device
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateWirelessDeviceResponse"/> of <see cref="CreateWirelessDeviceError"/> instance.</returns>
    /// <remarks>
    /// Provisions a wireless device.
    /// </remarks>
    public Task<ApiResult<CreateWirelessDeviceResponse, CreateWirelessDeviceError>> CreateWirelessDeviceAsResult(CreateWirelessDeviceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-devices"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateWirelessDeviceResponse>(),
            CreateWirelessDeviceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Wireless Device
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteWirelessDeviceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a wireless device.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteWirelessDevice(DeleteWirelessDeviceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-devices/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteWirelessDeviceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Wireless Device
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteWirelessDeviceError"/> instance.</returns>
    /// <remarks>
    /// Deletes a wireless device.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteWirelessDeviceError>> DeleteWirelessDeviceAsResult(DeleteWirelessDeviceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-devices/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteWirelessDeviceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Wireless Device From Fuota Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateWirelessDeviceFromFuotaTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a wireless device from a FUOTA task.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DisassociateWirelessDeviceFromFuotaTask(DisassociateWirelessDeviceFromFuotaTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/fuota-tasks/{Id}/wireless-devices/{WirelessDeviceId}"),
            [new TemplateParam("Id", request.Id), new TemplateParam("WirelessDeviceId", request.WirelessDeviceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateWirelessDeviceFromFuotaTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Wireless Device From Fuota Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DisassociateWirelessDeviceFromFuotaTaskError"/> instance.</returns>
    /// <remarks>
    /// Disassociates a wireless device from a FUOTA task.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateWirelessDeviceFromFuotaTaskError>> DisassociateWirelessDeviceFromFuotaTaskAsResult(DisassociateWirelessDeviceFromFuotaTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/fuota-tasks/{Id}/wireless-devices/{WirelessDeviceId}"),
            [new TemplateParam("Id", request.Id), new TemplateParam("WirelessDeviceId", request.WirelessDeviceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateWirelessDeviceFromFuotaTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Wireless Device From Multicast Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateWirelessDeviceFromMulticastGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a wireless device from a multicast group.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DisassociateWirelessDeviceFromMulticastGroup(DisassociateWirelessDeviceFromMulticastGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/multicast-groups/{Id}/wireless-devices/{WirelessDeviceId}"),
            [new TemplateParam("Id", request.Id), new TemplateParam("WirelessDeviceId", request.WirelessDeviceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateWirelessDeviceFromMulticastGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Wireless Device From Multicast Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DisassociateWirelessDeviceFromMulticastGroupError"/> instance.</returns>
    /// <remarks>
    /// Disassociates a wireless device from a multicast group.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateWirelessDeviceFromMulticastGroupError>> DisassociateWirelessDeviceFromMulticastGroupAsResult(DisassociateWirelessDeviceFromMulticastGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/multicast-groups/{Id}/wireless-devices/{WirelessDeviceId}"),
            [new TemplateParam("Id", request.Id), new TemplateParam("WirelessDeviceId", request.WirelessDeviceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateWirelessDeviceFromMulticastGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Wireless Device
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetWirelessDeviceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWirelessDeviceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a wireless device.
    /// </remarks>
    public Task<GetWirelessDeviceResponse> GetWirelessDevice(GetWirelessDeviceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-devices/{Identifier}"),
            [new TemplateParam("Identifier", request.Identifier)],
            [new Param("identifierType", request.IdentifierType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWirelessDeviceResponse>(),
            GetWirelessDeviceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Wireless Device
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetWirelessDeviceResponse"/> of <see cref="GetWirelessDeviceError"/> instance.</returns>
    /// <remarks>
    /// Gets information about a wireless device.
    /// </remarks>
    public Task<ApiResult<GetWirelessDeviceResponse, GetWirelessDeviceError>> GetWirelessDeviceAsResult(GetWirelessDeviceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-devices/{Identifier}"),
            [new TemplateParam("Identifier", request.Identifier)],
            [new Param("identifierType", request.IdentifierType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWirelessDeviceResponse>(),
            GetWirelessDeviceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Wireless Devices
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListWirelessDevicesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWirelessDevicesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the wireless devices registered to your AWS account.
    /// </remarks>
    public Task<ListWirelessDevicesResponse> ListWirelessDevices(ListWirelessDevicesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-devices"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("destinationName", request.DestinationName),
                new Param("deviceProfileId", request.DeviceProfileId),
                new Param("serviceProfileId", request.ServiceProfileId),
                new Param("wirelessDeviceType", request.WirelessDeviceType),
                new Param("fuotaTaskId", request.FuotaTaskId),
                new Param("multicastGroupId", request.MulticastGroupId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListWirelessDevicesResponse>(),
            ListWirelessDevicesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Wireless Devices
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListWirelessDevicesResponse"/> of <see cref="ListWirelessDevicesError"/> instance.</returns>
    /// <remarks>
    /// Lists the wireless devices registered to your AWS account.
    /// </remarks>
    public Task<ApiResult<ListWirelessDevicesResponse, ListWirelessDevicesError>> ListWirelessDevicesAsResult(ListWirelessDevicesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-devices"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("destinationName", request.DestinationName),
                new Param("deviceProfileId", request.DeviceProfileId),
                new Param("serviceProfileId", request.ServiceProfileId),
                new Param("wirelessDeviceType", request.WirelessDeviceType),
                new Param("fuotaTaskId", request.FuotaTaskId),
                new Param("multicastGroupId", request.MulticastGroupId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListWirelessDevicesResponse>(),
            ListWirelessDevicesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Wireless Device
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateWirelessDeviceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates properties of a wireless device.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateWirelessDevice(UpdateWirelessDeviceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-devices/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateWirelessDeviceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Wireless Device
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateWirelessDeviceError"/> instance.</returns>
    /// <remarks>
    /// Updates properties of a wireless device.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateWirelessDeviceError>> UpdateWirelessDeviceAsResult(UpdateWirelessDeviceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-devices/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateWirelessDeviceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
