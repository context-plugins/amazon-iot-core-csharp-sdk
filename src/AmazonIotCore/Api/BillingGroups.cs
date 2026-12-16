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
using AmazonIotCore.Requests.BillingGroups;

namespace AmazonIotCore.Api;

public sealed class BillingGroups
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal BillingGroups(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add Thing To Billing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddThingToBillingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds a thing to a billing group. Requires permission to access the AddThingToBillingGroup action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AddThingToBillingGroup(AddThingToBillingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/billing-groups/addThingToBillingGroup"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AddThingToBillingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Thing To Billing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="AddThingToBillingGroupError"/> instance.</returns>
    /// <remarks>
    /// Adds a thing to a billing group. Requires permission to access the AddThingToBillingGroup action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AddThingToBillingGroupError>> AddThingToBillingGroupAsResult(AddThingToBillingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/billing-groups/addThingToBillingGroup"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AddThingToBillingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Billing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateBillingGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateBillingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a billing group. If this call is made multiple times using the same billing group name and configuration, the call will succeed. If this call is made with the same billing group name but different configuration a ResourceAlreadyExistsException is thrown. Requires permission to access the CreateBillingGroup action.
    /// </remarks>
    public Task<CreateBillingGroupResponse> CreateBillingGroup(CreateBillingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/billing-groups/{billingGroupName}"),
            [new TemplateParam("billingGroupName", request.BillingGroupName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateBillingGroupResponse>(),
            CreateBillingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Billing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateBillingGroupResponse"/> of <see cref="CreateBillingGroupError"/> instance.</returns>
    /// <remarks>
    /// Creates a billing group. If this call is made multiple times using the same billing group name and configuration, the call will succeed. If this call is made with the same billing group name but different configuration a ResourceAlreadyExistsException is thrown. Requires permission to access the CreateBillingGroup action.
    /// </remarks>
    public Task<ApiResult<CreateBillingGroupResponse, CreateBillingGroupError>> CreateBillingGroupAsResult(CreateBillingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/billing-groups/{billingGroupName}"),
            [new TemplateParam("billingGroupName", request.BillingGroupName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateBillingGroupResponse>(),
            CreateBillingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Billing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteBillingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the billing group. Requires permission to access the DeleteBillingGroup action.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteBillingGroup(DeleteBillingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/billing-groups/{billingGroupName}"),
            [new TemplateParam("billingGroupName", request.BillingGroupName)],
            [new Param("expectedVersion", request.ExpectedVersion)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteBillingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Billing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteBillingGroupError"/> instance.</returns>
    /// <remarks>
    /// Deletes the billing group. Requires permission to access the DeleteBillingGroup action.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteBillingGroupError>> DeleteBillingGroupAsResult(DeleteBillingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/billing-groups/{billingGroupName}"),
            [new TemplateParam("billingGroupName", request.BillingGroupName)],
            [new Param("expectedVersion", request.ExpectedVersion)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteBillingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Billing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeBillingGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeBillingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a billing group. Requires permission to access the DescribeBillingGroup action.
    /// </remarks>
    public Task<DescribeBillingGroupResponse> DescribeBillingGroup(DescribeBillingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/billing-groups/{billingGroupName}"),
            [new TemplateParam("billingGroupName", request.BillingGroupName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeBillingGroupResponse>(),
            DescribeBillingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Billing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeBillingGroupResponse"/> of <see cref="DescribeBillingGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a billing group. Requires permission to access the DescribeBillingGroup action.
    /// </remarks>
    public Task<ApiResult<DescribeBillingGroupResponse, DescribeBillingGroupError>> DescribeBillingGroupAsResult(DescribeBillingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/billing-groups/{billingGroupName}"),
            [new TemplateParam("billingGroupName", request.BillingGroupName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeBillingGroupResponse>(),
            DescribeBillingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Billing Groups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListBillingGroupsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListBillingGroupsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the billing groups you have created. Requires permission to access the ListBillingGroups action.
    /// </remarks>
    public Task<ListBillingGroupsResponse> ListBillingGroups(ListBillingGroupsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/billing-groups"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("namePrefixFilter", request.NamePrefixFilter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListBillingGroupsResponse>(),
            ListBillingGroupsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Billing Groups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListBillingGroupsResponse"/> of <see cref="ListBillingGroupsError"/> instance.</returns>
    /// <remarks>
    /// Lists the billing groups you have created. Requires permission to access the ListBillingGroups action.
    /// </remarks>
    public Task<ApiResult<ListBillingGroupsResponse, ListBillingGroupsError>> ListBillingGroupsAsResult(ListBillingGroupsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/billing-groups"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("namePrefixFilter", request.NamePrefixFilter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListBillingGroupsResponse>(),
            ListBillingGroupsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Things In Billing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListThingsInBillingGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListThingsInBillingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the things you have added to the given billing group. Requires permission to access the ListThingsInBillingGroup action.
    /// </remarks>
    public Task<ListThingsInBillingGroupResponse> ListThingsInBillingGroup(ListThingsInBillingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/billing-groups/{billingGroupName}/things"),
            [new TemplateParam("billingGroupName", request.BillingGroupName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingsInBillingGroupResponse>(),
            ListThingsInBillingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Things In Billing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListThingsInBillingGroupResponse"/> of <see cref="ListThingsInBillingGroupError"/> instance.</returns>
    /// <remarks>
    /// Lists the things you have added to the given billing group. Requires permission to access the ListThingsInBillingGroup action.
    /// </remarks>
    public Task<ApiResult<ListThingsInBillingGroupResponse, ListThingsInBillingGroupError>> ListThingsInBillingGroupAsResult(ListThingsInBillingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/billing-groups/{billingGroupName}/things"),
            [new TemplateParam("billingGroupName", request.BillingGroupName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListThingsInBillingGroupResponse>(),
            ListThingsInBillingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Thing From Billing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveThingFromBillingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes the given thing from the billing group. Requires permission to access the RemoveThingFromBillingGroup action. This call is asynchronous. It might take several seconds for the detachment to propagate.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> RemoveThingFromBillingGroup(RemoveThingFromBillingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/billing-groups/removeThingFromBillingGroup"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RemoveThingFromBillingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Thing From Billing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="RemoveThingFromBillingGroupError"/> instance.</returns>
    /// <remarks>
    /// Removes the given thing from the billing group. Requires permission to access the RemoveThingFromBillingGroup action. This call is asynchronous. It might take several seconds for the detachment to propagate.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, RemoveThingFromBillingGroupError>> RemoveThingFromBillingGroupAsResult(RemoveThingFromBillingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/billing-groups/removeThingFromBillingGroup"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RemoveThingFromBillingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Billing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateBillingGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateBillingGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates information about the billing group. Requires permission to access the UpdateBillingGroup action.
    /// </remarks>
    public Task<UpdateBillingGroupResponse> UpdateBillingGroup(UpdateBillingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/billing-groups/{billingGroupName}"),
            [new TemplateParam("billingGroupName", request.BillingGroupName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateBillingGroupResponse>(),
            UpdateBillingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Billing Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateBillingGroupResponse"/> of <see cref="UpdateBillingGroupError"/> instance.</returns>
    /// <remarks>
    /// Updates information about the billing group. Requires permission to access the UpdateBillingGroup action.
    /// </remarks>
    public Task<ApiResult<UpdateBillingGroupResponse, UpdateBillingGroupError>> UpdateBillingGroupAsResult(UpdateBillingGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/billing-groups/{billingGroupName}"),
            [new TemplateParam("billingGroupName", request.BillingGroupName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateBillingGroupResponse>(),
            UpdateBillingGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
