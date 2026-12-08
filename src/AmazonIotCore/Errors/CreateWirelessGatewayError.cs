using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class CreateWirelessGatewayError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<ApiIotwirelessConflictException> _apiIotwirelessConflictExceptionValue;

    private readonly Optional<ApiIotwirelessInternalServerException> _apiIotwirelessInternalServerExceptionValue;

    private readonly Optional<ApiIotwirelessThrottlingException> _apiIotwirelessThrottlingExceptionValue;

    private readonly Optional<ApiIotwirelessValidationException> _apiIotwirelessValidationExceptionValue;

    private CreateWirelessGatewayError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<ApiIotwirelessConflictException> apiIotwirelessConflictExceptionValue,
        Optional<ApiIotwirelessInternalServerException> apiIotwirelessInternalServerExceptionValue,
        Optional<ApiIotwirelessThrottlingException> apiIotwirelessThrottlingExceptionValue,
        Optional<ApiIotwirelessValidationException> apiIotwirelessValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _apiIotwirelessConflictExceptionValue = apiIotwirelessConflictExceptionValue;
        _apiIotwirelessInternalServerExceptionValue = apiIotwirelessInternalServerExceptionValue;
        _apiIotwirelessThrottlingExceptionValue = apiIotwirelessThrottlingExceptionValue;
        _apiIotwirelessValidationExceptionValue = apiIotwirelessValidationExceptionValue;
    }

    private static CreateWirelessGatewayError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default);

    private static CreateWirelessGatewayError AsApiIotwirelessConflictException(ApiIotwirelessConflictException value) =>
        new(default, Optional<ApiIotwirelessConflictException>.Some(value), default, default, default, default);

    private static CreateWirelessGatewayError AsApiIotwirelessInternalServerException(ApiIotwirelessInternalServerException value) =>
        new(default, default, Optional<ApiIotwirelessInternalServerException>.Some(value), default, default, default);

    private static CreateWirelessGatewayError AsApiIotwirelessThrottlingException(ApiIotwirelessThrottlingException value) =>
        new(default, default, default, Optional<ApiIotwirelessThrottlingException>.Some(value), default, default);

    private static CreateWirelessGatewayError AsApiIotwirelessValidationException(ApiIotwirelessValidationException value) =>
        new(default, default, default, default, Optional<ApiIotwirelessValidationException>.Some(value), default);

    private static CreateWirelessGatewayError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetApiIotwirelessConflictException([NotNullWhen(true)] out ApiIotwirelessConflictException? value) =>
        _apiIotwirelessConflictExceptionValue.TryGetValue(out value);

    public bool TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value) =>
        _apiIotwirelessInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value) =>
        _apiIotwirelessThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value) =>
        _apiIotwirelessValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<ApiIotwirelessConflictException, TResult> onApiIotwirelessConflictException,
        Func<ApiIotwirelessInternalServerException, TResult> onApiIotwirelessInternalServerException,
        Func<ApiIotwirelessThrottlingException, TResult> onApiIotwirelessThrottlingException,
        Func<ApiIotwirelessValidationException, TResult> onApiIotwirelessValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetApiIotwirelessConflictException(
                out var apiIotwirelessConflictExceptionValue) => onApiIotwirelessConflictException(
                apiIotwirelessConflictExceptionValue),
            _ when TryGetApiIotwirelessInternalServerException(
                out var apiIotwirelessInternalServerExceptionValue) => onApiIotwirelessInternalServerException(
                apiIotwirelessInternalServerExceptionValue),
            _ when TryGetApiIotwirelessThrottlingException(
                out var apiIotwirelessThrottlingExceptionValue) => onApiIotwirelessThrottlingException(
                apiIotwirelessThrottlingExceptionValue),
            _ when TryGetApiIotwirelessValidationException(
                out var apiIotwirelessValidationExceptionValue) => onApiIotwirelessValidationException(
                apiIotwirelessValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateWirelessGatewayError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<ApiIotwirelessConflictException> onApiIotwirelessConflictException,
        Action<ApiIotwirelessInternalServerException> onApiIotwirelessInternalServerException,
        Action<ApiIotwirelessThrottlingException> onApiIotwirelessThrottlingException,
        Action<ApiIotwirelessValidationException> onApiIotwirelessValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetApiIotwirelessConflictException(
            out var apiIotwirelessConflictExceptionValue)) onApiIotwirelessConflictException(
            apiIotwirelessConflictExceptionValue);
        else if (TryGetApiIotwirelessInternalServerException(
            out var apiIotwirelessInternalServerExceptionValue)) onApiIotwirelessInternalServerException(
            apiIotwirelessInternalServerExceptionValue);
        else if (TryGetApiIotwirelessThrottlingException(
            out var apiIotwirelessThrottlingExceptionValue)) onApiIotwirelessThrottlingException(
            apiIotwirelessThrottlingExceptionValue);
        else if (TryGetApiIotwirelessValidationException(
            out var apiIotwirelessValidationExceptionValue)) onApiIotwirelessValidationException(
            apiIotwirelessValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateWirelessGatewayError)} holds no value.");
    }

    private static Task<CreateWirelessGatewayError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ApiIotwirelessValidationException>().As(AsApiIotwirelessValidationException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            409 => response.Json<ApiIotwirelessConflictException>().As(AsApiIotwirelessConflictException),
            429 => response.Json<ApiIotwirelessThrottlingException>().As(AsApiIotwirelessThrottlingException),
            500 => response.Json<ApiIotwirelessInternalServerException>().As(AsApiIotwirelessInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateWirelessGatewayError> Response { get; } = new(Create);
}
