using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class RegisterCaCertificate2Error : ApiError
{
    private readonly Optional<CertificateValidationException> _certificateValidationExceptionValue;

    private readonly Optional<InternalFailureException> _internalFailureExceptionValue;

    private readonly Optional<LimitExceededException> _limitExceededExceptionValue;

    private readonly Optional<ResourceAlreadyExistsException> _resourceAlreadyExistsExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private readonly Optional<UnauthorizedException> _unauthorizedExceptionValue;

    private RegisterCaCertificate2Error(Optional<CertificateValidationException> certificateValidationExceptionValue,
        Optional<InternalFailureException> internalFailureExceptionValue,
        Optional<LimitExceededException> limitExceededExceptionValue,
        Optional<ResourceAlreadyExistsException> resourceAlreadyExistsExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<UnauthorizedException> unauthorizedExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _certificateValidationExceptionValue = certificateValidationExceptionValue;
        _internalFailureExceptionValue = internalFailureExceptionValue;
        _limitExceededExceptionValue = limitExceededExceptionValue;
        _resourceAlreadyExistsExceptionValue = resourceAlreadyExistsExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
        _unauthorizedExceptionValue = unauthorizedExceptionValue;
    }

    private static RegisterCaCertificate2Error AsCertificateValidationException(CertificateValidationException value) =>
        new(
            Optional<CertificateValidationException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static RegisterCaCertificate2Error AsInternalFailureException(InternalFailureException value) =>
        new(
            default,
            Optional<InternalFailureException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static RegisterCaCertificate2Error AsLimitExceededException(LimitExceededException value) =>
        new(
            default,
            default,
            Optional<LimitExceededException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static RegisterCaCertificate2Error AsResourceAlreadyExistsException(ResourceAlreadyExistsException value) =>
        new(
            default,
            default,
            default,
            Optional<ResourceAlreadyExistsException>.Some(value),
            default,
            default,
            default,
            default);

    private static RegisterCaCertificate2Error AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<ResourceNotFoundException>.Some(value),
            default,
            default,
            default);

    private static RegisterCaCertificate2Error AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<ServiceUnavailableException>.Some(value),
            default,
            default);

    private static RegisterCaCertificate2Error AsUnauthorizedException(UnauthorizedException value) =>
        new(default, default, default, default, default, default, Optional<UnauthorizedException>.Some(value), default);

    private static RegisterCaCertificate2Error AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCertificateValidationException([NotNullWhen(true)] out CertificateValidationException? value) =>
        _certificateValidationExceptionValue.TryGetValue(out value);

    public bool TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value) =>
        _internalFailureExceptionValue.TryGetValue(out value);

    public bool TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value) =>
        _limitExceededExceptionValue.TryGetValue(out value);

    public bool TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value) =>
        _resourceAlreadyExistsExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public bool TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value) =>
        _unauthorizedExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CertificateValidationException, TResult> onCertificateValidationException,
        Func<InternalFailureException, TResult> onInternalFailureException,
        Func<LimitExceededException, TResult> onLimitExceededException,
        Func<ResourceAlreadyExistsException, TResult> onResourceAlreadyExistsException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<UnauthorizedException, TResult> onUnauthorizedException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCertificateValidationException(
                out var certificateValidationExceptionValue) => onCertificateValidationException(
                certificateValidationExceptionValue),
            _ when TryGetInternalFailureException(out var internalFailureExceptionValue) => onInternalFailureException(
                internalFailureExceptionValue),
            _ when TryGetLimitExceededException(out var limitExceededExceptionValue) => onLimitExceededException(
                limitExceededExceptionValue),
            _ when TryGetResourceAlreadyExistsException(
                out var resourceAlreadyExistsExceptionValue) => onResourceAlreadyExistsException(
                resourceAlreadyExistsExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServiceUnavailableException(
                out var serviceUnavailableExceptionValue) => onServiceUnavailableException(
                serviceUnavailableExceptionValue),
            _ when TryGetUnauthorizedException(out var unauthorizedExceptionValue) => onUnauthorizedException(
                unauthorizedExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RegisterCaCertificate2Error)} holds no value.")
        };

    public void Match(Action<CertificateValidationException> onCertificateValidationException,
        Action<InternalFailureException> onInternalFailureException,
        Action<LimitExceededException> onLimitExceededException,
        Action<ResourceAlreadyExistsException> onResourceAlreadyExistsException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<UnauthorizedException> onUnauthorizedException,
        Action<RawError> otherwise)
    {
        if (TryGetCertificateValidationException(
            out var certificateValidationExceptionValue)) onCertificateValidationException(
            certificateValidationExceptionValue);
        else if (TryGetInternalFailureException(out var internalFailureExceptionValue)) onInternalFailureException(
            internalFailureExceptionValue);
        else if (TryGetLimitExceededException(out var limitExceededExceptionValue)) onLimitExceededException(
            limitExceededExceptionValue);
        else if (TryGetResourceAlreadyExistsException(
            out var resourceAlreadyExistsExceptionValue)) onResourceAlreadyExistsException(
            resourceAlreadyExistsExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServiceUnavailableException(
            out var serviceUnavailableExceptionValue)) onServiceUnavailableException(serviceUnavailableExceptionValue);
        else if (TryGetUnauthorizedException(out var unauthorizedExceptionValue)) onUnauthorizedException(
            unauthorizedExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RegisterCaCertificate2Error)} holds no value.");
    }

    private static Task<RegisterCaCertificate2Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<CertificateValidationException>().As(AsCertificateValidationException),
            401 => response.Json<UnauthorizedException>().As(AsUnauthorizedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<ResourceAlreadyExistsException>().As(AsResourceAlreadyExistsException),
            410 => response.Json<LimitExceededException>().As(AsLimitExceededException),
            500 => response.Json<InternalFailureException>().As(AsInternalFailureException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RegisterCaCertificate2Error> Response { get; } = new(Create);
}
