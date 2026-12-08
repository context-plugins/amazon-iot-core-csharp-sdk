using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class RegisterCertificateWithoutCa2Error : ApiError
{
    private readonly Optional<CertificateStateException> _certificateStateExceptionValue;

    private readonly Optional<CertificateValidationException> _certificateValidationExceptionValue;

    private readonly Optional<InternalFailureException> _internalFailureExceptionValue;

    private readonly Optional<ResourceAlreadyExistsException> _resourceAlreadyExistsExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private readonly Optional<UnauthorizedException> _unauthorizedExceptionValue;

    private RegisterCertificateWithoutCa2Error(Optional<CertificateStateException> certificateStateExceptionValue,
        Optional<CertificateValidationException> certificateValidationExceptionValue,
        Optional<InternalFailureException> internalFailureExceptionValue,
        Optional<ResourceAlreadyExistsException> resourceAlreadyExistsExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<UnauthorizedException> unauthorizedExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _certificateStateExceptionValue = certificateStateExceptionValue;
        _certificateValidationExceptionValue = certificateValidationExceptionValue;
        _internalFailureExceptionValue = internalFailureExceptionValue;
        _resourceAlreadyExistsExceptionValue = resourceAlreadyExistsExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
        _unauthorizedExceptionValue = unauthorizedExceptionValue;
    }

    private static RegisterCertificateWithoutCa2Error AsCertificateStateException(CertificateStateException value) =>
        new(Optional<CertificateStateException>.Some(value), default, default, default, default, default, default);

    private static RegisterCertificateWithoutCa2Error AsCertificateValidationException(CertificateValidationException value) =>
        new(default, Optional<CertificateValidationException>.Some(value), default, default, default, default, default);

    private static RegisterCertificateWithoutCa2Error AsInternalFailureException(InternalFailureException value) =>
        new(default, default, Optional<InternalFailureException>.Some(value), default, default, default, default);

    private static RegisterCertificateWithoutCa2Error AsResourceAlreadyExistsException(ResourceAlreadyExistsException value) =>
        new(default, default, default, Optional<ResourceAlreadyExistsException>.Some(value), default, default, default);

    private static RegisterCertificateWithoutCa2Error AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(default, default, default, default, Optional<ServiceUnavailableException>.Some(value), default, default);

    private static RegisterCertificateWithoutCa2Error AsUnauthorizedException(UnauthorizedException value) =>
        new(default, default, default, default, default, Optional<UnauthorizedException>.Some(value), default);

    private static RegisterCertificateWithoutCa2Error AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCertificateStateException([NotNullWhen(true)] out CertificateStateException? value) =>
        _certificateStateExceptionValue.TryGetValue(out value);

    public bool TryGetCertificateValidationException([NotNullWhen(true)] out CertificateValidationException? value) =>
        _certificateValidationExceptionValue.TryGetValue(out value);

    public bool TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value) =>
        _internalFailureExceptionValue.TryGetValue(out value);

    public bool TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value) =>
        _resourceAlreadyExistsExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public bool TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value) =>
        _unauthorizedExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CertificateStateException, TResult> onCertificateStateException,
        Func<CertificateValidationException, TResult> onCertificateValidationException,
        Func<InternalFailureException, TResult> onInternalFailureException,
        Func<ResourceAlreadyExistsException, TResult> onResourceAlreadyExistsException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<UnauthorizedException, TResult> onUnauthorizedException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCertificateStateException(
                out var certificateStateExceptionValue) => onCertificateStateException(certificateStateExceptionValue),
            _ when TryGetCertificateValidationException(
                out var certificateValidationExceptionValue) => onCertificateValidationException(
                certificateValidationExceptionValue),
            _ when TryGetInternalFailureException(out var internalFailureExceptionValue) => onInternalFailureException(
                internalFailureExceptionValue),
            _ when TryGetResourceAlreadyExistsException(
                out var resourceAlreadyExistsExceptionValue) => onResourceAlreadyExistsException(
                resourceAlreadyExistsExceptionValue),
            _ when TryGetServiceUnavailableException(
                out var serviceUnavailableExceptionValue) => onServiceUnavailableException(
                serviceUnavailableExceptionValue),
            _ when TryGetUnauthorizedException(out var unauthorizedExceptionValue) => onUnauthorizedException(
                unauthorizedExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RegisterCertificateWithoutCa2Error)} holds no value.")
        };

    public void Match(Action<CertificateStateException> onCertificateStateException,
        Action<CertificateValidationException> onCertificateValidationException,
        Action<InternalFailureException> onInternalFailureException,
        Action<ResourceAlreadyExistsException> onResourceAlreadyExistsException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<UnauthorizedException> onUnauthorizedException,
        Action<RawError> otherwise)
    {
        if (TryGetCertificateStateException(out var certificateStateExceptionValue)) onCertificateStateException(
            certificateStateExceptionValue);
        else if (TryGetCertificateValidationException(
            out var certificateValidationExceptionValue)) onCertificateValidationException(
            certificateValidationExceptionValue);
        else if (TryGetInternalFailureException(out var internalFailureExceptionValue)) onInternalFailureException(
            internalFailureExceptionValue);
        else if (TryGetResourceAlreadyExistsException(
            out var resourceAlreadyExistsExceptionValue)) onResourceAlreadyExistsException(
            resourceAlreadyExistsExceptionValue);
        else if (TryGetServiceUnavailableException(
            out var serviceUnavailableExceptionValue)) onServiceUnavailableException(serviceUnavailableExceptionValue);
        else if (TryGetUnauthorizedException(out var unauthorizedExceptionValue)) onUnauthorizedException(
            unauthorizedExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RegisterCertificateWithoutCa2Error)} holds no value.");
    }

    private static Task<RegisterCertificateWithoutCa2Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<CertificateValidationException>().As(AsCertificateValidationException),
            401 => response.Json<UnauthorizedException>().As(AsUnauthorizedException),
            406 => response.Json<CertificateStateException>().As(AsCertificateStateException),
            409 => response.Json<ResourceAlreadyExistsException>().As(AsResourceAlreadyExistsException),
            500 => response.Json<InternalFailureException>().As(AsInternalFailureException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RegisterCertificateWithoutCa2Error> Response { get; } = new(Create);
}
