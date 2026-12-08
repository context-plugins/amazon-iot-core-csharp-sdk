using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class TransferCertificateError : ApiError
{
    private readonly Optional<CertificateStateException> _certificateStateExceptionValue;

    private readonly Optional<InternalFailureException> _internalFailureExceptionValue;

    private readonly Optional<InvalidRequestException> _invalidRequestExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private readonly Optional<TransferConflictException> _transferConflictExceptionValue;

    private readonly Optional<UnauthorizedException> _unauthorizedExceptionValue;

    private TransferCertificateError(Optional<CertificateStateException> certificateStateExceptionValue,
        Optional<InternalFailureException> internalFailureExceptionValue,
        Optional<InvalidRequestException> invalidRequestExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<TransferConflictException> transferConflictExceptionValue,
        Optional<UnauthorizedException> unauthorizedExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _certificateStateExceptionValue = certificateStateExceptionValue;
        _internalFailureExceptionValue = internalFailureExceptionValue;
        _invalidRequestExceptionValue = invalidRequestExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
        _transferConflictExceptionValue = transferConflictExceptionValue;
        _unauthorizedExceptionValue = unauthorizedExceptionValue;
    }

    private static TransferCertificateError AsCertificateStateException(CertificateStateException value) =>
        new(
            Optional<CertificateStateException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static TransferCertificateError AsInternalFailureException(InternalFailureException value) =>
        new(
            default,
            Optional<InternalFailureException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static TransferCertificateError AsInvalidRequestException(InvalidRequestException value) =>
        new(
            default,
            default,
            Optional<InvalidRequestException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static TransferCertificateError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(
            default,
            default,
            default,
            Optional<ResourceNotFoundException>.Some(value),
            default,
            default,
            default,
            default);

    private static TransferCertificateError AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<ServiceUnavailableException>.Some(value),
            default,
            default,
            default);

    private static TransferCertificateError AsTransferConflictException(TransferConflictException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<TransferConflictException>.Some(value),
            default,
            default);

    private static TransferCertificateError AsUnauthorizedException(UnauthorizedException value) =>
        new(default, default, default, default, default, default, Optional<UnauthorizedException>.Some(value), default);

    private static TransferCertificateError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCertificateStateException([NotNullWhen(true)] out CertificateStateException? value) =>
        _certificateStateExceptionValue.TryGetValue(out value);

    public bool TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value) =>
        _internalFailureExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value) =>
        _invalidRequestExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public bool TryGetTransferConflictException([NotNullWhen(true)] out TransferConflictException? value) =>
        _transferConflictExceptionValue.TryGetValue(out value);

    public bool TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value) =>
        _unauthorizedExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CertificateStateException, TResult> onCertificateStateException,
        Func<InternalFailureException, TResult> onInternalFailureException,
        Func<InvalidRequestException, TResult> onInvalidRequestException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<TransferConflictException, TResult> onTransferConflictException,
        Func<UnauthorizedException, TResult> onUnauthorizedException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCertificateStateException(
                out var certificateStateExceptionValue) => onCertificateStateException(certificateStateExceptionValue),
            _ when TryGetInternalFailureException(out var internalFailureExceptionValue) => onInternalFailureException(
                internalFailureExceptionValue),
            _ when TryGetInvalidRequestException(out var invalidRequestExceptionValue) => onInvalidRequestException(
                invalidRequestExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServiceUnavailableException(
                out var serviceUnavailableExceptionValue) => onServiceUnavailableException(
                serviceUnavailableExceptionValue),
            _ when TryGetTransferConflictException(
                out var transferConflictExceptionValue) => onTransferConflictException(transferConflictExceptionValue),
            _ when TryGetUnauthorizedException(out var unauthorizedExceptionValue) => onUnauthorizedException(
                unauthorizedExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(TransferCertificateError)} holds no value.")
        };

    public void Match(Action<CertificateStateException> onCertificateStateException,
        Action<InternalFailureException> onInternalFailureException,
        Action<InvalidRequestException> onInvalidRequestException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<TransferConflictException> onTransferConflictException,
        Action<UnauthorizedException> onUnauthorizedException,
        Action<RawError> otherwise)
    {
        if (TryGetCertificateStateException(out var certificateStateExceptionValue)) onCertificateStateException(
            certificateStateExceptionValue);
        else if (TryGetInternalFailureException(out var internalFailureExceptionValue)) onInternalFailureException(
            internalFailureExceptionValue);
        else if (TryGetInvalidRequestException(out var invalidRequestExceptionValue)) onInvalidRequestException(
            invalidRequestExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServiceUnavailableException(
            out var serviceUnavailableExceptionValue)) onServiceUnavailableException(serviceUnavailableExceptionValue);
        else if (TryGetTransferConflictException(out var transferConflictExceptionValue)) onTransferConflictException(
            transferConflictExceptionValue);
        else if (TryGetUnauthorizedException(out var unauthorizedExceptionValue)) onUnauthorizedException(
            unauthorizedExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(TransferCertificateError)} holds no value.");
    }

    private static Task<TransferCertificateError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidRequestException>().As(AsInvalidRequestException),
            401 => response.Json<UnauthorizedException>().As(AsUnauthorizedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            406 => response.Json<CertificateStateException>().As(AsCertificateStateException),
            409 => response.Json<TransferConflictException>().As(AsTransferConflictException),
            500 => response.Json<InternalFailureException>().As(AsInternalFailureException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<TransferCertificateError> Response { get; } = new(Create);
}
