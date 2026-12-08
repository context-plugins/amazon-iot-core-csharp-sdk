using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class UpdateDynamicThingGroupError : ApiError
{
    private readonly Optional<InternalFailureException> _internalFailureExceptionValue;

    private readonly Optional<InvalidQueryException> _invalidQueryExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<VersionConflictException> _versionConflictExceptionValue;

    private UpdateDynamicThingGroupError(Optional<InternalFailureException> internalFailureExceptionValue,
        Optional<InvalidQueryException> invalidQueryExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<VersionConflictException> versionConflictExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _internalFailureExceptionValue = internalFailureExceptionValue;
        _invalidQueryExceptionValue = invalidQueryExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _versionConflictExceptionValue = versionConflictExceptionValue;
    }

    private static UpdateDynamicThingGroupError AsInternalFailureException(InternalFailureException value) =>
        new(Optional<InternalFailureException>.Some(value), default, default, default, default);

    private static UpdateDynamicThingGroupError AsInvalidQueryException(InvalidQueryException value) =>
        new(default, Optional<InvalidQueryException>.Some(value), default, default, default);

    private static UpdateDynamicThingGroupError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, Optional<ResourceNotFoundException>.Some(value), default, default);

    private static UpdateDynamicThingGroupError AsVersionConflictException(VersionConflictException value) =>
        new(default, default, default, Optional<VersionConflictException>.Some(value), default);

    private static UpdateDynamicThingGroupError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value) =>
        _internalFailureExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidQueryException([NotNullWhen(true)] out InvalidQueryException? value) =>
        _invalidQueryExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetVersionConflictException([NotNullWhen(true)] out VersionConflictException? value) =>
        _versionConflictExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InternalFailureException, TResult> onInternalFailureException,
        Func<InvalidQueryException, TResult> onInvalidQueryException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<VersionConflictException, TResult> onVersionConflictException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInternalFailureException(out var internalFailureExceptionValue) => onInternalFailureException(
                internalFailureExceptionValue),
            _ when TryGetInvalidQueryException(out var invalidQueryExceptionValue) => onInvalidQueryException(
                invalidQueryExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetVersionConflictException(out var versionConflictExceptionValue) => onVersionConflictException(
                versionConflictExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateDynamicThingGroupError)} holds no value.")
        };

    public void Match(Action<InternalFailureException> onInternalFailureException,
        Action<InvalidQueryException> onInvalidQueryException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<VersionConflictException> onVersionConflictException,
        Action<RawError> otherwise)
    {
        if (TryGetInternalFailureException(out var internalFailureExceptionValue)) onInternalFailureException(
            internalFailureExceptionValue);
        else if (TryGetInvalidQueryException(out var invalidQueryExceptionValue)) onInvalidQueryException(
            invalidQueryExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetVersionConflictException(out var versionConflictExceptionValue)) onVersionConflictException(
            versionConflictExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateDynamicThingGroupError)} holds no value.");
    }

    private static Task<UpdateDynamicThingGroupError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidQueryException>().As(AsInvalidQueryException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<VersionConflictException>().As(AsVersionConflictException),
            500 => response.Json<InternalFailureException>().As(AsInternalFailureException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateDynamicThingGroupError> Response { get; } = new(Create);
}
