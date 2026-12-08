using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class DeleteSuiteDefinitionError : ApiError
{
    private readonly Optional<ApiIotdeviceadvisorInternalServerException> _apiIotdeviceadvisorInternalServerExceptionValue;

    private readonly Optional<ApiIotdeviceadvisorValidationException> _apiIotdeviceadvisorValidationExceptionValue;

    private DeleteSuiteDefinitionError(Optional<ApiIotdeviceadvisorInternalServerException> apiIotdeviceadvisorInternalServerExceptionValue,
        Optional<ApiIotdeviceadvisorValidationException> apiIotdeviceadvisorValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiIotdeviceadvisorInternalServerExceptionValue = apiIotdeviceadvisorInternalServerExceptionValue;
        _apiIotdeviceadvisorValidationExceptionValue = apiIotdeviceadvisorValidationExceptionValue;
    }

    private static DeleteSuiteDefinitionError AsApiIotdeviceadvisorInternalServerException(ApiIotdeviceadvisorInternalServerException value) =>
        new(Optional<ApiIotdeviceadvisorInternalServerException>.Some(value), default, default);

    private static DeleteSuiteDefinitionError AsApiIotdeviceadvisorValidationException(ApiIotdeviceadvisorValidationException value) =>
        new(default, Optional<ApiIotdeviceadvisorValidationException>.Some(value), default);

    private static DeleteSuiteDefinitionError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetApiIotdeviceadvisorInternalServerException([NotNullWhen(true)] out ApiIotdeviceadvisorInternalServerException? value) =>
        _apiIotdeviceadvisorInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetApiIotdeviceadvisorValidationException([NotNullWhen(true)] out ApiIotdeviceadvisorValidationException? value) =>
        _apiIotdeviceadvisorValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiIotdeviceadvisorInternalServerException, TResult> onApiIotdeviceadvisorInternalServerException,
        Func<ApiIotdeviceadvisorValidationException, TResult> onApiIotdeviceadvisorValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiIotdeviceadvisorInternalServerException(
                out var apiIotdeviceadvisorInternalServerExceptionValue) => onApiIotdeviceadvisorInternalServerException(
                apiIotdeviceadvisorInternalServerExceptionValue),
            _ when TryGetApiIotdeviceadvisorValidationException(
                out var apiIotdeviceadvisorValidationExceptionValue) => onApiIotdeviceadvisorValidationException(
                apiIotdeviceadvisorValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteSuiteDefinitionError)} holds no value.")
        };

    public void Match(Action<ApiIotdeviceadvisorInternalServerException> onApiIotdeviceadvisorInternalServerException,
        Action<ApiIotdeviceadvisorValidationException> onApiIotdeviceadvisorValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetApiIotdeviceadvisorInternalServerException(
            out var apiIotdeviceadvisorInternalServerExceptionValue)) onApiIotdeviceadvisorInternalServerException(
            apiIotdeviceadvisorInternalServerExceptionValue);
        else if (TryGetApiIotdeviceadvisorValidationException(
            out var apiIotdeviceadvisorValidationExceptionValue)) onApiIotdeviceadvisorValidationException(
            apiIotdeviceadvisorValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteSuiteDefinitionError)} holds no value.");
    }

    private static Task<DeleteSuiteDefinitionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ApiIotdeviceadvisorValidationException>().As(AsApiIotdeviceadvisorValidationException),
            500 => response.Json<ApiIotdeviceadvisorInternalServerException>().As(
                AsApiIotdeviceadvisorInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteSuiteDefinitionError> Response { get; } = new(Create);
}
