using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class UpdateThingShadowError : ApiError
{
    private readonly Optional<DataAtsIotConflictException> _dataAtsIotConflictExceptionValue;

    private readonly Optional<InternalFailureException> _internalFailureExceptionValue;

    private readonly Optional<InvalidRequestException> _invalidRequestExceptionValue;

    private readonly Optional<MethodNotAllowedException> _methodNotAllowedExceptionValue;

    private readonly Optional<RequestEntityTooLargeException> _requestEntityTooLargeExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private readonly Optional<UnauthorizedException> _unauthorizedExceptionValue;

    private readonly Optional<UnsupportedDocumentEncodingException> _unsupportedDocumentEncodingExceptionValue;

    private UpdateThingShadowError(Optional<DataAtsIotConflictException> dataAtsIotConflictExceptionValue,
        Optional<InternalFailureException> internalFailureExceptionValue,
        Optional<InvalidRequestException> invalidRequestExceptionValue,
        Optional<MethodNotAllowedException> methodNotAllowedExceptionValue,
        Optional<RequestEntityTooLargeException> requestEntityTooLargeExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<UnauthorizedException> unauthorizedExceptionValue,
        Optional<UnsupportedDocumentEncodingException> unsupportedDocumentEncodingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _dataAtsIotConflictExceptionValue = dataAtsIotConflictExceptionValue;
        _internalFailureExceptionValue = internalFailureExceptionValue;
        _invalidRequestExceptionValue = invalidRequestExceptionValue;
        _methodNotAllowedExceptionValue = methodNotAllowedExceptionValue;
        _requestEntityTooLargeExceptionValue = requestEntityTooLargeExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
        _unauthorizedExceptionValue = unauthorizedExceptionValue;
        _unsupportedDocumentEncodingExceptionValue = unsupportedDocumentEncodingExceptionValue;
    }

    private static UpdateThingShadowError AsDataAtsIotConflictException(DataAtsIotConflictException value) =>
        new(
            Optional<DataAtsIotConflictException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static UpdateThingShadowError AsInternalFailureException(InternalFailureException value) =>
        new(
            default,
            Optional<InternalFailureException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static UpdateThingShadowError AsInvalidRequestException(InvalidRequestException value) =>
        new(
            default,
            default,
            Optional<InvalidRequestException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static UpdateThingShadowError AsMethodNotAllowedException(MethodNotAllowedException value) =>
        new(
            default,
            default,
            default,
            Optional<MethodNotAllowedException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static UpdateThingShadowError AsRequestEntityTooLargeException(RequestEntityTooLargeException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<RequestEntityTooLargeException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static UpdateThingShadowError AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<ServiceUnavailableException>.Some(value),
            default,
            default,
            default,
            default);

    private static UpdateThingShadowError AsThrottlingException(ThrottlingException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<ThrottlingException>.Some(value),
            default,
            default,
            default);

    private static UpdateThingShadowError AsUnauthorizedException(UnauthorizedException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<UnauthorizedException>.Some(value),
            default,
            default);

    private static UpdateThingShadowError AsUnsupportedDocumentEncodingException(UnsupportedDocumentEncodingException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<UnsupportedDocumentEncodingException>.Some(value),
            default);

    private static UpdateThingShadowError AsFallback(RawError value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<RawError>.Some(value));

    public bool TryGetDataAtsIotConflictException([NotNullWhen(true)] out DataAtsIotConflictException? value) =>
        _dataAtsIotConflictExceptionValue.TryGetValue(out value);

    public bool TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value) =>
        _internalFailureExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value) =>
        _invalidRequestExceptionValue.TryGetValue(out value);

    public bool TryGetMethodNotAllowedException([NotNullWhen(true)] out MethodNotAllowedException? value) =>
        _methodNotAllowedExceptionValue.TryGetValue(out value);

    public bool TryGetRequestEntityTooLargeException([NotNullWhen(true)] out RequestEntityTooLargeException? value) =>
        _requestEntityTooLargeExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public bool TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value) =>
        _unauthorizedExceptionValue.TryGetValue(out value);

    public bool TryGetUnsupportedDocumentEncodingException([NotNullWhen(true)] out UnsupportedDocumentEncodingException? value) =>
        _unsupportedDocumentEncodingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DataAtsIotConflictException, TResult> onDataAtsIotConflictException,
        Func<InternalFailureException, TResult> onInternalFailureException,
        Func<InvalidRequestException, TResult> onInvalidRequestException,
        Func<MethodNotAllowedException, TResult> onMethodNotAllowedException,
        Func<RequestEntityTooLargeException, TResult> onRequestEntityTooLargeException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<UnauthorizedException, TResult> onUnauthorizedException,
        Func<UnsupportedDocumentEncodingException, TResult> onUnsupportedDocumentEncodingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDataAtsIotConflictException(
                out var dataAtsIotConflictExceptionValue) => onDataAtsIotConflictException(
                dataAtsIotConflictExceptionValue),
            _ when TryGetInternalFailureException(out var internalFailureExceptionValue) => onInternalFailureException(
                internalFailureExceptionValue),
            _ when TryGetInvalidRequestException(out var invalidRequestExceptionValue) => onInvalidRequestException(
                invalidRequestExceptionValue),
            _ when TryGetMethodNotAllowedException(
                out var methodNotAllowedExceptionValue) => onMethodNotAllowedException(methodNotAllowedExceptionValue),
            _ when TryGetRequestEntityTooLargeException(
                out var requestEntityTooLargeExceptionValue) => onRequestEntityTooLargeException(
                requestEntityTooLargeExceptionValue),
            _ when TryGetServiceUnavailableException(
                out var serviceUnavailableExceptionValue) => onServiceUnavailableException(
                serviceUnavailableExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetUnauthorizedException(out var unauthorizedExceptionValue) => onUnauthorizedException(
                unauthorizedExceptionValue),
            _ when TryGetUnsupportedDocumentEncodingException(
                out var unsupportedDocumentEncodingExceptionValue) => onUnsupportedDocumentEncodingException(
                unsupportedDocumentEncodingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateThingShadowError)} holds no value.")
        };

    public void Match(Action<DataAtsIotConflictException> onDataAtsIotConflictException,
        Action<InternalFailureException> onInternalFailureException,
        Action<InvalidRequestException> onInvalidRequestException,
        Action<MethodNotAllowedException> onMethodNotAllowedException,
        Action<RequestEntityTooLargeException> onRequestEntityTooLargeException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<ThrottlingException> onThrottlingException,
        Action<UnauthorizedException> onUnauthorizedException,
        Action<UnsupportedDocumentEncodingException> onUnsupportedDocumentEncodingException,
        Action<RawError> otherwise)
    {
        if (TryGetDataAtsIotConflictException(out var dataAtsIotConflictExceptionValue)) onDataAtsIotConflictException(
            dataAtsIotConflictExceptionValue);
        else if (TryGetInternalFailureException(out var internalFailureExceptionValue)) onInternalFailureException(
            internalFailureExceptionValue);
        else if (TryGetInvalidRequestException(out var invalidRequestExceptionValue)) onInvalidRequestException(
            invalidRequestExceptionValue);
        else if (TryGetMethodNotAllowedException(out var methodNotAllowedExceptionValue)) onMethodNotAllowedException(
            methodNotAllowedExceptionValue);
        else if (TryGetRequestEntityTooLargeException(
            out var requestEntityTooLargeExceptionValue)) onRequestEntityTooLargeException(
            requestEntityTooLargeExceptionValue);
        else if (TryGetServiceUnavailableException(
            out var serviceUnavailableExceptionValue)) onServiceUnavailableException(serviceUnavailableExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetUnauthorizedException(out var unauthorizedExceptionValue)) onUnauthorizedException(
            unauthorizedExceptionValue);
        else if (TryGetUnsupportedDocumentEncodingException(
            out var unsupportedDocumentEncodingExceptionValue)) onUnsupportedDocumentEncodingException(
            unsupportedDocumentEncodingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateThingShadowError)} holds no value.");
    }

    private static Task<UpdateThingShadowError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidRequestException>().As(AsInvalidRequestException),
            401 => response.Json<UnauthorizedException>().As(AsUnauthorizedException),
            405 => response.Json<MethodNotAllowedException>().As(AsMethodNotAllowedException),
            409 => response.Json<DataAtsIotConflictException>().As(AsDataAtsIotConflictException),
            413 => response.Json<RequestEntityTooLargeException>().As(AsRequestEntityTooLargeException),
            415 => response.Json<UnsupportedDocumentEncodingException>().As(AsUnsupportedDocumentEncodingException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalFailureException>().As(AsInternalFailureException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateThingShadowError> Response { get; } = new(Create);
}
