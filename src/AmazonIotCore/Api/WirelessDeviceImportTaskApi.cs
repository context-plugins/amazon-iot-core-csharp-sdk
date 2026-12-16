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
using AmazonIotCore.Requests.WirelessDeviceImportTaskApi;

namespace AmazonIotCore.Api;

public sealed class WirelessDeviceImportTaskApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal WirelessDeviceImportTaskApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Wireless Device Import Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteWirelessDeviceImportTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an import task.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteWirelessDeviceImportTask(DeleteWirelessDeviceImportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless_device_import_task/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteWirelessDeviceImportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Wireless Device Import Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteWirelessDeviceImportTaskError"/> instance.</returns>
    /// <remarks>
    /// Delete an import task.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteWirelessDeviceImportTaskError>> DeleteWirelessDeviceImportTaskAsResult(DeleteWirelessDeviceImportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless_device_import_task/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteWirelessDeviceImportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Wireless Device Import Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetWirelessDeviceImportTaskResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWirelessDeviceImportTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get information about an import task and count of device onboarding summary information for the import task.
    /// </remarks>
    public Task<GetWirelessDeviceImportTaskResponse> GetWirelessDeviceImportTask(GetWirelessDeviceImportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless_device_import_task/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWirelessDeviceImportTaskResponse>(),
            GetWirelessDeviceImportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Wireless Device Import Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetWirelessDeviceImportTaskResponse"/> of <see cref="GetWirelessDeviceImportTaskError"/> instance.</returns>
    /// <remarks>
    /// Get information about an import task and count of device onboarding summary information for the import task.
    /// </remarks>
    public Task<ApiResult<GetWirelessDeviceImportTaskResponse, GetWirelessDeviceImportTaskError>> GetWirelessDeviceImportTaskAsResult(GetWirelessDeviceImportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless_device_import_task/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWirelessDeviceImportTaskResponse>(),
            GetWirelessDeviceImportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Devices For Wireless Device Import Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDevicesForWirelessDeviceImportTaskResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDevicesForWirelessDeviceImportTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List the Sidewalk devices in an import task and their onboarding status.
    /// </remarks>
    public Task<ListDevicesForWirelessDeviceImportTaskResponse> ListDevicesForWirelessDeviceImportTask(ListDevicesForWirelessDeviceImportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless_device_import_task"),
            [],
            [
                new Param("id", request.Id),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("status", request.Status),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDevicesForWirelessDeviceImportTaskResponse>(),
            ListDevicesForWirelessDeviceImportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Devices For Wireless Device Import Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDevicesForWirelessDeviceImportTaskResponse"/> of <see cref="ListDevicesForWirelessDeviceImportTaskError"/> instance.</returns>
    /// <remarks>
    /// List the Sidewalk devices in an import task and their onboarding status.
    /// </remarks>
    public Task<ApiResult<ListDevicesForWirelessDeviceImportTaskResponse, ListDevicesForWirelessDeviceImportTaskError>> ListDevicesForWirelessDeviceImportTaskAsResult(ListDevicesForWirelessDeviceImportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless_device_import_task"),
            [],
            [
                new Param("id", request.Id),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("status", request.Status),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDevicesForWirelessDeviceImportTaskResponse>(),
            ListDevicesForWirelessDeviceImportTaskError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListWirelessDeviceImportTasks2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List of import tasks and summary information of onboarding status of devices in each import task.
    /// </remarks>
    public Task<ListWirelessDeviceImportTasksResponse> ListWirelessDeviceImportTasks2(ListWirelessDeviceImportTasks2Request request,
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
            ListWirelessDeviceImportTasks2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Wireless Device Import Tasks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListWirelessDeviceImportTasksResponse"/> of <see cref="ListWirelessDeviceImportTasks2Error"/> instance.</returns>
    /// <remarks>
    /// List of import tasks and summary information of onboarding status of devices in each import task.
    /// </remarks>
    public Task<ApiResult<ListWirelessDeviceImportTasksResponse, ListWirelessDeviceImportTasks2Error>> ListWirelessDeviceImportTasks2AsResult(ListWirelessDeviceImportTasks2Request request,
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
            ListWirelessDeviceImportTasks2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Wireless Device Import Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartWirelessDeviceImportTaskResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartWirelessDeviceImportTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Start import task for provisioning Sidewalk devices in bulk using an S3 CSV file.
    /// </remarks>
    public Task<StartWirelessDeviceImportTaskResponse> StartWirelessDeviceImportTask(StartWirelessDeviceImportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless_device_import_task"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartWirelessDeviceImportTaskResponse>(),
            StartWirelessDeviceImportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Wireless Device Import Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartWirelessDeviceImportTaskResponse"/> of <see cref="StartWirelessDeviceImportTaskError"/> instance.</returns>
    /// <remarks>
    /// Start import task for provisioning Sidewalk devices in bulk using an S3 CSV file.
    /// </remarks>
    public Task<ApiResult<StartWirelessDeviceImportTaskResponse, StartWirelessDeviceImportTaskError>> StartWirelessDeviceImportTaskAsResult(StartWirelessDeviceImportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless_device_import_task"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartWirelessDeviceImportTaskResponse>(),
            StartWirelessDeviceImportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Wireless Device Import Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateWirelessDeviceImportTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an import task to add more devices to the task.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateWirelessDeviceImportTask(UpdateWirelessDeviceImportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless_device_import_task/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateWirelessDeviceImportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Wireless Device Import Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateWirelessDeviceImportTaskError"/> instance.</returns>
    /// <remarks>
    /// Update an import task to add more devices to the task.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateWirelessDeviceImportTaskError>> UpdateWirelessDeviceImportTaskAsResult(UpdateWirelessDeviceImportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless_device_import_task/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateWirelessDeviceImportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
