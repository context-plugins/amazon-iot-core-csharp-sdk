using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class StartSuiteRunError : ApiError
{
    private readonly Optional<ApiIotdeviceadvisorConflictException> _apiIotdeviceadvisorConflictExceptionValue;

    private readonly Optional<ApiIotdeviceadvisorInternalServerException> _apiIotdeviceadvisorInternalServerExceptionValue;

    private StartSuiteRunError(Optional<ApiIotdeviceadvisorConflictException> apiIotdeviceadvisorConflictExceptionValue,
        Optional<ApiIotdeviceadvisorInternalServerException> apiIotdeviceadvisorInternalServerExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiIotdeviceadvisorConflictExceptionValue = apiIotdeviceadvisorConflictExceptionValue;
        _apiIotdeviceadvisorInternalServerExceptionValue = apiIotdeviceadvisorInternalServerExceptionValue;
    }

    private static StartSuiteRunError AsApiIotdeviceadvisorConflictException(ApiIotdeviceadvisorConflictException value) =>
        new(Optional<ApiIotdeviceadvisorConflictException>.Some(value), default, default);

    private static StartSuiteRunError AsApiIotdeviceadvisorInternalServerException(ApiIotdeviceadvisorInternalServerException value) =>
        new(default, Optional<ApiIotdeviceadvisorInternalServerException>.Some(value), default);

    private static StartSuiteRunError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetApiIotdeviceadvisorConflictException([NotNullWhen(true)] out ApiIotdeviceadvisorConflictException? value) =>
        _apiIotdeviceadvisorConflictExceptionValue.TryGetValue(out value);

    public bool TryGetApiIotdeviceadvisorInternalServerException([NotNullWhen(true)] out ApiIotdeviceadvisorInternalServerException? value) =>
        _apiIotdeviceadvisorInternalServerExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiIotdeviceadvisorConflictException, TResult> onApiIotdeviceadvisorConflictException,
        Func<ApiIotdeviceadvisorInternalServerException, TResult> onApiIotdeviceadvisorInternalServerException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiIotdeviceadvisorConflictException(
                out var apiIotdeviceadvisorConflictExceptionValue) => onApiIotdeviceadvisorConflictException(
                apiIotdeviceadvisorConflictExceptionValue),
            _ when TryGetApiIotdeviceadvisorInternalServerException(
                out var apiIotdeviceadvisorInternalServerExceptionValue) => onApiIotdeviceadvisorInternalServerException(
                apiIotdeviceadvisorInternalServerExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(StartSuiteRunError)} holds no value.")
        };

    public void Match(Action<ApiIotdeviceadvisorConflictException> onApiIotdeviceadvisorConflictException,
        Action<ApiIotdeviceadvisorInternalServerException> onApiIotdeviceadvisorInternalServerException,
        Action<RawError> otherwise)
    {
        if (TryGetApiIotdeviceadvisorConflictException(
            out var apiIotdeviceadvisorConflictExceptionValue)) onApiIotdeviceadvisorConflictException(
            apiIotdeviceadvisorConflictExceptionValue);
        else if (TryGetApiIotdeviceadvisorInternalServerException(
            out var apiIotdeviceadvisorInternalServerExceptionValue)) onApiIotdeviceadvisorInternalServerException(
            apiIotdeviceadvisorInternalServerExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(StartSuiteRunError)} holds no value.");
    }

    private static Task<StartSuiteRunError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ApiIotdeviceadvisorConflictException>().As(AsApiIotdeviceadvisorConflictException),
            500 => response.Json<ApiIotdeviceadvisorInternalServerException>().As(
                AsApiIotdeviceadvisorInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<StartSuiteRunError> Response { get; } = new(Create);
}
