using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class AttachPrincipalPolicyError : ApiError
{
    private readonly Optional<InternalFailureException> _internalFailureExceptionValue;

    private readonly Optional<InvalidRequestException> _invalidRequestExceptionValue;

    private readonly Optional<LimitExceededException> _limitExceededExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private readonly Optional<UnauthorizedException> _unauthorizedExceptionValue;

    private AttachPrincipalPolicyError(Optional<InternalFailureException> internalFailureExceptionValue,
        Optional<InvalidRequestException> invalidRequestExceptionValue,
        Optional<LimitExceededException> limitExceededExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<UnauthorizedException> unauthorizedExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _internalFailureExceptionValue = internalFailureExceptionValue;
        _invalidRequestExceptionValue = invalidRequestExceptionValue;
        _limitExceededExceptionValue = limitExceededExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
        _unauthorizedExceptionValue = unauthorizedExceptionValue;
    }

    private static AttachPrincipalPolicyError AsInternalFailureException(InternalFailureException value) =>
        new(Optional<InternalFailureException>.Some(value), default, default, default, default, default, default);

    private static AttachPrincipalPolicyError AsInvalidRequestException(InvalidRequestException value) =>
        new(default, Optional<InvalidRequestException>.Some(value), default, default, default, default, default);

    private static AttachPrincipalPolicyError AsLimitExceededException(LimitExceededException value) =>
        new(default, default, Optional<LimitExceededException>.Some(value), default, default, default, default);

    private static AttachPrincipalPolicyError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, Optional<ResourceNotFoundException>.Some(value), default, default, default);

    private static AttachPrincipalPolicyError AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(default, default, default, default, Optional<ServiceUnavailableException>.Some(value), default, default);

    private static AttachPrincipalPolicyError AsUnauthorizedException(UnauthorizedException value) =>
        new(default, default, default, default, default, Optional<UnauthorizedException>.Some(value), default);

    private static AttachPrincipalPolicyError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value) =>
        _internalFailureExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value) =>
        _invalidRequestExceptionValue.TryGetValue(out value);

    public bool TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value) =>
        _limitExceededExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public bool TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value) =>
        _unauthorizedExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InternalFailureException, TResult> onInternalFailureException,
        Func<InvalidRequestException, TResult> onInvalidRequestException,
        Func<LimitExceededException, TResult> onLimitExceededException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<UnauthorizedException, TResult> onUnauthorizedException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInternalFailureException(out var internalFailureExceptionValue) => onInternalFailureException(
                internalFailureExceptionValue),
            _ when TryGetInvalidRequestException(out var invalidRequestExceptionValue) => onInvalidRequestException(
                invalidRequestExceptionValue),
            _ when TryGetLimitExceededException(out var limitExceededExceptionValue) => onLimitExceededException(
                limitExceededExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServiceUnavailableException(
                out var serviceUnavailableExceptionValue) => onServiceUnavailableException(
                serviceUnavailableExceptionValue),
            _ when TryGetUnauthorizedException(out var unauthorizedExceptionValue) => onUnauthorizedException(
                unauthorizedExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(AttachPrincipalPolicyError)} holds no value.")
        };

    public void Match(Action<InternalFailureException> onInternalFailureException,
        Action<InvalidRequestException> onInvalidRequestException,
        Action<LimitExceededException> onLimitExceededException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<UnauthorizedException> onUnauthorizedException,
        Action<RawError> otherwise)
    {
        if (TryGetInternalFailureException(out var internalFailureExceptionValue)) onInternalFailureException(
            internalFailureExceptionValue);
        else if (TryGetInvalidRequestException(out var invalidRequestExceptionValue)) onInvalidRequestException(
            invalidRequestExceptionValue);
        else if (TryGetLimitExceededException(out var limitExceededExceptionValue)) onLimitExceededException(
            limitExceededExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServiceUnavailableException(
            out var serviceUnavailableExceptionValue)) onServiceUnavailableException(serviceUnavailableExceptionValue);
        else if (TryGetUnauthorizedException(out var unauthorizedExceptionValue)) onUnauthorizedException(
            unauthorizedExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(AttachPrincipalPolicyError)} holds no value.");
    }

    private static Task<AttachPrincipalPolicyError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidRequestException>().As(AsInvalidRequestException),
            401 => response.Json<UnauthorizedException>().As(AsUnauthorizedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            410 => response.Json<LimitExceededException>().As(AsLimitExceededException),
            500 => response.Json<InternalFailureException>().As(AsInternalFailureException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AttachPrincipalPolicyError> Response { get; } = new(Create);
}
