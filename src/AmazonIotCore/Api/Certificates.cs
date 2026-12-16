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
using AmazonIotCore.Requests.Certificates;

namespace AmazonIotCore.Api;

public sealed class Certificates
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Certificates(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Wireless Gateway With Certificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssociateWirelessGatewayWithCertificateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateWirelessGatewayWithCertificateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a wireless gateway with a certificate.
    /// </remarks>
    public Task<AssociateWirelessGatewayWithCertificateResponse> AssociateWirelessGatewayWithCertificate(AssociateWirelessGatewayWithCertificateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-gateways/{Id}/certificate"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateWirelessGatewayWithCertificateResponse>(),
            AssociateWirelessGatewayWithCertificateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Wireless Gateway With Certificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssociateWirelessGatewayWithCertificateResponse"/> of <see cref="AssociateWirelessGatewayWithCertificateError"/> instance.</returns>
    /// <remarks>
    /// Associates a wireless gateway with a certificate.
    /// </remarks>
    public Task<ApiResult<AssociateWirelessGatewayWithCertificateResponse, AssociateWirelessGatewayWithCertificateError>> AssociateWirelessGatewayWithCertificateAsResult(AssociateWirelessGatewayWithCertificateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-gateways/{Id}/certificate"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateWirelessGatewayWithCertificateResponse>(),
            AssociateWirelessGatewayWithCertificateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Certificate From Csr
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateCertificateFromCsrResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCertificateFromCsrError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an X.509 certificate using the specified certificate signing request. Requires permission to access the CreateCertificateFromCsr action. The CSR must include a public key that is either an RSA key with a length of at least 2048 bits or an ECC key from NIST P-256, NIST P-384, or NIST P-521 curves. For supported certificates, consult Certificate signing algorithms supported by IoT. Reusing the same certificate signing request (CSR) results in a distinct certificate. You can create multiple certificates in a batch by creating a directory, copying multiple .csr files into that directory, and then specifying that directory on the command line. The following commands show how to create a batch of certificates given a batch of CSRs. In the following commands, we assume that a set of CSRs are located inside of the directory my-csr-directory: On Linux and OS X, the command is: $ ls my-csr-directory/ | xargs -I {} aws iot create-certificate-from-csr --certificate-signing-request file://my-csr-directory/{} This command lists all of the CSRs in my-csr-directory and pipes each CSR file name to the aws iot create-certificate-from-csr Amazon Web Services CLI command to create a certificat
    /// </remarks>
    public Task<CreateCertificateFromCsrResponse> CreateCertificateFromCsr(CreateCertificateFromCsrRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/certificates"),
            [],
            [new Param("setAsActive", request.SetAsActive)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCertificateFromCsrResponse>(),
            CreateCertificateFromCsrError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Certificate From Csr
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateCertificateFromCsrResponse"/> of <see cref="CreateCertificateFromCsrError"/> instance.</returns>
    /// <remarks>
    /// Creates an X.509 certificate using the specified certificate signing request. Requires permission to access the CreateCertificateFromCsr action. The CSR must include a public key that is either an RSA key with a length of at least 2048 bits or an ECC key from NIST P-256, NIST P-384, or NIST P-521 curves. For supported certificates, consult Certificate signing algorithms supported by IoT. Reusing the same certificate signing request (CSR) results in a distinct certificate. You can create multiple certificates in a batch by creating a directory, copying multiple .csr files into that directory, and then specifying that directory on the command line. The following commands show how to create a batch of certificates given a batch of CSRs. In the following commands, we assume that a set of CSRs are located inside of the directory my-csr-directory: On Linux and OS X, the command is: $ ls my-csr-directory/ | xargs -I {} aws iot create-certificate-from-csr --certificate-signing-request file://my-csr-directory/{} This command lists all of the CSRs in my-csr-directory and pipes each CSR file name to the aws iot create-certificate-from-csr Amazon Web Services CLI command to create a certificat
    /// </remarks>
    public Task<ApiResult<CreateCertificateFromCsrResponse, CreateCertificateFromCsrError>> CreateCertificateFromCsrAsResult(CreateCertificateFromCsrRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/certificates"),
            [],
            [new Param("setAsActive", request.SetAsActive)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCertificateFromCsrResponse>(),
            CreateCertificateFromCsrError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Certificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCertificateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified certificate. A certificate cannot be deleted if it has a policy or IoT thing attached to it or if its status is set to ACTIVE. To delete a certificate, first use the DetachPolicy action to detach all policies. Next, use the UpdateCertificate action to set the certificate to the INACTIVE status. Requires permission to access the DeleteCertificate action.
    /// </remarks>
    public Task<string> DeleteCertificate(DeleteCertificateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/certificates/{certificateId}"),
            [new TemplateParam("certificateId", request.CertificateId)],
            [new Param("forceDelete", request.ForceDelete)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteCertificateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Certificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteCertificateError"/> instance.</returns>
    /// <remarks>
    /// Deletes the specified certificate. A certificate cannot be deleted if it has a policy or IoT thing attached to it or if its status is set to ACTIVE. To delete a certificate, first use the DetachPolicy action to detach all policies. Next, use the UpdateCertificate action to set the certificate to the INACTIVE status. Requires permission to access the DeleteCertificate action.
    /// </remarks>
    public Task<ApiResult<string, DeleteCertificateError>> DeleteCertificateAsResult(DeleteCertificateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/certificates/{certificateId}"),
            [new TemplateParam("certificateId", request.CertificateId)],
            [new Param("forceDelete", request.ForceDelete)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteCertificateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Certificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeCertificateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeCertificateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about the specified certificate. Requires permission to access the DescribeCertificate action.
    /// </remarks>
    public Task<DescribeCertificateResponse> DescribeCertificate(DescribeCertificateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/certificates/{certificateId}"),
            [new TemplateParam("certificateId", request.CertificateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeCertificateResponse>(),
            DescribeCertificateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Certificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeCertificateResponse"/> of <see cref="DescribeCertificateError"/> instance.</returns>
    /// <remarks>
    /// Gets information about the specified certificate. Requires permission to access the DescribeCertificate action.
    /// </remarks>
    public Task<ApiResult<DescribeCertificateResponse, DescribeCertificateError>> DescribeCertificateAsResult(DescribeCertificateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/certificates/{certificateId}"),
            [new TemplateParam("certificateId", request.CertificateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeCertificateResponse>(),
            DescribeCertificateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Wireless Gateway From Certificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateWirelessGatewayFromCertificateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a wireless gateway from its currently associated certificate.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DisassociateWirelessGatewayFromCertificate(DisassociateWirelessGatewayFromCertificateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-gateways/{Id}/certificate"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateWirelessGatewayFromCertificateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Wireless Gateway From Certificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DisassociateWirelessGatewayFromCertificateError"/> instance.</returns>
    /// <remarks>
    /// Disassociates a wireless gateway from its currently associated certificate.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateWirelessGatewayFromCertificateError>> DisassociateWirelessGatewayFromCertificateAsResult(DisassociateWirelessGatewayFromCertificateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-gateways/{Id}/certificate"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateWirelessGatewayFromCertificateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Wireless Gateway Certificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetWirelessGatewayCertificateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWirelessGatewayCertificateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the ID of the certificate that is currently associated with a wireless gateway.
    /// </remarks>
    public Task<GetWirelessGatewayCertificateResponse> GetWirelessGatewayCertificate(GetWirelessGatewayCertificateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/wireless-gateways/{Id}/certificate"),
            [new TemplateParam("Id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWirelessGatewayCertificateResponse>(),
            GetWirelessGatewayCertificateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Wireless Gateway Certificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetWirelessGatewayCertificateResponse"/> of <see cref="GetWirelessGatewayCertificateError"/> instance.</returns>
    /// <remarks>
    /// Gets the ID of the certificate that is currently associated with a wireless gateway.
    /// </remarks>
    public Task<ApiResult<GetWirelessGatewayCertificateResponse, GetWirelessGatewayCertificateError>> GetWirelessGatewayCertificateAsResult(GetWirelessGatewayCertificateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/wireless-gateways/{Id}/certificate"),
            [new TemplateParam("Id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWirelessGatewayCertificateResponse>(),
            GetWirelessGatewayCertificateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Certificates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCertificatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCertificatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the certificates registered in your Amazon Web Services account. The results are paginated with a default page size of 25. You can use the returned marker to retrieve additional results. Requires permission to access the ListCertificates action.
    /// </remarks>
    public Task<ListCertificatesResponse> ListCertificates(ListCertificatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/certificates"),
            [],
            [
                new Param("pageSize", request.PageSize),
                new Param("marker", request.Marker),
                new Param("isAscendingOrder", request.IsAscendingOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCertificatesResponse>(),
            ListCertificatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Certificates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCertificatesResponse"/> of <see cref="ListCertificatesError"/> instance.</returns>
    /// <remarks>
    /// Lists the certificates registered in your Amazon Web Services account. The results are paginated with a default page size of 25. You can use the returned marker to retrieve additional results. Requires permission to access the ListCertificates action.
    /// </remarks>
    public Task<ApiResult<ListCertificatesResponse, ListCertificatesError>> ListCertificatesAsResult(ListCertificatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/certificates"),
            [],
            [
                new Param("pageSize", request.PageSize),
                new Param("marker", request.Marker),
                new Param("isAscendingOrder", request.IsAscendingOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCertificatesResponse>(),
            ListCertificatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register Certificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RegisterCertificateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RegisterCertificate2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Registers a device certificate with IoT in the same certificate mode as the signing CA. If you have more than one CA certificate that has the same subject field, you must specify the CA certificate that was used to sign the device certificate being registered. Requires permission to access the RegisterCertificate action.
    /// </remarks>
    public Task<RegisterCertificateResponse> RegisterCertificate2(RegisterCertificate2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/certificate/register"),
            [],
            [new Param("setAsActive", request.SetAsActive)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RegisterCertificateResponse>(),
            RegisterCertificate2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register Certificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RegisterCertificateResponse"/> of <see cref="RegisterCertificate2Error"/> instance.</returns>
    /// <remarks>
    /// Registers a device certificate with IoT in the same certificate mode as the signing CA. If you have more than one CA certificate that has the same subject field, you must specify the CA certificate that was used to sign the device certificate being registered. Requires permission to access the RegisterCertificate action.
    /// </remarks>
    public Task<ApiResult<RegisterCertificateResponse, RegisterCertificate2Error>> RegisterCertificate2AsResult(RegisterCertificate2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/certificate/register"),
            [],
            [new Param("setAsActive", request.SetAsActive)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RegisterCertificateResponse>(),
            RegisterCertificate2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register Certificate Without CA
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RegisterCertificateWithoutCaResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RegisterCertificateWithoutCa2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Register a certificate that does not have a certificate authority (CA). For supported certificates, consult Certificate signing algorithms supported by IoT.
    /// </remarks>
    public Task<RegisterCertificateWithoutCaResponse> RegisterCertificateWithoutCa2(RegisterCertificateWithoutCa2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/certificate/register-no-ca"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RegisterCertificateWithoutCaResponse>(),
            RegisterCertificateWithoutCa2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register Certificate Without CA
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RegisterCertificateWithoutCaResponse"/> of <see cref="RegisterCertificateWithoutCa2Error"/> instance.</returns>
    /// <remarks>
    /// Register a certificate that does not have a certificate authority (CA). For supported certificates, consult Certificate signing algorithms supported by IoT.
    /// </remarks>
    public Task<ApiResult<RegisterCertificateWithoutCaResponse, RegisterCertificateWithoutCa2Error>> RegisterCertificateWithoutCa2AsResult(RegisterCertificateWithoutCa2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/certificate/register-no-ca"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RegisterCertificateWithoutCaResponse>(),
            RegisterCertificateWithoutCa2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Certificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCertificateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the status of the specified certificate. This operation is idempotent. Requires permission to access the UpdateCertificate action. Certificates must be in the ACTIVE state to authenticate devices that use a certificate to connect to IoT. Within a few minutes of updating a certificate from the ACTIVE state to any other state, IoT disconnects all devices that used that certificate to connect. Devices cannot use a certificate that is not in the ACTIVE state to reconnect.
    /// </remarks>
    public Task<string> UpdateCertificate(UpdateCertificateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/certificates/{certificateId}"),
            [new TemplateParam("certificateId", request.CertificateId)],
            [new Param("newStatus", request.NewStatus)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            UpdateCertificateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Certificate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateCertificateError"/> instance.</returns>
    /// <remarks>
    /// Updates the status of the specified certificate. This operation is idempotent. Requires permission to access the UpdateCertificate action. Certificates must be in the ACTIVE state to authenticate devices that use a certificate to connect to IoT. Within a few minutes of updating a certificate from the ACTIVE state to any other state, IoT disconnects all devices that used that certificate to connect. Devices cannot use a certificate that is not in the ACTIVE state to reconnect.
    /// </remarks>
    public Task<ApiResult<string, UpdateCertificateError>> UpdateCertificateAsResult(UpdateCertificateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/certificates/{certificateId}"),
            [new TemplateParam("certificateId", request.CertificateId)],
            [new Param("newStatus", request.NewStatus)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            UpdateCertificateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
