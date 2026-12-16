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
using AmazonIotCore.Requests.Rules;

namespace AmazonIotCore.Api;

public sealed class Rules
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Rules(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Topic Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateTopicRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a rule. Creating rules is an administrator-level action. Any user who has permission to create rules will be able to access data processed by the rule. Requires permission to access the CreateTopicRule action.
    /// </remarks>
    public Task<string> CreateTopicRule(CreateTopicRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/rules/{ruleName}"),
            [new TemplateParam("ruleName", request.RuleName)],
            [],
            [new HeaderParam("x-amz-tagging", request.XAmzTagging), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            CreateTopicRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Topic Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="CreateTopicRuleError"/> instance.</returns>
    /// <remarks>
    /// Creates a rule. Creating rules is an administrator-level action. Any user who has permission to create rules will be able to access data processed by the rule. Requires permission to access the CreateTopicRule action.
    /// </remarks>
    public Task<ApiResult<string, CreateTopicRuleError>> CreateTopicRuleAsResult(CreateTopicRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/rules/{ruleName}"),
            [new TemplateParam("ruleName", request.RuleName)],
            [],
            [new HeaderParam("x-amz-tagging", request.XAmzTagging), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            CreateTopicRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Topic Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteTopicRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the rule. Requires permission to access the DeleteTopicRule action.
    /// </remarks>
    public Task<string> DeleteTopicRule(DeleteTopicRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/rules/{ruleName}"),
            [new TemplateParam("ruleName", request.RuleName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteTopicRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Topic Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteTopicRuleError"/> instance.</returns>
    /// <remarks>
    /// Deletes the rule. Requires permission to access the DeleteTopicRule action.
    /// </remarks>
    public Task<ApiResult<string, DeleteTopicRuleError>> DeleteTopicRuleAsResult(DeleteTopicRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/rules/{ruleName}"),
            [new TemplateParam("ruleName", request.RuleName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteTopicRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable Topic Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisableTopicRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disables the rule. Requires permission to access the DisableTopicRule action.
    /// </remarks>
    public Task<string> DisableTopicRule(DisableTopicRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/rules/{ruleName}/disable"),
            [new TemplateParam("ruleName", request.RuleName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DisableTopicRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable Topic Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DisableTopicRuleError"/> instance.</returns>
    /// <remarks>
    /// Disables the rule. Requires permission to access the DisableTopicRule action.
    /// </remarks>
    public Task<ApiResult<string, DisableTopicRuleError>> DisableTopicRuleAsResult(DisableTopicRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/rules/{ruleName}/disable"),
            [new TemplateParam("ruleName", request.RuleName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DisableTopicRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Enable Topic Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EnableTopicRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Enables the rule. Requires permission to access the EnableTopicRule action.
    /// </remarks>
    public Task<string> EnableTopicRule(EnableTopicRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/rules/{ruleName}/enable"),
            [new TemplateParam("ruleName", request.RuleName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            EnableTopicRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Enable Topic Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="EnableTopicRuleError"/> instance.</returns>
    /// <remarks>
    /// Enables the rule. Requires permission to access the EnableTopicRule action.
    /// </remarks>
    public Task<ApiResult<string, EnableTopicRuleError>> EnableTopicRuleAsResult(EnableTopicRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/rules/{ruleName}/enable"),
            [new TemplateParam("ruleName", request.RuleName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            EnableTopicRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Topic Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetTopicRuleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTopicRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about the rule. Requires permission to access the GetTopicRule action.
    /// </remarks>
    public Task<GetTopicRuleResponse> GetTopicRule(GetTopicRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/rules/{ruleName}"),
            [new TemplateParam("ruleName", request.RuleName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetTopicRuleResponse>(),
            GetTopicRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Topic Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetTopicRuleResponse"/> of <see cref="GetTopicRuleError"/> instance.</returns>
    /// <remarks>
    /// Gets information about the rule. Requires permission to access the GetTopicRule action.
    /// </remarks>
    public Task<ApiResult<GetTopicRuleResponse, GetTopicRuleError>> GetTopicRuleAsResult(GetTopicRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/rules/{ruleName}"),
            [new TemplateParam("ruleName", request.RuleName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetTopicRuleResponse>(),
            GetTopicRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Topic Rules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTopicRulesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTopicRulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the rules for the specific topic. Requires permission to access the ListTopicRules action.
    /// </remarks>
    public Task<ListTopicRulesResponse> ListTopicRules(ListTopicRulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/rules"),
            [],
            [
                new Param("topic", request.Topic),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("ruleDisabled", request.RuleDisabled),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTopicRulesResponse>(),
            ListTopicRulesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Topic Rules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListTopicRulesResponse"/> of <see cref="ListTopicRulesError"/> instance.</returns>
    /// <remarks>
    /// Lists the rules for the specific topic. Requires permission to access the ListTopicRules action.
    /// </remarks>
    public Task<ApiResult<ListTopicRulesResponse, ListTopicRulesError>> ListTopicRulesAsResult(ListTopicRulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/rules"),
            [],
            [
                new Param("topic", request.Topic),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("ruleDisabled", request.RuleDisabled),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTopicRulesResponse>(),
            ListTopicRulesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Replace Topic Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ReplaceTopicRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Replaces the rule. You must specify all parameters for the new rule. Creating rules is an administrator-level action. Any user who has permission to create rules will be able to access data processed by the rule. Requires permission to access the ReplaceTopicRule action.
    /// </remarks>
    public Task<string> ReplaceTopicRule(ReplaceTopicRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/rules/{ruleName}"),
            [new TemplateParam("ruleName", request.RuleName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            ReplaceTopicRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Replace Topic Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="ReplaceTopicRuleError"/> instance.</returns>
    /// <remarks>
    /// Replaces the rule. You must specify all parameters for the new rule. Creating rules is an administrator-level action. Any user who has permission to create rules will be able to access data processed by the rule. Requires permission to access the ReplaceTopicRule action.
    /// </remarks>
    public Task<ApiResult<string, ReplaceTopicRuleError>> ReplaceTopicRuleAsResult(ReplaceTopicRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/rules/{ruleName}"),
            [new TemplateParam("ruleName", request.RuleName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            ReplaceTopicRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
