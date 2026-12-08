using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class DeleteThingShadowError : ApiError
{
    private readonly Optional<InternalFailureException> _internalFailureExceptionValue;

    private readonly Optional<InvalidRequestException> _invalidRequestExceptionValue;

    private readonly Optional<MethodNotAllowedException> _methodNotAllowedExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private readonly Optional<UnauthorizedException> _unauthorizedExceptionValue;

    private readonly Optional<UnsupportedDocumentEncodingException> _unsupportedDocumentEncodingExceptionValue;

    private DeleteThingShadowError(Optional<InternalFailureException> internalFailureExceptionValue,
        Optional<InvalidRequestException> invalidRequestExceptionValue,
        Optional<MethodNotAllowedException> methodNotAllowedExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<UnauthorizedException> unauthorizedExceptionValue,
        Optional<UnsupportedDocumentEncodingException> unsupportedDocumentEncodingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _internalFailureExceptionValue = internalFailureExceptionValue;
        _invalidRequestExceptionValue = invalidRequestExceptionValue;
        _methodNotAllowedExceptionValue = methodNotAllowedExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
        _unauthorizedExceptionValue = unauthorizedExceptionValue;
        _unsupportedDocumentEncodingExceptionValue = unsupportedDocumentEncodingExceptionValue;
    }

    private static DeleteThingShadowError AsInternalFailureException(InternalFailureException value) =>
        new(
            Optional<InternalFailureException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static DeleteThingShadowError AsInvalidRequestException(InvalidRequestException value) =>
        new(
            default,
            Optional<InvalidRequestException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static DeleteThingShadowError AsMethodNotAllowedException(MethodNotAllowedException value) =>
        new(
            default,
            default,
            Optional<MethodNotAllowedException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static DeleteThingShadowError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(
            default,
            default,
            default,
            Optional<ResourceNotFoundException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static DeleteThingShadowError AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<ServiceUnavailableException>.Some(value),
            default,
            default,
            default,
            default);

    private static DeleteThingShadowError AsThrottlingException(ThrottlingException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<ThrottlingException>.Some(value),
            default,
            default,
            default);

    private static DeleteThingShadowError AsUnauthorizedException(UnauthorizedException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<UnauthorizedException>.Some(value),
            default,
            default);

    private static DeleteThingShadowError AsUnsupportedDocumentEncodingException(UnsupportedDocumentEncodingException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<UnsupportedDocumentEncodingException>.Some(value),
            default);

    private static DeleteThingShadowError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value) =>
        _internalFailureExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value) =>
        _invalidRequestExceptionValue.TryGetValue(out value);

    public bool TryGetMethodNotAllowedException([NotNullWhen(true)] out MethodNotAllowedException? value) =>
        _methodNotAllowedExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public bool TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value) =>
        _unauthorizedExceptionValue.TryGetValue(out value);

    public bool TryGetUnsupportedDocumentEncodingException([NotNullWhen(true)] out UnsupportedDocumentEncodingException? value) =>
        _unsupportedDocumentEncodingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InternalFailureException, TResult> onInternalFailureException,
        Func<InvalidRequestException, TResult> onInvalidRequestException,
        Func<MethodNotAllowedException, TResult> onMethodNotAllowedException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<UnauthorizedException, TResult> onUnauthorizedException,
        Func<UnsupportedDocumentEncodingException, TResult> onUnsupportedDocumentEncodingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInternalFailureException(out var internalFailureExceptionValue) => onInternalFailureException(
                internalFailureExceptionValue),
            _ when TryGetInvalidRequestException(out var invalidRequestExceptionValue) => onInvalidRequestException(
                invalidRequestExceptionValue),
            _ when TryGetMethodNotAllowedException(
                out var methodNotAllowedExceptionValue) => onMethodNotAllowedException(methodNotAllowedExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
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
            _ => throw new InvalidOperationException($"{nameof(DeleteThingShadowError)} holds no value.")
        };

    public void Match(Action<InternalFailureException> onInternalFailureException,
        Action<InvalidRequestException> onInvalidRequestException,
        Action<MethodNotAllowedException> onMethodNotAllowedException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<ThrottlingException> onThrottlingException,
        Action<UnauthorizedException> onUnauthorizedException,
        Action<UnsupportedDocumentEncodingException> onUnsupportedDocumentEncodingException,
        Action<RawError> otherwise)
    {
        if (TryGetInternalFailureException(out var internalFailureExceptionValue)) onInternalFailureException(
            internalFailureExceptionValue);
        else if (TryGetInvalidRequestException(out var invalidRequestExceptionValue)) onInvalidRequestException(
            invalidRequestExceptionValue);
        else if (TryGetMethodNotAllowedException(out var methodNotAllowedExceptionValue)) onMethodNotAllowedException(
            methodNotAllowedExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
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
        else throw new InvalidOperationException($"{nameof(DeleteThingShadowError)} holds no value.");
    }

    private static Task<DeleteThingShadowError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidRequestException>().As(AsInvalidRequestException),
            401 => response.Json<UnauthorizedException>().As(AsUnauthorizedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            405 => response.Json<MethodNotAllowedException>().As(AsMethodNotAllowedException),
            415 => response.Json<UnsupportedDocumentEncodingException>().As(AsUnsupportedDocumentEncodingException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalFailureException>().As(AsInternalFailureException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteThingShadowError> Response { get; } = new(Create);
}
