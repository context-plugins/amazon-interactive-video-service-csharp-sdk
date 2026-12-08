using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonInteractiveVideoService.Core.ErrorResponse;
using AmazonInteractiveVideoService.Core.Models;
using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Errors;

public sealed class ListLoggingConfigurationsError : ApiError
{
    private readonly Optional<IvschatAccessDeniedException> _ivschatAccessDeniedExceptionValue;

    private readonly Optional<IvschatValidationException> _ivschatValidationExceptionValue;

    private ListLoggingConfigurationsError(Optional<IvschatAccessDeniedException> ivschatAccessDeniedExceptionValue,
        Optional<IvschatValidationException> ivschatValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _ivschatAccessDeniedExceptionValue = ivschatAccessDeniedExceptionValue;
        _ivschatValidationExceptionValue = ivschatValidationExceptionValue;
    }

    private static ListLoggingConfigurationsError AsIvschatAccessDeniedException(IvschatAccessDeniedException value) =>
        new(Optional<IvschatAccessDeniedException>.Some(value), default, default);

    private static ListLoggingConfigurationsError AsIvschatValidationException(IvschatValidationException value) =>
        new(default, Optional<IvschatValidationException>.Some(value), default);

    private static ListLoggingConfigurationsError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetIvschatAccessDeniedException([NotNullWhen(true)] out IvschatAccessDeniedException? value) =>
        _ivschatAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetIvschatValidationException([NotNullWhen(true)] out IvschatValidationException? value) =>
        _ivschatValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IvschatAccessDeniedException, TResult> onIvschatAccessDeniedException,
        Func<IvschatValidationException, TResult> onIvschatValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetIvschatAccessDeniedException(
                out var ivschatAccessDeniedExceptionValue) => onIvschatAccessDeniedException(
                ivschatAccessDeniedExceptionValue),
            _ when TryGetIvschatValidationException(
                out var ivschatValidationExceptionValue) => onIvschatValidationException(
                ivschatValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListLoggingConfigurationsError)} holds no value.")
        };

    public void Match(Action<IvschatAccessDeniedException> onIvschatAccessDeniedException,
        Action<IvschatValidationException> onIvschatValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetIvschatAccessDeniedException(
            out var ivschatAccessDeniedExceptionValue)) onIvschatAccessDeniedException(
            ivschatAccessDeniedExceptionValue);
        else if (TryGetIvschatValidationException(
            out var ivschatValidationExceptionValue)) onIvschatValidationException(ivschatValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListLoggingConfigurationsError)} holds no value.");
    }

    private static Task<ListLoggingConfigurationsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<IvschatValidationException>().As(AsIvschatValidationException),
            403 => response.Json<IvschatAccessDeniedException>().As(AsIvschatAccessDeniedException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListLoggingConfigurationsError> Response { get; } = new(Create);
}
