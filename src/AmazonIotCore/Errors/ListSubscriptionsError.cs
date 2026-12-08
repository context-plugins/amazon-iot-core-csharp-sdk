using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class ListSubscriptionsError : ApiError
{
    private readonly Optional<ForbiddenException> _forbiddenExceptionValue;

    private readonly Optional<InternalFailureException> _internalFailureExceptionValue;

    private readonly Optional<InvalidRequestException> _invalidRequestExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private ListSubscriptionsError(Optional<ForbiddenException> forbiddenExceptionValue,
        Optional<InternalFailureException> internalFailureExceptionValue,
        Optional<InvalidRequestException> invalidRequestExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _forbiddenExceptionValue = forbiddenExceptionValue;
        _internalFailureExceptionValue = internalFailureExceptionValue;
        _invalidRequestExceptionValue = invalidRequestExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static ListSubscriptionsError AsForbiddenException(ForbiddenException value) =>
        new(Optional<ForbiddenException>.Some(value), default, default, default, default, default);

    private static ListSubscriptionsError AsInternalFailureException(InternalFailureException value) =>
        new(default, Optional<InternalFailureException>.Some(value), default, default, default, default);

    private static ListSubscriptionsError AsInvalidRequestException(InvalidRequestException value) =>
        new(default, default, Optional<InvalidRequestException>.Some(value), default, default, default);

    private static ListSubscriptionsError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, Optional<ResourceNotFoundException>.Some(value), default, default);

    private static ListSubscriptionsError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static ListSubscriptionsError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value) =>
        _forbiddenExceptionValue.TryGetValue(out value);

    public bool TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value) =>
        _internalFailureExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value) =>
        _invalidRequestExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ForbiddenException, TResult> onForbiddenException,
        Func<InternalFailureException, TResult> onInternalFailureException,
        Func<InvalidRequestException, TResult> onInvalidRequestException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetForbiddenException(out var forbiddenExceptionValue) => onForbiddenException(
                forbiddenExceptionValue),
            _ when TryGetInternalFailureException(out var internalFailureExceptionValue) => onInternalFailureException(
                internalFailureExceptionValue),
            _ when TryGetInvalidRequestException(out var invalidRequestExceptionValue) => onInvalidRequestException(
                invalidRequestExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListSubscriptionsError)} holds no value.")
        };

    public void Match(Action<ForbiddenException> onForbiddenException,
        Action<InternalFailureException> onInternalFailureException,
        Action<InvalidRequestException> onInvalidRequestException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetForbiddenException(out var forbiddenExceptionValue)) onForbiddenException(forbiddenExceptionValue);
        else if (TryGetInternalFailureException(out var internalFailureExceptionValue)) onInternalFailureException(
            internalFailureExceptionValue);
        else if (TryGetInvalidRequestException(out var invalidRequestExceptionValue)) onInvalidRequestException(
            invalidRequestExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListSubscriptionsError)} holds no value.");
    }

    private static Task<ListSubscriptionsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidRequestException>().As(AsInvalidRequestException),
            403 => response.Json<ForbiddenException>().As(AsForbiddenException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalFailureException>().As(AsInternalFailureException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListSubscriptionsError> Response { get; } = new(Create);
}
