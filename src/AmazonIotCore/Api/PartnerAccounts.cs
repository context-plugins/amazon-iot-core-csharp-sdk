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
using AmazonIotCore.Requests.PartnerAccounts;

namespace AmazonIotCore.Api;

public sealed class PartnerAccounts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal PartnerAccounts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Aws Account With Partner Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssociateAwsAccountWithPartnerAccountResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateAwsAccountWithPartnerAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a partner account with your AWS account.
    /// </remarks>
    public Task<AssociateAwsAccountWithPartnerAccountResponse> AssociateAwsAccountWithPartnerAccount(AssociateAwsAccountWithPartnerAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/partner-accounts"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateAwsAccountWithPartnerAccountResponse>(),
            AssociateAwsAccountWithPartnerAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Aws Account With Partner Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssociateAwsAccountWithPartnerAccountResponse"/> of <see cref="AssociateAwsAccountWithPartnerAccountError"/> instance.</returns>
    /// <remarks>
    /// Associates a partner account with your AWS account.
    /// </remarks>
    public Task<ApiResult<AssociateAwsAccountWithPartnerAccountResponse, AssociateAwsAccountWithPartnerAccountError>> AssociateAwsAccountWithPartnerAccountAsResult(AssociateAwsAccountWithPartnerAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/partner-accounts"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateAwsAccountWithPartnerAccountResponse>(),
            AssociateAwsAccountWithPartnerAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Aws Account From Partner Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateAwsAccountFromPartnerAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates your AWS account from a partner account. If PartnerAccountId and PartnerType are null, disassociates your AWS account from all partner accounts.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DisassociateAwsAccountFromPartnerAccount(DisassociateAwsAccountFromPartnerAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/partner-accounts/{PartnerAccountId}"),
            [new TemplateParam("PartnerAccountId", request.PartnerAccountId)],
            [new Param("partnerType", request.PartnerType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateAwsAccountFromPartnerAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Aws Account From Partner Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DisassociateAwsAccountFromPartnerAccountError"/> instance.</returns>
    /// <remarks>
    /// Disassociates your AWS account from a partner account. If PartnerAccountId and PartnerType are null, disassociates your AWS account from all partner accounts.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateAwsAccountFromPartnerAccountError>> DisassociateAwsAccountFromPartnerAccountAsResult(DisassociateAwsAccountFromPartnerAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/partner-accounts/{PartnerAccountId}"),
            [new TemplateParam("PartnerAccountId", request.PartnerAccountId)],
            [new Param("partnerType", request.PartnerType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateAwsAccountFromPartnerAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Partner Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPartnerAccountResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPartnerAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a partner account. If PartnerAccountId and PartnerType are null, returns all partner accounts.
    /// </remarks>
    public Task<GetPartnerAccountResponse> GetPartnerAccount(GetPartnerAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/partner-accounts/{PartnerAccountId}"),
            [new TemplateParam("PartnerAccountId", request.PartnerAccountId)],
            [new Param("partnerType", request.PartnerType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPartnerAccountResponse>(),
            GetPartnerAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Partner Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetPartnerAccountResponse"/> of <see cref="GetPartnerAccountError"/> instance.</returns>
    /// <remarks>
    /// Gets information about a partner account. If PartnerAccountId and PartnerType are null, returns all partner accounts.
    /// </remarks>
    public Task<ApiResult<GetPartnerAccountResponse, GetPartnerAccountError>> GetPartnerAccountAsResult(GetPartnerAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/partner-accounts/{PartnerAccountId}"),
            [new TemplateParam("PartnerAccountId", request.PartnerAccountId)],
            [new Param("partnerType", request.PartnerType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPartnerAccountResponse>(),
            GetPartnerAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Partner Accounts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPartnerAccountsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPartnerAccountsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the partner accounts associated with your AWS account.
    /// </remarks>
    public Task<ListPartnerAccountsResponse> ListPartnerAccounts(ListPartnerAccountsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/partner-accounts"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPartnerAccountsResponse>(),
            ListPartnerAccountsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Partner Accounts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListPartnerAccountsResponse"/> of <see cref="ListPartnerAccountsError"/> instance.</returns>
    /// <remarks>
    /// Lists the partner accounts associated with your AWS account.
    /// </remarks>
    public Task<ApiResult<ListPartnerAccountsResponse, ListPartnerAccountsError>> ListPartnerAccountsAsResult(ListPartnerAccountsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/partner-accounts"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPartnerAccountsResponse>(),
            ListPartnerAccountsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Partner Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePartnerAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates properties of a partner account.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdatePartnerAccount(UpdatePartnerAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/partner-accounts/{PartnerAccountId}"),
            [new TemplateParam("PartnerAccountId", request.PartnerAccountId)],
            [new Param("partnerType", request.PartnerType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdatePartnerAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Partner Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdatePartnerAccountError"/> instance.</returns>
    /// <remarks>
    /// Updates properties of a partner account.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdatePartnerAccountError>> UpdatePartnerAccountAsResult(UpdatePartnerAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/partner-accounts/{PartnerAccountId}"),
            [new TemplateParam("PartnerAccountId", request.PartnerAccountId)],
            [new Param("partnerType", request.PartnerType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdatePartnerAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
