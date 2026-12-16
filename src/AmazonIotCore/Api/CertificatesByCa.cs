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
using AmazonIotCore.Requests.CertificatesByCa;

namespace AmazonIotCore.Api;

public sealed class CertificatesByCa
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CertificatesByCa(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Certificates By CA
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCertificatesByCaResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCertificatesByCaError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List the device certificates signed by the specified CA certificate. Requires permission to access the ListCertificatesByCA action.
    /// </remarks>
    public Task<ListCertificatesByCaResponse> ListCertificatesByCa(ListCertificatesByCaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/certificates-by-ca/{caCertificateId}"),
            [new TemplateParam("caCertificateId", request.CaCertificateId)],
            [
                new Param("pageSize", request.PageSize),
                new Param("marker", request.Marker),
                new Param("isAscendingOrder", request.IsAscendingOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCertificatesByCaResponse>(),
            ListCertificatesByCaError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Certificates By CA
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCertificatesByCaResponse"/> of <see cref="ListCertificatesByCaError"/> instance.</returns>
    /// <remarks>
    /// List the device certificates signed by the specified CA certificate. Requires permission to access the ListCertificatesByCA action.
    /// </remarks>
    public Task<ApiResult<ListCertificatesByCaResponse, ListCertificatesByCaError>> ListCertificatesByCaAsResult(ListCertificatesByCaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/certificates-by-ca/{caCertificateId}"),
            [new TemplateParam("caCertificateId", request.CaCertificateId)],
            [
                new Param("pageSize", request.PageSize),
                new Param("marker", request.Marker),
                new Param("isAscendingOrder", request.IsAscendingOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCertificatesByCaResponse>(),
            ListCertificatesByCaError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
