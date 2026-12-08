using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class GetThingConnectivityDataError : ApiError
{
    private readonly Optional<IndexNotReadyException> _indexNotReadyExceptionValue;

    private readonly Optional<InternalFailureException> _internalFailureExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private readonly Optional<UnauthorizedException> _unauthorizedExceptionValue;

    private GetThingConnectivityDataError(Optional<IndexNotReadyException> indexNotReadyExceptionValue,
        Optional<InternalFailureException> internalFailureExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<UnauthorizedException> unauthorizedExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _indexNotReadyExceptionValue = indexNotReadyExceptionValue;
        _internalFailureExceptionValue = internalFailureExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
        _unauthorizedExceptionValue = unauthorizedExceptionValue;
    }

    private static GetThingConnectivityDataError AsIndexNotReadyException(IndexNotReadyException value) =>
        new(Optional<IndexNotReadyException>.Some(value), default, default, default, default, default);

    private static GetThingConnectivityDataError AsInternalFailureException(InternalFailureException value) =>
        new(default, Optional<InternalFailureException>.Some(value), default, default, default, default);

    private static GetThingConnectivityDataError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, Optional<ResourceNotFoundException>.Some(value), default, default, default);

    private static GetThingConnectivityDataError AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(default, default, default, Optional<ServiceUnavailableException>.Some(value), default, default);

    private static GetThingConnectivityDataError AsUnauthorizedException(UnauthorizedException value) =>
        new(default, default, default, default, Optional<UnauthorizedException>.Some(value), default);

    private static GetThingConnectivityDataError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetIndexNotReadyException([NotNullWhen(true)] out IndexNotReadyException? value) =>
        _indexNotReadyExceptionValue.TryGetValue(out value);

    public bool TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value) =>
        _internalFailureExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public bool TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value) =>
        _unauthorizedExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IndexNotReadyException, TResult> onIndexNotReadyException,
        Func<InternalFailureException, TResult> onInternalFailureException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<UnauthorizedException, TResult> onUnauthorizedException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetIndexNotReadyException(out var indexNotReadyExceptionValue) => onIndexNotReadyException(
                indexNotReadyExceptionValue),
            _ when TryGetInternalFailureException(out var internalFailureExceptionValue) => onInternalFailureException(
                internalFailureExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServiceUnavailableException(
                out var serviceUnavailableExceptionValue) => onServiceUnavailableException(
                serviceUnavailableExceptionValue),
            _ when TryGetUnauthorizedException(out var unauthorizedExceptionValue) => onUnauthorizedException(
                unauthorizedExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetThingConnectivityDataError)} holds no value.")
        };

    public void Match(Action<IndexNotReadyException> onIndexNotReadyException,
        Action<InternalFailureException> onInternalFailureException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<UnauthorizedException> onUnauthorizedException,
        Action<RawError> otherwise)
    {
        if (TryGetIndexNotReadyException(out var indexNotReadyExceptionValue)) onIndexNotReadyException(
            indexNotReadyExceptionValue);
        else if (TryGetInternalFailureException(out var internalFailureExceptionValue)) onInternalFailureException(
            internalFailureExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServiceUnavailableException(
            out var serviceUnavailableExceptionValue)) onServiceUnavailableException(serviceUnavailableExceptionValue);
        else if (TryGetUnauthorizedException(out var unauthorizedExceptionValue)) onUnauthorizedException(
            unauthorizedExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetThingConnectivityDataError)} holds no value.");
    }

    private static Task<GetThingConnectivityDataError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<IndexNotReadyException>().As(AsIndexNotReadyException),
            401 => response.Json<UnauthorizedException>().As(AsUnauthorizedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            500 => response.Json<InternalFailureException>().As(AsInternalFailureException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetThingConnectivityDataError> Response { get; } = new(Create);
}
