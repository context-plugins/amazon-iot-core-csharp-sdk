using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class CreatePolicyVersion2Error : ApiError
{
    private readonly Optional<InternalFailureException> _internalFailureExceptionValue;

    private readonly Optional<InvalidRequestException> _invalidRequestExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private readonly Optional<UnauthorizedException> _unauthorizedExceptionValue;

    private readonly Optional<VersionsLimitExceededException> _versionsLimitExceededExceptionValue;

    private CreatePolicyVersion2Error(Optional<InternalFailureException> internalFailureExceptionValue,
        Optional<InvalidRequestException> invalidRequestExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<UnauthorizedException> unauthorizedExceptionValue,
        Optional<VersionsLimitExceededException> versionsLimitExceededExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _internalFailureExceptionValue = internalFailureExceptionValue;
        _invalidRequestExceptionValue = invalidRequestExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
        _unauthorizedExceptionValue = unauthorizedExceptionValue;
        _versionsLimitExceededExceptionValue = versionsLimitExceededExceptionValue;
    }

    private static CreatePolicyVersion2Error AsInternalFailureException(InternalFailureException value) =>
        new(Optional<InternalFailureException>.Some(value), default, default, default, default, default, default);

    private static CreatePolicyVersion2Error AsInvalidRequestException(InvalidRequestException value) =>
        new(default, Optional<InvalidRequestException>.Some(value), default, default, default, default, default);

    private static CreatePolicyVersion2Error AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, Optional<ResourceNotFoundException>.Some(value), default, default, default, default);

    private static CreatePolicyVersion2Error AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(default, default, default, Optional<ServiceUnavailableException>.Some(value), default, default, default);

    private static CreatePolicyVersion2Error AsUnauthorizedException(UnauthorizedException value) =>
        new(default, default, default, default, Optional<UnauthorizedException>.Some(value), default, default);

    private static CreatePolicyVersion2Error AsVersionsLimitExceededException(VersionsLimitExceededException value) =>
        new(default, default, default, default, default, Optional<VersionsLimitExceededException>.Some(value), default);

    private static CreatePolicyVersion2Error AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value) =>
        _internalFailureExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value) =>
        _invalidRequestExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public bool TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value) =>
        _unauthorizedExceptionValue.TryGetValue(out value);

    public bool TryGetVersionsLimitExceededException([NotNullWhen(true)] out VersionsLimitExceededException? value) =>
        _versionsLimitExceededExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InternalFailureException, TResult> onInternalFailureException,
        Func<InvalidRequestException, TResult> onInvalidRequestException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<UnauthorizedException, TResult> onUnauthorizedException,
        Func<VersionsLimitExceededException, TResult> onVersionsLimitExceededException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInternalFailureException(out var internalFailureExceptionValue) => onInternalFailureException(
                internalFailureExceptionValue),
            _ when TryGetInvalidRequestException(out var invalidRequestExceptionValue) => onInvalidRequestException(
                invalidRequestExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServiceUnavailableException(
                out var serviceUnavailableExceptionValue) => onServiceUnavailableException(
                serviceUnavailableExceptionValue),
            _ when TryGetUnauthorizedException(out var unauthorizedExceptionValue) => onUnauthorizedException(
                unauthorizedExceptionValue),
            _ when TryGetVersionsLimitExceededException(
                out var versionsLimitExceededExceptionValue) => onVersionsLimitExceededException(
                versionsLimitExceededExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreatePolicyVersion2Error)} holds no value.")
        };

    public void Match(Action<InternalFailureException> onInternalFailureException,
        Action<InvalidRequestException> onInvalidRequestException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<UnauthorizedException> onUnauthorizedException,
        Action<VersionsLimitExceededException> onVersionsLimitExceededException,
        Action<RawError> otherwise)
    {
        if (TryGetInternalFailureException(out var internalFailureExceptionValue)) onInternalFailureException(
            internalFailureExceptionValue);
        else if (TryGetInvalidRequestException(out var invalidRequestExceptionValue)) onInvalidRequestException(
            invalidRequestExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServiceUnavailableException(
            out var serviceUnavailableExceptionValue)) onServiceUnavailableException(serviceUnavailableExceptionValue);
        else if (TryGetUnauthorizedException(out var unauthorizedExceptionValue)) onUnauthorizedException(
            unauthorizedExceptionValue);
        else if (TryGetVersionsLimitExceededException(
            out var versionsLimitExceededExceptionValue)) onVersionsLimitExceededException(
            versionsLimitExceededExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreatePolicyVersion2Error)} holds no value.");
    }

    private static Task<CreatePolicyVersion2Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidRequestException>().As(AsInvalidRequestException),
            401 => response.Json<UnauthorizedException>().As(AsUnauthorizedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<VersionsLimitExceededException>().As(AsVersionsLimitExceededException),
            500 => response.Json<InternalFailureException>().As(AsInternalFailureException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreatePolicyVersion2Error> Response { get; } = new(Create);
}
