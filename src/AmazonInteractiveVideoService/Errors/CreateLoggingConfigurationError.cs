using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonInteractiveVideoService.Core.ErrorResponse;
using AmazonInteractiveVideoService.Core.Models;
using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Errors;

public sealed class CreateLoggingConfigurationError : ApiError
{
    private readonly Optional<IvschatAccessDeniedException> _ivschatAccessDeniedExceptionValue;

    private readonly Optional<IvschatConflictException> _ivschatConflictExceptionValue;

    private readonly Optional<IvschatResourceNotFoundException> _ivschatResourceNotFoundExceptionValue;

    private readonly Optional<IvschatServiceQuotaExceededException> _ivschatServiceQuotaExceededExceptionValue;

    private readonly Optional<IvschatValidationException> _ivschatValidationExceptionValue;

    private CreateLoggingConfigurationError(Optional<IvschatAccessDeniedException> ivschatAccessDeniedExceptionValue,
        Optional<IvschatConflictException> ivschatConflictExceptionValue,
        Optional<IvschatResourceNotFoundException> ivschatResourceNotFoundExceptionValue,
        Optional<IvschatServiceQuotaExceededException> ivschatServiceQuotaExceededExceptionValue,
        Optional<IvschatValidationException> ivschatValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _ivschatAccessDeniedExceptionValue = ivschatAccessDeniedExceptionValue;
        _ivschatConflictExceptionValue = ivschatConflictExceptionValue;
        _ivschatResourceNotFoundExceptionValue = ivschatResourceNotFoundExceptionValue;
        _ivschatServiceQuotaExceededExceptionValue = ivschatServiceQuotaExceededExceptionValue;
        _ivschatValidationExceptionValue = ivschatValidationExceptionValue;
    }

    private static CreateLoggingConfigurationError AsIvschatAccessDeniedException(IvschatAccessDeniedException value) =>
        new(Optional<IvschatAccessDeniedException>.Some(value), default, default, default, default, default);

    private static CreateLoggingConfigurationError AsIvschatConflictException(IvschatConflictException value) =>
        new(default, Optional<IvschatConflictException>.Some(value), default, default, default, default);

    private static CreateLoggingConfigurationError AsIvschatResourceNotFoundException(IvschatResourceNotFoundException value) =>
        new(default, default, Optional<IvschatResourceNotFoundException>.Some(value), default, default, default);

    private static CreateLoggingConfigurationError AsIvschatServiceQuotaExceededException(IvschatServiceQuotaExceededException value) =>
        new(default, default, default, Optional<IvschatServiceQuotaExceededException>.Some(value), default, default);

    private static CreateLoggingConfigurationError AsIvschatValidationException(IvschatValidationException value) =>
        new(default, default, default, default, Optional<IvschatValidationException>.Some(value), default);

    private static CreateLoggingConfigurationError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetIvschatAccessDeniedException([NotNullWhen(true)] out IvschatAccessDeniedException? value) =>
        _ivschatAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetIvschatConflictException([NotNullWhen(true)] out IvschatConflictException? value) =>
        _ivschatConflictExceptionValue.TryGetValue(out value);

    public bool TryGetIvschatResourceNotFoundException([NotNullWhen(true)] out IvschatResourceNotFoundException? value) =>
        _ivschatResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetIvschatServiceQuotaExceededException([NotNullWhen(true)] out IvschatServiceQuotaExceededException? value) =>
        _ivschatServiceQuotaExceededExceptionValue.TryGetValue(out value);

    public bool TryGetIvschatValidationException([NotNullWhen(true)] out IvschatValidationException? value) =>
        _ivschatValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IvschatAccessDeniedException, TResult> onIvschatAccessDeniedException,
        Func<IvschatConflictException, TResult> onIvschatConflictException,
        Func<IvschatResourceNotFoundException, TResult> onIvschatResourceNotFoundException,
        Func<IvschatServiceQuotaExceededException, TResult> onIvschatServiceQuotaExceededException,
        Func<IvschatValidationException, TResult> onIvschatValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetIvschatAccessDeniedException(
                out var ivschatAccessDeniedExceptionValue) => onIvschatAccessDeniedException(
                ivschatAccessDeniedExceptionValue),
            _ when TryGetIvschatConflictException(out var ivschatConflictExceptionValue) => onIvschatConflictException(
                ivschatConflictExceptionValue),
            _ when TryGetIvschatResourceNotFoundException(
                out var ivschatResourceNotFoundExceptionValue) => onIvschatResourceNotFoundException(
                ivschatResourceNotFoundExceptionValue),
            _ when TryGetIvschatServiceQuotaExceededException(
                out var ivschatServiceQuotaExceededExceptionValue) => onIvschatServiceQuotaExceededException(
                ivschatServiceQuotaExceededExceptionValue),
            _ when TryGetIvschatValidationException(
                out var ivschatValidationExceptionValue) => onIvschatValidationException(
                ivschatValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateLoggingConfigurationError)} holds no value.")
        };

    public void Match(Action<IvschatAccessDeniedException> onIvschatAccessDeniedException,
        Action<IvschatConflictException> onIvschatConflictException,
        Action<IvschatResourceNotFoundException> onIvschatResourceNotFoundException,
        Action<IvschatServiceQuotaExceededException> onIvschatServiceQuotaExceededException,
        Action<IvschatValidationException> onIvschatValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetIvschatAccessDeniedException(
            out var ivschatAccessDeniedExceptionValue)) onIvschatAccessDeniedException(
            ivschatAccessDeniedExceptionValue);
        else if (TryGetIvschatConflictException(out var ivschatConflictExceptionValue)) onIvschatConflictException(
            ivschatConflictExceptionValue);
        else if (TryGetIvschatResourceNotFoundException(
            out var ivschatResourceNotFoundExceptionValue)) onIvschatResourceNotFoundException(
            ivschatResourceNotFoundExceptionValue);
        else if (TryGetIvschatServiceQuotaExceededException(
            out var ivschatServiceQuotaExceededExceptionValue)) onIvschatServiceQuotaExceededException(
            ivschatServiceQuotaExceededExceptionValue);
        else if (TryGetIvschatValidationException(
            out var ivschatValidationExceptionValue)) onIvschatValidationException(ivschatValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateLoggingConfigurationError)} holds no value.");
    }

    private static Task<CreateLoggingConfigurationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<IvschatValidationException>().As(AsIvschatValidationException),
            402 => response.Json<IvschatServiceQuotaExceededException>().As(AsIvschatServiceQuotaExceededException),
            403 => response.Json<IvschatAccessDeniedException>().As(AsIvschatAccessDeniedException),
            404 => response.Json<IvschatResourceNotFoundException>().As(AsIvschatResourceNotFoundException),
            409 => response.Json<IvschatConflictException>().As(AsIvschatConflictException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateLoggingConfigurationError> Response { get; } = new(Create);
}
