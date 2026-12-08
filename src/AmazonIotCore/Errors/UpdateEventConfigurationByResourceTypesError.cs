using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class UpdateEventConfigurationByResourceTypesError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<ApiIotwirelessInternalServerException> _apiIotwirelessInternalServerExceptionValue;

    private readonly Optional<ApiIotwirelessThrottlingException> _apiIotwirelessThrottlingExceptionValue;

    private readonly Optional<ApiIotwirelessValidationException> _apiIotwirelessValidationExceptionValue;

    private UpdateEventConfigurationByResourceTypesError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<ApiIotwirelessInternalServerException> apiIotwirelessInternalServerExceptionValue,
        Optional<ApiIotwirelessThrottlingException> apiIotwirelessThrottlingExceptionValue,
        Optional<ApiIotwirelessValidationException> apiIotwirelessValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _apiIotwirelessInternalServerExceptionValue = apiIotwirelessInternalServerExceptionValue;
        _apiIotwirelessThrottlingExceptionValue = apiIotwirelessThrottlingExceptionValue;
        _apiIotwirelessValidationExceptionValue = apiIotwirelessValidationExceptionValue;
    }

    private static UpdateEventConfigurationByResourceTypesError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default);

    private static UpdateEventConfigurationByResourceTypesError AsApiIotwirelessInternalServerException(ApiIotwirelessInternalServerException value) =>
        new(default, Optional<ApiIotwirelessInternalServerException>.Some(value), default, default, default);

    private static UpdateEventConfigurationByResourceTypesError AsApiIotwirelessThrottlingException(ApiIotwirelessThrottlingException value) =>
        new(default, default, Optional<ApiIotwirelessThrottlingException>.Some(value), default, default);

    private static UpdateEventConfigurationByResourceTypesError AsApiIotwirelessValidationException(ApiIotwirelessValidationException value) =>
        new(default, default, default, Optional<ApiIotwirelessValidationException>.Some(value), default);

    private static UpdateEventConfigurationByResourceTypesError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value) =>
        _apiIotwirelessInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value) =>
        _apiIotwirelessThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value) =>
        _apiIotwirelessValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<ApiIotwirelessInternalServerException, TResult> onApiIotwirelessInternalServerException,
        Func<ApiIotwirelessThrottlingException, TResult> onApiIotwirelessThrottlingException,
        Func<ApiIotwirelessValidationException, TResult> onApiIotwirelessValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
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
            _ => throw new InvalidOperationException(
                $"{nameof(UpdateEventConfigurationByResourceTypesError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<ApiIotwirelessInternalServerException> onApiIotwirelessInternalServerException,
        Action<ApiIotwirelessThrottlingException> onApiIotwirelessThrottlingException,
        Action<ApiIotwirelessValidationException> onApiIotwirelessValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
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
        else throw new InvalidOperationException(
            $"{nameof(UpdateEventConfigurationByResourceTypesError)} holds no value.");
    }

    private static Task<UpdateEventConfigurationByResourceTypesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ApiIotwirelessValidationException>().As(AsApiIotwirelessValidationException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            429 => response.Json<ApiIotwirelessThrottlingException>().As(AsApiIotwirelessThrottlingException),
            500 => response.Json<ApiIotwirelessInternalServerException>().As(AsApiIotwirelessInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateEventConfigurationByResourceTypesError> Response { get; } = new(Create);
}
