using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class RegisterCertificate2Error : ApiError
{
    private readonly Optional<CertificateConflictException> _certificateConflictExceptionValue;

    private readonly Optional<CertificateStateException> _certificateStateExceptionValue;

    private readonly Optional<CertificateValidationException> _certificateValidationExceptionValue;

    private readonly Optional<InternalFailureException> _internalFailureExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private readonly Optional<UnauthorizedException> _unauthorizedExceptionValue;

    private RegisterCertificate2Error(Optional<CertificateConflictException> certificateConflictExceptionValue,
        Optional<CertificateStateException> certificateStateExceptionValue,
        Optional<CertificateValidationException> certificateValidationExceptionValue,
        Optional<InternalFailureException> internalFailureExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<UnauthorizedException> unauthorizedExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _certificateConflictExceptionValue = certificateConflictExceptionValue;
        _certificateStateExceptionValue = certificateStateExceptionValue;
        _certificateValidationExceptionValue = certificateValidationExceptionValue;
        _internalFailureExceptionValue = internalFailureExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
        _unauthorizedExceptionValue = unauthorizedExceptionValue;
    }

    private static RegisterCertificate2Error AsCertificateConflictException(CertificateConflictException value) =>
        new(Optional<CertificateConflictException>.Some(value), default, default, default, default, default, default);

    private static RegisterCertificate2Error AsCertificateStateException(CertificateStateException value) =>
        new(default, Optional<CertificateStateException>.Some(value), default, default, default, default, default);

    private static RegisterCertificate2Error AsCertificateValidationException(CertificateValidationException value) =>
        new(default, default, Optional<CertificateValidationException>.Some(value), default, default, default, default);

    private static RegisterCertificate2Error AsInternalFailureException(InternalFailureException value) =>
        new(default, default, default, Optional<InternalFailureException>.Some(value), default, default, default);

    private static RegisterCertificate2Error AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(default, default, default, default, Optional<ServiceUnavailableException>.Some(value), default, default);

    private static RegisterCertificate2Error AsUnauthorizedException(UnauthorizedException value) =>
        new(default, default, default, default, default, Optional<UnauthorizedException>.Some(value), default);

    private static RegisterCertificate2Error AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCertificateConflictException([NotNullWhen(true)] out CertificateConflictException? value) =>
        _certificateConflictExceptionValue.TryGetValue(out value);

    public bool TryGetCertificateStateException([NotNullWhen(true)] out CertificateStateException? value) =>
        _certificateStateExceptionValue.TryGetValue(out value);

    public bool TryGetCertificateValidationException([NotNullWhen(true)] out CertificateValidationException? value) =>
        _certificateValidationExceptionValue.TryGetValue(out value);

    public bool TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value) =>
        _internalFailureExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public bool TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value) =>
        _unauthorizedExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CertificateConflictException, TResult> onCertificateConflictException,
        Func<CertificateStateException, TResult> onCertificateStateException,
        Func<CertificateValidationException, TResult> onCertificateValidationException,
        Func<InternalFailureException, TResult> onInternalFailureException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<UnauthorizedException, TResult> onUnauthorizedException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCertificateConflictException(
                out var certificateConflictExceptionValue) => onCertificateConflictException(
                certificateConflictExceptionValue),
            _ when TryGetCertificateStateException(
                out var certificateStateExceptionValue) => onCertificateStateException(certificateStateExceptionValue),
            _ when TryGetCertificateValidationException(
                out var certificateValidationExceptionValue) => onCertificateValidationException(
                certificateValidationExceptionValue),
            _ when TryGetInternalFailureException(out var internalFailureExceptionValue) => onInternalFailureException(
                internalFailureExceptionValue),
            _ when TryGetServiceUnavailableException(
                out var serviceUnavailableExceptionValue) => onServiceUnavailableException(
                serviceUnavailableExceptionValue),
            _ when TryGetUnauthorizedException(out var unauthorizedExceptionValue) => onUnauthorizedException(
                unauthorizedExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RegisterCertificate2Error)} holds no value.")
        };

    public void Match(Action<CertificateConflictException> onCertificateConflictException,
        Action<CertificateStateException> onCertificateStateException,
        Action<CertificateValidationException> onCertificateValidationException,
        Action<InternalFailureException> onInternalFailureException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<UnauthorizedException> onUnauthorizedException,
        Action<RawError> otherwise)
    {
        if (TryGetCertificateConflictException(
            out var certificateConflictExceptionValue)) onCertificateConflictException(
            certificateConflictExceptionValue);
        else if (TryGetCertificateStateException(out var certificateStateExceptionValue)) onCertificateStateException(
            certificateStateExceptionValue);
        else if (TryGetCertificateValidationException(
            out var certificateValidationExceptionValue)) onCertificateValidationException(
            certificateValidationExceptionValue);
        else if (TryGetInternalFailureException(out var internalFailureExceptionValue)) onInternalFailureException(
            internalFailureExceptionValue);
        else if (TryGetServiceUnavailableException(
            out var serviceUnavailableExceptionValue)) onServiceUnavailableException(serviceUnavailableExceptionValue);
        else if (TryGetUnauthorizedException(out var unauthorizedExceptionValue)) onUnauthorizedException(
            unauthorizedExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RegisterCertificate2Error)} holds no value.");
    }

    private static Task<RegisterCertificate2Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<CertificateValidationException>().As(AsCertificateValidationException),
            401 => response.Json<UnauthorizedException>().As(AsUnauthorizedException),
            406 => response.Json<CertificateStateException>().As(AsCertificateStateException),
            409 => response.Json<CertificateConflictException>().As(AsCertificateConflictException),
            500 => response.Json<InternalFailureException>().As(AsInternalFailureException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RegisterCertificate2Error> Response { get; } = new(Create);
}
