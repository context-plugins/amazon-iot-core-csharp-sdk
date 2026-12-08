using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class CreateDynamicThingGroupError : ApiError
{
    private readonly Optional<InternalFailureException> _internalFailureExceptionValue;

    private readonly Optional<InvalidQueryException> _invalidQueryExceptionValue;

    private readonly Optional<LimitExceededException> _limitExceededExceptionValue;

    private readonly Optional<ResourceAlreadyExistsException> _resourceAlreadyExistsExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private CreateDynamicThingGroupError(Optional<InternalFailureException> internalFailureExceptionValue,
        Optional<InvalidQueryException> invalidQueryExceptionValue,
        Optional<LimitExceededException> limitExceededExceptionValue,
        Optional<ResourceAlreadyExistsException> resourceAlreadyExistsExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _internalFailureExceptionValue = internalFailureExceptionValue;
        _invalidQueryExceptionValue = invalidQueryExceptionValue;
        _limitExceededExceptionValue = limitExceededExceptionValue;
        _resourceAlreadyExistsExceptionValue = resourceAlreadyExistsExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
    }

    private static CreateDynamicThingGroupError AsInternalFailureException(InternalFailureException value) =>
        new(Optional<InternalFailureException>.Some(value), default, default, default, default, default);

    private static CreateDynamicThingGroupError AsInvalidQueryException(InvalidQueryException value) =>
        new(default, Optional<InvalidQueryException>.Some(value), default, default, default, default);

    private static CreateDynamicThingGroupError AsLimitExceededException(LimitExceededException value) =>
        new(default, default, Optional<LimitExceededException>.Some(value), default, default, default);

    private static CreateDynamicThingGroupError AsResourceAlreadyExistsException(ResourceAlreadyExistsException value) =>
        new(default, default, default, Optional<ResourceAlreadyExistsException>.Some(value), default, default);

    private static CreateDynamicThingGroupError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, default, Optional<ResourceNotFoundException>.Some(value), default);

    private static CreateDynamicThingGroupError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value) =>
        _internalFailureExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidQueryException([NotNullWhen(true)] out InvalidQueryException? value) =>
        _invalidQueryExceptionValue.TryGetValue(out value);

    public bool TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value) =>
        _limitExceededExceptionValue.TryGetValue(out value);

    public bool TryGetResourceAlreadyExistsException([NotNullWhen(true)] out ResourceAlreadyExistsException? value) =>
        _resourceAlreadyExistsExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InternalFailureException, TResult> onInternalFailureException,
        Func<InvalidQueryException, TResult> onInvalidQueryException,
        Func<LimitExceededException, TResult> onLimitExceededException,
        Func<ResourceAlreadyExistsException, TResult> onResourceAlreadyExistsException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInternalFailureException(out var internalFailureExceptionValue) => onInternalFailureException(
                internalFailureExceptionValue),
            _ when TryGetInvalidQueryException(out var invalidQueryExceptionValue) => onInvalidQueryException(
                invalidQueryExceptionValue),
            _ when TryGetLimitExceededException(out var limitExceededExceptionValue) => onLimitExceededException(
                limitExceededExceptionValue),
            _ when TryGetResourceAlreadyExistsException(
                out var resourceAlreadyExistsExceptionValue) => onResourceAlreadyExistsException(
                resourceAlreadyExistsExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateDynamicThingGroupError)} holds no value.")
        };

    public void Match(Action<InternalFailureException> onInternalFailureException,
        Action<InvalidQueryException> onInvalidQueryException,
        Action<LimitExceededException> onLimitExceededException,
        Action<ResourceAlreadyExistsException> onResourceAlreadyExistsException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<RawError> otherwise)
    {
        if (TryGetInternalFailureException(out var internalFailureExceptionValue)) onInternalFailureException(
            internalFailureExceptionValue);
        else if (TryGetInvalidQueryException(out var invalidQueryExceptionValue)) onInvalidQueryException(
            invalidQueryExceptionValue);
        else if (TryGetLimitExceededException(out var limitExceededExceptionValue)) onLimitExceededException(
            limitExceededExceptionValue);
        else if (TryGetResourceAlreadyExistsException(
            out var resourceAlreadyExistsExceptionValue)) onResourceAlreadyExistsException(
            resourceAlreadyExistsExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateDynamicThingGroupError)} holds no value.");
    }

    private static Task<CreateDynamicThingGroupError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidQueryException>().As(AsInvalidQueryException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<ResourceAlreadyExistsException>().As(AsResourceAlreadyExistsException),
            410 => response.Json<LimitExceededException>().As(AsLimitExceededException),
            500 => response.Json<InternalFailureException>().As(AsInternalFailureException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateDynamicThingGroupError> Response { get; } = new(Create);
}
