using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class SendDirectMessageError : ApiError
{
    private readonly Optional<ForbiddenException> _forbiddenExceptionValue;

    private readonly Optional<GatewayTimeoutException> _gatewayTimeoutExceptionValue;

    private readonly Optional<InternalFailureException> _internalFailureExceptionValue;

    private readonly Optional<InvalidRequestException> _invalidRequestExceptionValue;

    private readonly Optional<RequestEntityTooLargeException> _requestEntityTooLargeExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private readonly Optional<UnauthorizedException> _unauthorizedExceptionValue;

    private SendDirectMessageError(Optional<ForbiddenException> forbiddenExceptionValue,
        Optional<GatewayTimeoutException> gatewayTimeoutExceptionValue,
        Optional<InternalFailureException> internalFailureExceptionValue,
        Optional<InvalidRequestException> invalidRequestExceptionValue,
        Optional<RequestEntityTooLargeException> requestEntityTooLargeExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<UnauthorizedException> unauthorizedExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _forbiddenExceptionValue = forbiddenExceptionValue;
        _gatewayTimeoutExceptionValue = gatewayTimeoutExceptionValue;
        _internalFailureExceptionValue = internalFailureExceptionValue;
        _invalidRequestExceptionValue = invalidRequestExceptionValue;
        _requestEntityTooLargeExceptionValue = requestEntityTooLargeExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
        _unauthorizedExceptionValue = unauthorizedExceptionValue;
    }

    private static SendDirectMessageError AsForbiddenException(ForbiddenException value) =>
        new(
            Optional<ForbiddenException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static SendDirectMessageError AsGatewayTimeoutException(GatewayTimeoutException value) =>
        new(
            default,
            Optional<GatewayTimeoutException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static SendDirectMessageError AsInternalFailureException(InternalFailureException value) =>
        new(
            default,
            default,
            Optional<InternalFailureException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static SendDirectMessageError AsInvalidRequestException(InvalidRequestException value) =>
        new(
            default,
            default,
            default,
            Optional<InvalidRequestException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static SendDirectMessageError AsRequestEntityTooLargeException(RequestEntityTooLargeException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<RequestEntityTooLargeException>.Some(value),
            default,
            default,
            default,
            default);

    private static SendDirectMessageError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<ResourceNotFoundException>.Some(value),
            default,
            default,
            default);

    private static SendDirectMessageError AsThrottlingException(ThrottlingException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<ThrottlingException>.Some(value),
            default,
            default);

    private static SendDirectMessageError AsUnauthorizedException(UnauthorizedException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<UnauthorizedException>.Some(value),
            default);

    private static SendDirectMessageError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value) =>
        _forbiddenExceptionValue.TryGetValue(out value);

    public bool TryGetGatewayTimeoutException([NotNullWhen(true)] out GatewayTimeoutException? value) =>
        _gatewayTimeoutExceptionValue.TryGetValue(out value);

    public bool TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value) =>
        _internalFailureExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value) =>
        _invalidRequestExceptionValue.TryGetValue(out value);

    public bool TryGetRequestEntityTooLargeException([NotNullWhen(true)] out RequestEntityTooLargeException? value) =>
        _requestEntityTooLargeExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public bool TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value) =>
        _unauthorizedExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ForbiddenException, TResult> onForbiddenException,
        Func<GatewayTimeoutException, TResult> onGatewayTimeoutException,
        Func<InternalFailureException, TResult> onInternalFailureException,
        Func<InvalidRequestException, TResult> onInvalidRequestException,
        Func<RequestEntityTooLargeException, TResult> onRequestEntityTooLargeException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<UnauthorizedException, TResult> onUnauthorizedException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetForbiddenException(out var forbiddenExceptionValue) => onForbiddenException(
                forbiddenExceptionValue),
            _ when TryGetGatewayTimeoutException(out var gatewayTimeoutExceptionValue) => onGatewayTimeoutException(
                gatewayTimeoutExceptionValue),
            _ when TryGetInternalFailureException(out var internalFailureExceptionValue) => onInternalFailureException(
                internalFailureExceptionValue),
            _ when TryGetInvalidRequestException(out var invalidRequestExceptionValue) => onInvalidRequestException(
                invalidRequestExceptionValue),
            _ when TryGetRequestEntityTooLargeException(
                out var requestEntityTooLargeExceptionValue) => onRequestEntityTooLargeException(
                requestEntityTooLargeExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetUnauthorizedException(out var unauthorizedExceptionValue) => onUnauthorizedException(
                unauthorizedExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SendDirectMessageError)} holds no value.")
        };

    public void Match(Action<ForbiddenException> onForbiddenException,
        Action<GatewayTimeoutException> onGatewayTimeoutException,
        Action<InternalFailureException> onInternalFailureException,
        Action<InvalidRequestException> onInvalidRequestException,
        Action<RequestEntityTooLargeException> onRequestEntityTooLargeException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ThrottlingException> onThrottlingException,
        Action<UnauthorizedException> onUnauthorizedException,
        Action<RawError> otherwise)
    {
        if (TryGetForbiddenException(out var forbiddenExceptionValue)) onForbiddenException(forbiddenExceptionValue);
        else if (TryGetGatewayTimeoutException(out var gatewayTimeoutExceptionValue)) onGatewayTimeoutException(
            gatewayTimeoutExceptionValue);
        else if (TryGetInternalFailureException(out var internalFailureExceptionValue)) onInternalFailureException(
            internalFailureExceptionValue);
        else if (TryGetInvalidRequestException(out var invalidRequestExceptionValue)) onInvalidRequestException(
            invalidRequestExceptionValue);
        else if (TryGetRequestEntityTooLargeException(
            out var requestEntityTooLargeExceptionValue)) onRequestEntityTooLargeException(
            requestEntityTooLargeExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetUnauthorizedException(out var unauthorizedExceptionValue)) onUnauthorizedException(
            unauthorizedExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SendDirectMessageError)} holds no value.");
    }

    private static Task<SendDirectMessageError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidRequestException>().As(AsInvalidRequestException),
            401 => response.Json<UnauthorizedException>().As(AsUnauthorizedException),
            403 => response.Json<ForbiddenException>().As(AsForbiddenException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            413 => response.Json<RequestEntityTooLargeException>().As(AsRequestEntityTooLargeException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalFailureException>().As(AsInternalFailureException),
            504 => response.Json<GatewayTimeoutException>().As(AsGatewayTimeoutException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SendDirectMessageError> Response { get; } = new(Create);
}
