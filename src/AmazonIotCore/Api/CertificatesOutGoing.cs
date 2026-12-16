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
using AmazonIotCore.Requests.CertificatesOutGoing;

namespace AmazonIotCore.Api;

public sealed class CertificatesOutGoing
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CertificatesOutGoing(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Outgoing Certificates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListOutgoingCertificatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListOutgoingCertificatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists certificates that are being transferred but not yet accepted. Requires permission to access the ListOutgoingCertificates action.
    /// </remarks>
    public Task<ListOutgoingCertificatesResponse> ListOutgoingCertificates(ListOutgoingCertificatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/certificates-out-going"),
            [],
            [
                new Param("pageSize", request.PageSize),
                new Param("marker", request.Marker),
                new Param("isAscendingOrder", request.IsAscendingOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListOutgoingCertificatesResponse>(),
            ListOutgoingCertificatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Outgoing Certificates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListOutgoingCertificatesResponse"/> of <see cref="ListOutgoingCertificatesError"/> instance.</returns>
    /// <remarks>
    /// Lists certificates that are being transferred but not yet accepted. Requires permission to access the ListOutgoingCertificates action.
    /// </remarks>
    public Task<ApiResult<ListOutgoingCertificatesResponse, ListOutgoingCertificatesError>> ListOutgoingCertificatesAsResult(ListOutgoingCertificatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/certificates-out-going"),
            [],
            [
                new Param("pageSize", request.PageSize),
                new Param("marker", request.Marker),
                new Param("isAscendingOrder", request.IsAscendingOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListOutgoingCertificatesResponse>(),
            ListOutgoingCertificatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
