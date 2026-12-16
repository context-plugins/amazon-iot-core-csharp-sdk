using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonIotCore.Core;
using AmazonIotCore.Core.Exceptions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Core.Request;
using AmazonIotCore.Core.Response;
using AmazonIotCore.Errors;
using AmazonIotCore.Models;
using AmazonIotCore.Requests.Shadows;

namespace AmazonIotCore.Api;

public sealed class Shadows
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Shadows(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Thing Shadow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteThingShadowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteThingShadowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the shadow for the specified thing. Requires permission to access the DeleteThingShadow action. For more information, see DeleteThingShadow in the IoT Developer Guide.
    /// </remarks>
    public Task<DeleteThingShadowResponse> DeleteThingShadow(DeleteThingShadowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quaternary("/things/{thingName}/shadow"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("name", request.Name)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteThingShadowResponse>(),
            DeleteThingShadowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Thing Shadow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteThingShadowResponse"/> of <see cref="DeleteThingShadowError"/> instance.</returns>
    /// <remarks>
    /// Deletes the shadow for the specified thing. Requires permission to access the DeleteThingShadow action. For more information, see DeleteThingShadow in the IoT Developer Guide.
    /// </remarks>
    public Task<ApiResult<DeleteThingShadowResponse, DeleteThingShadowError>> DeleteThingShadowAsResult(DeleteThingShadowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quaternary("/things/{thingName}/shadow"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("name", request.Name)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteThingShadowResponse>(),
            DeleteThingShadowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Thing Shadow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetThingShadowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetThingShadowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the shadow for the specified thing. Requires permission to access the GetThingShadow action. For more information, see GetThingShadow in the IoT Developer Guide.
    /// </remarks>
    public Task<GetThingShadowResponse> GetThingShadow(GetThingShadowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quaternary("/things/{thingName}/shadow"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("name", request.Name)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetThingShadowResponse>(),
            GetThingShadowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Thing Shadow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetThingShadowResponse"/> of <see cref="GetThingShadowError"/> instance.</returns>
    /// <remarks>
    /// Gets the shadow for the specified thing. Requires permission to access the GetThingShadow action. For more information, see GetThingShadow in the IoT Developer Guide.
    /// </remarks>
    public Task<ApiResult<GetThingShadowResponse, GetThingShadowError>> GetThingShadowAsResult(GetThingShadowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quaternary("/things/{thingName}/shadow"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("name", request.Name)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetThingShadowResponse>(),
            GetThingShadowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Thing Shadow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateThingShadowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateThingShadowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the shadow for the specified thing. Requires permission to access the UpdateThingShadow action. For more information, see UpdateThingShadow in the IoT Developer Guide.
    /// </remarks>
    public Task<UpdateThingShadowResponse> UpdateThingShadow(UpdateThingShadowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Quaternary("/things/{thingName}/shadow"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("name", request.Name)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateThingShadowResponse>(),
            UpdateThingShadowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Thing Shadow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateThingShadowResponse"/> of <see cref="UpdateThingShadowError"/> instance.</returns>
    /// <remarks>
    /// Updates the shadow for the specified thing. Requires permission to access the UpdateThingShadow action. For more information, see UpdateThingShadow in the IoT Developer Guide.
    /// </remarks>
    public Task<ApiResult<UpdateThingShadowResponse, UpdateThingShadowError>> UpdateThingShadowAsResult(UpdateThingShadowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Quaternary("/things/{thingName}/shadow"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("name", request.Name)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateThingShadowResponse>(),
            UpdateThingShadowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
