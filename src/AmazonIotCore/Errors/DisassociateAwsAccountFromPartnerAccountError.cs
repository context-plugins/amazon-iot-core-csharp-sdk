using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotCore.Core.ErrorResponse;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models;

namespace AmazonIotCore.Errors;

public sealed class DisassociateAwsAccountFromPartnerAccountError : ApiError
{
    private readonly Optional<ApiIotwirelessInternalServerException> _apiIotwirelessInternalServerExceptionValue;

    private readonly Optional<ApiIotwirelessResourceNotFoundException> _apiIotwirelessResourceNotFoundExceptionValue;

    private readonly Optional<ApiIotwirelessThrottlingException> _apiIotwirelessThrottlingExceptionValue;

    private readonly Optional<ApiIotwirelessValidationException> _apiIotwirelessValidationExceptionValue;

    private DisassociateAwsAccountFromPartnerAccountError(Optional<ApiIotwirelessInternalServerException> apiIotwirelessInternalServerExceptionValue,
        Optional<ApiIotwirelessResourceNotFoundException> apiIotwirelessResourceNotFoundExceptionValue,
        Optional<ApiIotwirelessThrottlingException> apiIotwirelessThrottlingExceptionValue,
        Optional<ApiIotwirelessValidationException> apiIotwirelessValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiIotwirelessInternalServerExceptionValue = apiIotwirelessInternalServerExceptionValue;
        _apiIotwirelessResourceNotFoundExceptionValue = apiIotwirelessResourceNotFoundExceptionValue;
        _apiIotwirelessThrottlingExceptionValue = apiIotwirelessThrottlingExceptionValue;
        _apiIotwirelessValidationExceptionValue = apiIotwirelessValidationExceptionValue;
    }

    private static DisassociateAwsAccountFromPartnerAccountError AsApiIotwirelessInternalServerException(ApiIotwirelessInternalServerException value) =>
        new(Optional<ApiIotwirelessInternalServerException>.Some(value), default, default, default, default);

    private static DisassociateAwsAccountFromPartnerAccountError AsApiIotwirelessResourceNotFoundException(ApiIotwirelessResourceNotFoundException value) =>
        new(default, Optional<ApiIotwirelessResourceNotFoundException>.Some(value), default, default, default);

    private static DisassociateAwsAccountFromPartnerAccountError AsApiIotwirelessThrottlingException(ApiIotwirelessThrottlingException value) =>
        new(default, default, Optional<ApiIotwirelessThrottlingException>.Some(value), default, default);

    private static DisassociateAwsAccountFromPartnerAccountError AsApiIotwirelessValidationException(ApiIotwirelessValidationException value) =>
        new(default, default, default, Optional<ApiIotwirelessValidationException>.Some(value), default);

    private static DisassociateAwsAccountFromPartnerAccountError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetApiIotwirelessInternalServerException([NotNullWhen(true)] out ApiIotwirelessInternalServerException? value) =>
        _apiIotwirelessInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetApiIotwirelessResourceNotFoundException([NotNullWhen(true)] out ApiIotwirelessResourceNotFoundException? value) =>
        _apiIotwirelessResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetApiIotwirelessThrottlingException([NotNullWhen(true)] out ApiIotwirelessThrottlingException? value) =>
        _apiIotwirelessThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetApiIotwirelessValidationException([NotNullWhen(true)] out ApiIotwirelessValidationException? value) =>
        _apiIotwirelessValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiIotwirelessInternalServerException, TResult> onApiIotwirelessInternalServerException,
        Func<ApiIotwirelessResourceNotFoundException, TResult> onApiIotwirelessResourceNotFoundException,
        Func<ApiIotwirelessThrottlingException, TResult> onApiIotwirelessThrottlingException,
        Func<ApiIotwirelessValidationException, TResult> onApiIotwirelessValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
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
            _ => throw new InvalidOperationException(
                $"{nameof(DisassociateAwsAccountFromPartnerAccountError)} holds no value.")
        };

    public void Match(Action<ApiIotwirelessInternalServerException> onApiIotwirelessInternalServerException,
        Action<ApiIotwirelessResourceNotFoundException> onApiIotwirelessResourceNotFoundException,
        Action<ApiIotwirelessThrottlingException> onApiIotwirelessThrottlingException,
        Action<ApiIotwirelessValidationException> onApiIotwirelessValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetApiIotwirelessInternalServerException(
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
        else throw new InvalidOperationException(
            $"{nameof(DisassociateAwsAccountFromPartnerAccountError)} holds no value.");
    }

    private static Task<DisassociateAwsAccountFromPartnerAccountError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ApiIotwirelessValidationException>().As(AsApiIotwirelessValidationException),
            404 => response.Json<ApiIotwirelessResourceNotFoundException>().As(
                AsApiIotwirelessResourceNotFoundException),
            429 => response.Json<ApiIotwirelessThrottlingException>().As(AsApiIotwirelessThrottlingException),
            500 => response.Json<ApiIotwirelessInternalServerException>().As(AsApiIotwirelessInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DisassociateAwsAccountFromPartnerAccountError> Response { get; } = new(Create);
}
