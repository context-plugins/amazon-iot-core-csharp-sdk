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
using AmazonIotCore.Requests.Data;

namespace AmazonIotCore.Api;

public sealed class Data
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Data(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Queued Messages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteQueuedMessagesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove queued messages from the downlink queue.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteQueuedMessages(DeleteQueuedMessagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-devices/{Id}/data"),
            [new TemplateParam("Id", request.Id)],
            [new Param("messageId", request.MessageId), new Param("WirelessDeviceType", request.WirelessDeviceType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteQueuedMessagesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Queued Messages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteQueuedMessagesError"/> instance.</returns>
    /// <remarks>
    /// Remove queued messages from the downlink queue.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteQueuedMessagesError>> DeleteQueuedMessagesAsResult(DeleteQueuedMessagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-devices/{Id}/data"),
            [new TemplateParam("Id", request.Id)],
            [new Param("messageId", request.MessageId), new Param("WirelessDeviceType", request.WirelessDeviceType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteQueuedMessagesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Queued Messages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListQueuedMessagesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListQueuedMessagesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List queued messages in the downlink queue.
    /// </remarks>
    public Task<ListQueuedMessagesResponse> ListQueuedMessages(ListQueuedMessagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-devices/{Id}/data"),
            [new TemplateParam("Id", request.Id)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("WirelessDeviceType", request.WirelessDeviceType),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListQueuedMessagesResponse>(),
            ListQueuedMessagesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Queued Messages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListQueuedMessagesResponse"/> of <see cref="ListQueuedMessagesError"/> instance.</returns>
    /// <remarks>
    /// List queued messages in the downlink queue.
    /// </remarks>
    public Task<ApiResult<ListQueuedMessagesResponse, ListQueuedMessagesError>> ListQueuedMessagesAsResult(ListQueuedMessagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-devices/{Id}/data"),
            [new TemplateParam("Id", request.Id)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("WirelessDeviceType", request.WirelessDeviceType),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListQueuedMessagesResponse>(),
            ListQueuedMessagesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send Data To Multicast Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SendDataToMulticastGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SendDataToMulticastGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sends the specified data to a multicast group.
    /// </remarks>
    public Task<SendDataToMulticastGroupResponse> SendDataToMulticastGroup(SendDataToMulticastGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/multicast-groups/{Id}/data"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SendDataToMulticastGroupResponse>(),
            SendDataToMulticastGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send Data To Multicast Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SendDataToMulticastGroupResponse"/> of <see cref="SendDataToMulticastGroupError"/> instance.</returns>
    /// <remarks>
    /// Sends the specified data to a multicast group.
    /// </remarks>
    public Task<ApiResult<SendDataToMulticastGroupResponse, SendDataToMulticastGroupError>> SendDataToMulticastGroupAsResult(SendDataToMulticastGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/multicast-groups/{Id}/data"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SendDataToMulticastGroupResponse>(),
            SendDataToMulticastGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send Data To Wireless Device
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SendDataToWirelessDeviceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SendDataToWirelessDeviceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sends a decrypted application data frame to a device.
    /// </remarks>
    public Task<SendDataToWirelessDeviceResponse> SendDataToWirelessDevice(SendDataToWirelessDeviceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-devices/{Id}/data"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SendDataToWirelessDeviceResponse>(),
            SendDataToWirelessDeviceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send Data To Wireless Device
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SendDataToWirelessDeviceResponse"/> of <see cref="SendDataToWirelessDeviceError"/> instance.</returns>
    /// <remarks>
    /// Sends a decrypted application data frame to a device.
    /// </remarks>
    public Task<ApiResult<SendDataToWirelessDeviceResponse, SendDataToWirelessDeviceError>> SendDataToWirelessDeviceAsResult(SendDataToWirelessDeviceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-devices/{Id}/data"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SendDataToWirelessDeviceResponse>(),
            SendDataToWirelessDeviceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
