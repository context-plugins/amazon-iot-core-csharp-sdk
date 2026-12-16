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
using AmazonIotCore.Requests.Principals;

namespace AmazonIotCore.Api;

public sealed class Principals
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Principals(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Attach Thing Principal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AttachThingPrincipalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Attaches the specified principal to the specified thing. A principal can be X.509 certificates, Amazon Cognito identities or federated identities. Requires permission to access the AttachThingPrincipal action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AttachThingPrincipal(AttachThingPrincipalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things/{thingName}/principals"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("thingPrincipalType", request.ThingPrincipalType)],
            [
                new HeaderParam("x-amzn-principal", request.XAmznPrincipal),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AttachThingPrincipalError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Attach Thing Principal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="AttachThingPrincipalError"/> instance.</returns>
    /// <remarks>
    /// Attaches the specified principal to the specified thing. A principal can be X.509 certificates, Amazon Cognito identities or federated identities. Requires permission to access the AttachThingPrincipal action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AttachThingPrincipalError>> AttachThingPrincipalAsResult(AttachThingPrincipalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things/{thingName}/principals"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("thingPrincipalType", request.ThingPrincipalType)],
            [
                new HeaderParam("x-amzn-principal", request.XAmznPrincipal),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AttachThingPrincipalError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Detach Thing Principal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DetachThingPrincipalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Detaches the specified principal from the specified thing. A principal can be X.509 certificates, IAM users, groups, and roles, Amazon Cognito identities or federated identities. This call is asynchronous. It might take several seconds for the detachment to propagate. Requires permission to access the DetachThingPrincipal action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DetachThingPrincipal(DetachThingPrincipalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things/{thingName}/principals"),
            [new TemplateParam("thingName", request.ThingName)],
            [],
            [
                new HeaderParam("x-amzn-principal", request.XAmznPrincipal),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DetachThingPrincipalError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Detach Thing Principal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DetachThingPrincipalError"/> instance.</returns>
    /// <remarks>
    /// Detaches the specified principal from the specified thing. A principal can be X.509 certificates, IAM users, groups, and roles, Amazon Cognito identities or federated identities. This call is asynchronous. It might take several seconds for the detachment to propagate. Requires permission to access the DetachThingPrincipal action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DetachThingPrincipalError>> DetachThingPrincipalAsResult(DetachThingPrincipalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things/{thingName}/principals"),
            [new TemplateParam("thingName", request.ThingName)],
            [],
            [
                new HeaderParam("x-amzn-principal", request.XAmznPrincipal),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DetachThingPrincipalError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Principal Things
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPrincipalThingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPrincipalThingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the things associated with the specified principal. A principal can be X.509 certificates, IAM users, groups, and roles, Amazon Cognito identities or federated identities. Requires permission to access the ListPrincipalThings action.
    /// </remarks>
    public Task<ListPrincipalThingsResponse> ListPrincipalThings(ListPrincipalThingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/principals/things"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("x-amzn-principal", request.XAmznPrincipal)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPrincipalThingsResponse>(),
            ListPrincipalThingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Principal Things
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListPrincipalThingsResponse"/> of <see cref="ListPrincipalThingsError"/> instance.</returns>
    /// <remarks>
    /// Lists the things associated with the specified principal. A principal can be X.509 certificates, IAM users, groups, and roles, Amazon Cognito identities or federated identities. Requires permission to access the ListPrincipalThings action.
    /// </remarks>
    public Task<ApiResult<ListPrincipalThingsResponse, ListPrincipalThingsError>> ListPrincipalThingsAsResult(ListPrincipalThingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/principals/things"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("x-amzn-principal", request.XAmznPrincipal)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPrincipalThingsResponse>(),
            ListPrincipalThingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Principal Things V2
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPrincipalThingsV2Response"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPrincipalThingsV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the things associated with the specified principal. A principal can be an X.509 certificate or an Amazon Cognito ID. Requires permission to access the ListPrincipalThings action.
    /// </remarks>
    public Task<ListPrincipalThingsV2Response> ListPrincipalThingsV2(ListPrincipalThingsV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/principals/things-v2"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("thingPrincipalType", request.ThingPrincipalType),
            ],
            [new HeaderParam("x-amzn-principal", request.XAmznPrincipal)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPrincipalThingsV2Response>(),
            ListPrincipalThingsV2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Principal Things V2
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListPrincipalThingsV2Response"/> of <see cref="ListPrincipalThingsV2Error"/> instance.</returns>
    /// <remarks>
    /// Lists the things associated with the specified principal. A principal can be an X.509 certificate or an Amazon Cognito ID. Requires permission to access the ListPrincipalThings action.
    /// </remarks>
    public Task<ApiResult<ListPrincipalThingsV2Response, ListPrincipalThingsV2Error>> ListPrincipalThingsV2AsResult(ListPrincipalThingsV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/principals/things-v2"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("thingPrincipalType", request.ThingPrincipalType),
            ],
            [new HeaderParam("x-amzn-principal", request.XAmznPrincipal)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPrincipalThingsV2Response>(),
            ListPrincipalThingsV2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Thing Principals
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListThingPrincipalsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListThingPrincipalsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the principals associated with the specified thing. A principal can be X.509 certificates, IAM users, groups, and roles, Amazon Cognito identities or federated identities. Requires permission to access the ListThingPrincipals action.
    /// </remarks>
    public Task<ListThingPrincipalsResponse> ListThingPrincipals(ListThingPrincipalsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/things/{thingName}/principals"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingPrincipalsResponse>(),
            ListThingPrincipalsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Thing Principals
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListThingPrincipalsResponse"/> of <see cref="ListThingPrincipalsError"/> instance.</returns>
    /// <remarks>
    /// Lists the principals associated with the specified thing. A principal can be X.509 certificates, IAM users, groups, and roles, Amazon Cognito identities or federated identities. Requires permission to access the ListThingPrincipals action.
    /// </remarks>
    public Task<ApiResult<ListThingPrincipalsResponse, ListThingPrincipalsError>> ListThingPrincipalsAsResult(ListThingPrincipalsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/things/{thingName}/principals"),
            [new TemplateParam("thingName", request.ThingName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingPrincipalsResponse>(),
            ListThingPrincipalsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
