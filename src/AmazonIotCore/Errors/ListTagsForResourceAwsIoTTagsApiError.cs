using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class ListTagsForResourceAwsIoTTagsApiError : ApiError
{
    private readonly Optional<ApiIotdeviceadvisorInternalServerException> _apiIotdeviceadvisorInternalServerExceptionValue;

    private readonly Optional<ApiIotdeviceadvisorResourceNotFoundException> _apiIotdeviceadvisorResourceNotFoundExceptionValue;

    private readonly Optional<ApiIotdeviceadvisorValidationException> _apiIotdeviceadvisorValidationExceptionValue;

    private ListTagsForResourceAwsIoTTagsApiError(Optional<ApiIotdeviceadvisorInternalServerException> apiIotdeviceadvisorInternalServerExceptionValue,
        Optional<ApiIotdeviceadvisorResourceNotFoundException> apiIotdeviceadvisorResourceNotFoundExceptionValue,
        Optional<ApiIotdeviceadvisorValidationException> apiIotdeviceadvisorValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiIotdeviceadvisorInternalServerExceptionValue = apiIotdeviceadvisorInternalServerExceptionValue;
        _apiIotdeviceadvisorResourceNotFoundExceptionValue = apiIotdeviceadvisorResourceNotFoundExceptionValue;
        _apiIotdeviceadvisorValidationExceptionValue = apiIotdeviceadvisorValidationExceptionValue;
    }

    private static ListTagsForResourceAwsIoTTagsApiError AsApiIotdeviceadvisorInternalServerException(ApiIotdeviceadvisorInternalServerException value) =>
        new(Optional<ApiIotdeviceadvisorInternalServerException>.Some(value), default, default, default);

    private static ListTagsForResourceAwsIoTTagsApiError AsApiIotdeviceadvisorResourceNotFoundException(ApiIotdeviceadvisorResourceNotFoundException value) =>
        new(default, Optional<ApiIotdeviceadvisorResourceNotFoundException>.Some(value), default, default);

    private static ListTagsForResourceAwsIoTTagsApiError AsApiIotdeviceadvisorValidationException(ApiIotdeviceadvisorValidationException value) =>
        new(default, default, Optional<ApiIotdeviceadvisorValidationException>.Some(value), default);

    private static ListTagsForResourceAwsIoTTagsApiError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetApiIotdeviceadvisorInternalServerException([NotNullWhen(true)] out ApiIotdeviceadvisorInternalServerException? value) =>
        _apiIotdeviceadvisorInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetApiIotdeviceadvisorResourceNotFoundException([NotNullWhen(true)] out ApiIotdeviceadvisorResourceNotFoundException? value) =>
        _apiIotdeviceadvisorResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetApiIotdeviceadvisorValidationException([NotNullWhen(true)] out ApiIotdeviceadvisorValidationException? value) =>
        _apiIotdeviceadvisorValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiIotdeviceadvisorInternalServerException, TResult> onApiIotdeviceadvisorInternalServerException,
        Func<ApiIotdeviceadvisorResourceNotFoundException, TResult> onApiIotdeviceadvisorResourceNotFoundException,
        Func<ApiIotdeviceadvisorValidationException, TResult> onApiIotdeviceadvisorValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiIotdeviceadvisorInternalServerException(
                out var apiIotdeviceadvisorInternalServerExceptionValue) => onApiIotdeviceadvisorInternalServerException(
                apiIotdeviceadvisorInternalServerExceptionValue),
            _ when TryGetApiIotdeviceadvisorResourceNotFoundException(
                out var apiIotdeviceadvisorResourceNotFoundExceptionValue) => onApiIotdeviceadvisorResourceNotFoundException(
                apiIotdeviceadvisorResourceNotFoundExceptionValue),
            _ when TryGetApiIotdeviceadvisorValidationException(
                out var apiIotdeviceadvisorValidationExceptionValue) => onApiIotdeviceadvisorValidationException(
                apiIotdeviceadvisorValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListTagsForResourceAwsIoTTagsApiError)} holds no value.")
        };

    public void Match(Action<ApiIotdeviceadvisorInternalServerException> onApiIotdeviceadvisorInternalServerException,
        Action<ApiIotdeviceadvisorResourceNotFoundException> onApiIotdeviceadvisorResourceNotFoundException,
        Action<ApiIotdeviceadvisorValidationException> onApiIotdeviceadvisorValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetApiIotdeviceadvisorInternalServerException(
            out var apiIotdeviceadvisorInternalServerExceptionValue)) onApiIotdeviceadvisorInternalServerException(
            apiIotdeviceadvisorInternalServerExceptionValue);
        else if (TryGetApiIotdeviceadvisorResourceNotFoundException(
            out var apiIotdeviceadvisorResourceNotFoundExceptionValue)) onApiIotdeviceadvisorResourceNotFoundException(
            apiIotdeviceadvisorResourceNotFoundExceptionValue);
        else if (TryGetApiIotdeviceadvisorValidationException(
            out var apiIotdeviceadvisorValidationExceptionValue)) onApiIotdeviceadvisorValidationException(
            apiIotdeviceadvisorValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListTagsForResourceAwsIoTTagsApiError)} holds no value.");
    }

    private static Task<ListTagsForResourceAwsIoTTagsApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ApiIotdeviceadvisorValidationException>().As(AsApiIotdeviceadvisorValidationException),
            404 => response.Json<ApiIotdeviceadvisorResourceNotFoundException>().As(
                AsApiIotdeviceadvisorResourceNotFoundException),
            500 => response.Json<ApiIotdeviceadvisorInternalServerException>().As(
                AsApiIotdeviceadvisorInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListTagsForResourceAwsIoTTagsApiError> Response { get; } = new(Create);
}
