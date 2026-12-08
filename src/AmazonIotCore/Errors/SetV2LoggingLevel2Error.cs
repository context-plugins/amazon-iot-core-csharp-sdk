using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class SetV2LoggingLevel2Error : ApiError
{
    private readonly Optional<InternalException> _internalExceptionValue;

    private readonly Optional<InvalidRequestException> _invalidRequestExceptionValue;

    private readonly Optional<LimitExceededException> _limitExceededExceptionValue;

    private readonly Optional<NotConfiguredException> _notConfiguredExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private SetV2LoggingLevel2Error(Optional<InternalException> internalExceptionValue,
        Optional<InvalidRequestException> invalidRequestExceptionValue,
        Optional<LimitExceededException> limitExceededExceptionValue,
        Optional<NotConfiguredException> notConfiguredExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _internalExceptionValue = internalExceptionValue;
        _invalidRequestExceptionValue = invalidRequestExceptionValue;
        _limitExceededExceptionValue = limitExceededExceptionValue;
        _notConfiguredExceptionValue = notConfiguredExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
    }

    private static SetV2LoggingLevel2Error AsInternalException(InternalException value) =>
        new(Optional<InternalException>.Some(value), default, default, default, default, default);

    private static SetV2LoggingLevel2Error AsInvalidRequestException(InvalidRequestException value) =>
        new(default, Optional<InvalidRequestException>.Some(value), default, default, default, default);

    private static SetV2LoggingLevel2Error AsLimitExceededException(LimitExceededException value) =>
        new(default, default, Optional<LimitExceededException>.Some(value), default, default, default);

    private static SetV2LoggingLevel2Error AsNotConfiguredException(NotConfiguredException value) =>
        new(default, default, default, Optional<NotConfiguredException>.Some(value), default, default);

    private static SetV2LoggingLevel2Error AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(default, default, default, default, Optional<ServiceUnavailableException>.Some(value), default);

    private static SetV2LoggingLevel2Error AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetInternalException([NotNullWhen(true)] out InternalException? value) =>
        _internalExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value) =>
        _invalidRequestExceptionValue.TryGetValue(out value);

    public bool TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value) =>
        _limitExceededExceptionValue.TryGetValue(out value);

    public bool TryGetNotConfiguredException([NotNullWhen(true)] out NotConfiguredException? value) =>
        _notConfiguredExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InternalException, TResult> onInternalException,
        Func<InvalidRequestException, TResult> onInvalidRequestException,
        Func<LimitExceededException, TResult> onLimitExceededException,
        Func<NotConfiguredException, TResult> onNotConfiguredException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInternalException(out var internalExceptionValue) => onInternalException(
                internalExceptionValue),
            _ when TryGetInvalidRequestException(out var invalidRequestExceptionValue) => onInvalidRequestException(
                invalidRequestExceptionValue),
            _ when TryGetLimitExceededException(out var limitExceededExceptionValue) => onLimitExceededException(
                limitExceededExceptionValue),
            _ when TryGetNotConfiguredException(out var notConfiguredExceptionValue) => onNotConfiguredException(
                notConfiguredExceptionValue),
            _ when TryGetServiceUnavailableException(
                out var serviceUnavailableExceptionValue) => onServiceUnavailableException(
                serviceUnavailableExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SetV2LoggingLevel2Error)} holds no value.")
        };

    public void Match(Action<InternalException> onInternalException,
        Action<InvalidRequestException> onInvalidRequestException,
        Action<LimitExceededException> onLimitExceededException,
        Action<NotConfiguredException> onNotConfiguredException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<RawError> otherwise)
    {
        if (TryGetInternalException(out var internalExceptionValue)) onInternalException(internalExceptionValue);
        else if (TryGetInvalidRequestException(out var invalidRequestExceptionValue)) onInvalidRequestException(
            invalidRequestExceptionValue);
        else if (TryGetLimitExceededException(out var limitExceededExceptionValue)) onLimitExceededException(
            limitExceededExceptionValue);
        else if (TryGetNotConfiguredException(out var notConfiguredExceptionValue)) onNotConfiguredException(
            notConfiguredExceptionValue);
        else if (TryGetServiceUnavailableException(
            out var serviceUnavailableExceptionValue)) onServiceUnavailableException(serviceUnavailableExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SetV2LoggingLevel2Error)} holds no value.");
    }

    private static Task<SetV2LoggingLevel2Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidRequestException>().As(AsInvalidRequestException),
            404 => response.Json<NotConfiguredException>().As(AsNotConfiguredException),
            410 => response.Json<LimitExceededException>().As(AsLimitExceededException),
            500 => response.Json<InternalException>().As(AsInternalException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SetV2LoggingLevel2Error> Response { get; } = new(Create);
}
