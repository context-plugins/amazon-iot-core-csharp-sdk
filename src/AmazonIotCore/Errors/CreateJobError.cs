using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class CreateJobError : ApiError
{
    private readonly Optional<InvalidRequestException> _invalidRequestExceptionValue;

    private readonly Optional<LimitExceededException> _limitExceededExceptionValue;

    private readonly Optional<ResourceAlreadyExistsException> _resourceAlreadyExistsExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private CreateJobError(Optional<InvalidRequestException> invalidRequestExceptionValue,
        Optional<LimitExceededException> limitExceededExceptionValue,
        Optional<ResourceAlreadyExistsException> resourceAlreadyExistsExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _invalidRequestExceptionValue = invalidRequestExceptionValue;
        _limitExceededExceptionValue = limitExceededExceptionValue;
        _resourceAlreadyExistsExceptionValue = resourceAlreadyExistsExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
    }

    private static CreateJobError AsInvalidRequestException(InvalidRequestException value) =>
        new(Optional<InvalidRequestException>.Some(value), default, default, default, default, default);

    private static CreateJobError AsLimitExceededException(LimitExceededException value) =>
        new(default, Optional<LimitExceededException>.Some(value), default, default, default, default);

    private static CreateJobError AsResourceAlreadyExistsException(ResourceAlreadyExistsException value) =>
        new(default, default, Optional<ResourceAlreadyExistsException>.Some(value), default, default, default);

    private static CreateJobError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, Optional<ResourceNotFoundException>.Some(value), default, default);

    private static CreateJobError AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(default, default, default, default, Optional<ServiceUnavailableException>.Some(value), default);

    private static CreateJobError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value) =>
        _invalidRequestExceptionValue.TryGetValue(out value);

    public bool TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value) =>
        _limitExceededExceptionValue.TryGetValue(out value);

    public bool TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value) =>
        _resourceAlreadyExistsExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InvalidRequestException, TResult> onInvalidRequestException,
        Func<LimitExceededException, TResult> onLimitExceededException,
        Func<ResourceAlreadyExistsException, TResult> onResourceAlreadyExistsException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidRequestException(out var invalidRequestExceptionValue) => onInvalidRequestException(
                invalidRequestExceptionValue),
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
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateJobError)} holds no value.")
        };

    public void Match(Action<InvalidRequestException> onInvalidRequestException,
        Action<LimitExceededException> onLimitExceededException,
        Action<ResourceAlreadyExistsException> onResourceAlreadyExistsException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<RawError> otherwise)
    {
        if (TryGetInvalidRequestException(out var invalidRequestExceptionValue)) onInvalidRequestException(
            invalidRequestExceptionValue);
        else if (TryGetLimitExceededException(out var limitExceededExceptionValue)) onLimitExceededException(
            limitExceededExceptionValue);
        else if (TryGetResourceAlreadyExistsException(
            out var resourceAlreadyExistsExceptionValue)) onResourceAlreadyExistsException(
            resourceAlreadyExistsExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServiceUnavailableException(
            out var serviceUnavailableExceptionValue)) onServiceUnavailableException(serviceUnavailableExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateJobError)} holds no value.");
    }

    private static Task<CreateJobError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidRequestException>().As(AsInvalidRequestException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<ResourceAlreadyExistsException>().As(AsResourceAlreadyExistsException),
            410 => response.Json<LimitExceededException>().As(AsLimitExceededException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateJobError> Response { get; } = new(Create);
}
