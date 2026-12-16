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
using AmazonIotCore.Requests.ManagedJobTemplates;

namespace AmazonIotCore.Api;

public sealed class ManagedJobTemplates
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ManagedJobTemplates(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Managed Job Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeManagedJobTemplateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeManagedJobTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// View details of a managed job template.
    /// </remarks>
    public Task<DescribeManagedJobTemplateResponse> DescribeManagedJobTemplate(DescribeManagedJobTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/managed-job-templates/{templateName}"),
            [new TemplateParam("templateName", request.TemplateName)],
            [new Param("templateVersion", request.TemplateVersion)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeManagedJobTemplateResponse>(),
            DescribeManagedJobTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Managed Job Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeManagedJobTemplateResponse"/> of <see cref="DescribeManagedJobTemplateError"/> instance.</returns>
    /// <remarks>
    /// View details of a managed job template.
    /// </remarks>
    public Task<ApiResult<DescribeManagedJobTemplateResponse, DescribeManagedJobTemplateError>> DescribeManagedJobTemplateAsResult(DescribeManagedJobTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/managed-job-templates/{templateName}"),
            [new TemplateParam("templateName", request.TemplateName)],
            [new Param("templateVersion", request.TemplateVersion)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeManagedJobTemplateResponse>(),
            DescribeManagedJobTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Managed Job Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListManagedJobTemplatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListManagedJobTemplatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of managed job templates.
    /// </remarks>
    public Task<ListManagedJobTemplatesResponse> ListManagedJobTemplates(ListManagedJobTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/managed-job-templates"),
            [],
            [
                new Param("templateName", request.TemplateName),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListManagedJobTemplatesResponse>(),
            ListManagedJobTemplatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Managed Job Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListManagedJobTemplatesResponse"/> of <see cref="ListManagedJobTemplatesError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of managed job templates.
    /// </remarks>
    public Task<ApiResult<ListManagedJobTemplatesResponse, ListManagedJobTemplatesError>> ListManagedJobTemplatesAsResult(ListManagedJobTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/managed-job-templates"),
            [],
            [
                new Param("templateName", request.TemplateName),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListManagedJobTemplatesResponse>(),
            ListManagedJobTemplatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
