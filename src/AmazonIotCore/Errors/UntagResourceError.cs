using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class UntagResourceError : ApiError
{
    private readonly Optional<ApiIotwirelessConflictException> _apiIotwirelessConflictExceptionValue;

    private readonly Optional<ApiIotwirelessInternalServerException> _apiIotwirelessInternalServerExceptionValue;

    private readonly Optional<ApiIotwirelessResourceNotFoundException> _apiIotwirelessResourceNotFoundExceptionValue;

    private readonly Optional<ApiIotwirelessThrottlingException> _apiIotwirelessThrottlingExceptionValue;

    private readonly Optional<ApiIotwirelessValidationException> _apiIotwirelessValidationExceptionValue;

    private UntagResourceError(Optional<ApiIotwirelessConflictException> apiIotwirelessConflictExceptionValue,
        Optional<ApiIotwirelessInternalServerException> apiIotwirelessInternalServerExceptionValue,
        Optional<ApiIotwirelessResourceNotFoundException> apiIotwirelessResourceNotFoundExceptionValue,
        Optional<ApiIotwirelessThrottlingException> apiIotwirelessThrottlingExceptionValue,
        Optional<ApiIotwirelessValidationException> apiIotwirelessValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiIotwirelessConflictExceptionValue = apiIotwirelessConflictExceptionValue;
        _apiIotwirelessInternalServerExceptionValue = apiIotwirelessInternalServerExceptionValue;
        _apiIotwirelessResourceNotFoundExceptionValue = apiIotwirelessResourceNotFoundExceptionValue;
        _apiIotwirelessThrottlingExceptionValue = apiIotwirelessThrottlingExceptionValue;
        _apiIotwirelessValidationExceptionValue = apiIotwirelessValidationExceptionValue;
    }

    private static UntagResourceError AsApiIotwirelessConflictException(ApiIotwirelessConflictException value) =>
        new(Optional<ApiIotwirelessConflictException>.Some(value), default, default, default, default, default);

    private static UntagResourceError AsApiIotwirelessInternalServerException(ApiIotwirelessInternalServerException value) =>
        new(default, Optional<ApiIotwirelessInternalServerException>.Some(value), default, default, default, default);

    private static UntagResourceError AsApiIotwirelessResourceNotFoundException(ApiIotwirelessResourceNotFoundException value) =>
        new(default, default, Optional<ApiIotwirelessResourceNotFoundException>.Some(value), default, default, default);

    private static UntagResourceError AsApiIotwirelessThrottlingException(ApiIotwirelessThrottlingException value) =>
        new(default, default, default, Optional<ApiIotwirelessThrottlingException>.Some(value), default, default);

    private static UntagResourceError AsApiIotwirelessValidationException(ApiIotwirelessValidationException value) =>
        new(default, default, default, default, Optional<ApiIotwirelessValidationException>.Some(value), default);

    private static UntagResourceError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value) =>
        _apiIotwirelessConflictExceptionValue.TryGetValue(out value);

    public bool TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value) =>
        _apiIotwirelessInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value) =>
        _apiIotwirelessResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value) =>
        _apiIotwirelessThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value) =>
        _apiIotwirelessValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiIotwirelessConflictException, TResult> onApiIotwirelessConflictException,
        Func<ApiIotwirelessInternalServerException, TResult> onApiIotwirelessInternalServerException,
        Func<ApiIotwirelessResourceNotFoundException, TResult> onApiIotwirelessResourceNotFoundException,
        Func<ApiIotwirelessThrottlingException, TResult> onApiIotwirelessThrottlingException,
        Func<ApiIotwirelessValidationException, TResult> onApiIotwirelessValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiIotwirelessConflictException(
                out var apiIotwirelessConflictExceptionValue) => onApiIotwirelessConflictException(
                apiIotwirelessConflictExceptionValue),
            _ when TryGetApiIotwirelessInternalServerException(
                out var apiIotwirelessInternalServerExceptionValue) => onApiIotwirelessInternalServerException(
                apiIotwirelessInternalServerExceptionValue),
            _ when TryGetApiIotwirelessResourceNotFoundException(
                out var apiIotwirelessResourceNotFoundExceptionValue) => onApiIotwirelessResourceNotFoundException(
                apiIotwirelessResourceNotFoundExceptionValue),
            _ when TryGetApiIotwirelessThrottlingException(
                out var apiIotwirelessThrottlingExceptionValue) => onApiIotwirelessThrottlingException(
                apiIotwirelessThrottlingExceptionValue),
            _ when TryGetApiIotwirelessValidationException(
                out var apiIotwirelessValidationExceptionValue) => onApiIotwirelessValidationException(
                apiIotwirelessValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UntagResourceError)} holds no value.")
        };

    public void Match(Action<ApiIotwirelessConflictException> onApiIotwirelessConflictException,
        Action<ApiIotwirelessInternalServerException> onApiIotwirelessInternalServerException,
        Action<ApiIotwirelessResourceNotFoundException> onApiIotwirelessResourceNotFoundException,
        Action<ApiIotwirelessThrottlingException> onApiIotwirelessThrottlingException,
        Action<ApiIotwirelessValidationException> onApiIotwirelessValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetApiIotwirelessConflictException(
            out var apiIotwirelessConflictExceptionValue)) onApiIotwirelessConflictException(
            apiIotwirelessConflictExceptionValue);
        else if (TryGetApiIotwirelessInternalServerException(
            out var apiIotwirelessInternalServerExceptionValue)) onApiIotwirelessInternalServerException(
            apiIotwirelessInternalServerExceptionValue);
        else if (TryGetApiIotwirelessResourceNotFoundException(
            out var apiIotwirelessResourceNotFoundExceptionValue)) onApiIotwirelessResourceNotFoundException(
            apiIotwirelessResourceNotFoundExceptionValue);
        else if (TryGetApiIotwirelessThrottlingException(
            out var apiIotwirelessThrottlingExceptionValue)) onApiIotwirelessThrottlingException(
            apiIotwirelessThrottlingExceptionValue);
        else if (TryGetApiIotwirelessValidationException(
            out var apiIotwirelessValidationExceptionValue)) onApiIotwirelessValidationException(
            apiIotwirelessValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UntagResourceError)} holds no value.");
    }

    private static Task<UntagResourceError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ApiIotwirelessValidationException>().As(AsApiIotwirelessValidationException),
            404 => response.Json<ApiIotwirelessResourceNotFoundException>().As(
                AsApiIotwirelessResourceNotFoundException),
            409 => response.Json<ApiIotwirelessConflictException>().As(AsApiIotwirelessConflictException),
            429 => response.Json<ApiIotwirelessThrottlingException>().As(AsApiIotwirelessThrottlingException),
            500 => response.Json<ApiIotwirelessInternalServerException>().As(AsApiIotwirelessInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UntagResourceError> Response { get; } = new(Create);
}
