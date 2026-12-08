using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class DeleteDynamicThingGroupError : ApiError
{
    private readonly Optional<InternalFailureException> _internalFailureExceptionValue;

    private readonly Optional<InvalidRequestException> _invalidRequestExceptionValue;

    private readonly Optional<VersionConflictException> _versionConflictExceptionValue;

    private DeleteDynamicThingGroupError(Optional<InternalFailureException> internalFailureExceptionValue,
        Optional<InvalidRequestException> invalidRequestExceptionValue,
        Optional<VersionConflictException> versionConflictExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _internalFailureExceptionValue = internalFailureExceptionValue;
        _invalidRequestExceptionValue = invalidRequestExceptionValue;
        _versionConflictExceptionValue = versionConflictExceptionValue;
    }

    private static DeleteDynamicThingGroupError AsInternalFailureException(InternalFailureException value) =>
        new(Optional<InternalFailureException>.Some(value), default, default, default);

    private static DeleteDynamicThingGroupError AsInvalidRequestException(InvalidRequestException value) =>
        new(default, Optional<InvalidRequestException>.Some(value), default, default);

    private static DeleteDynamicThingGroupError AsVersionConflictException(VersionConflictException value) =>
        new(default, default, Optional<VersionConflictException>.Some(value), default);

    private static DeleteDynamicThingGroupError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value) =>
        _internalFailureExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value) =>
        _invalidRequestExceptionValue.TryGetValue(out value);

    public bool TryGetVersionConflictException([NotNullWhen(true)] out VersionConflictException? value) =>
        _versionConflictExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InternalFailureException, TResult> onInternalFailureException,
        Func<InvalidRequestException, TResult> onInvalidRequestException,
        Func<VersionConflictException, TResult> onVersionConflictException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInternalFailureException(out var internalFailureExceptionValue) => onInternalFailureException(
                internalFailureExceptionValue),
            _ when TryGetInvalidRequestException(out var invalidRequestExceptionValue) => onInvalidRequestException(
                invalidRequestExceptionValue),
            _ when TryGetVersionConflictException(out var versionConflictExceptionValue) => onVersionConflictException(
                versionConflictExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteDynamicThingGroupError)} holds no value.")
        };

    public void Match(Action<InternalFailureException> onInternalFailureException,
        Action<InvalidRequestException> onInvalidRequestException,
        Action<VersionConflictException> onVersionConflictException,
        Action<RawError> otherwise)
    {
        if (TryGetInternalFailureException(out var internalFailureExceptionValue)) onInternalFailureException(
            internalFailureExceptionValue);
        else if (TryGetInvalidRequestException(out var invalidRequestExceptionValue)) onInvalidRequestException(
            invalidRequestExceptionValue);
        else if (TryGetVersionConflictException(out var versionConflictExceptionValue)) onVersionConflictException(
            versionConflictExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteDynamicThingGroupError)} holds no value.");
    }

    private static Task<DeleteDynamicThingGroupError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidRequestException>().As(AsInvalidRequestException),
            409 => response.Json<VersionConflictException>().As(AsVersionConflictException),
            500 => response.Json<InternalFailureException>().As(AsInternalFailureException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteDynamicThingGroupError> Response { get; } = new(Create);
}
