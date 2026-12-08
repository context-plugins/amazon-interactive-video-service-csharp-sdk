using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonInteractiveVideoService.Core.ErrorResponse;
using AmazonInteractiveVideoService.Core.Models;
using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Errors;

public sealed class DisconnectUserError : ApiError
{
    private readonly Optional<IvschatAccessDeniedException> _ivschatAccessDeniedExceptionValue;

    private readonly Optional<IvschatResourceNotFoundException> _ivschatResourceNotFoundExceptionValue;

    private readonly Optional<IvschatThrottlingException> _ivschatThrottlingExceptionValue;

    private readonly Optional<IvschatValidationException> _ivschatValidationExceptionValue;

    private DisconnectUserError(Optional<IvschatAccessDeniedException> ivschatAccessDeniedExceptionValue,
        Optional<IvschatResourceNotFoundException> ivschatResourceNotFoundExceptionValue,
        Optional<IvschatThrottlingException> ivschatThrottlingExceptionValue,
        Optional<IvschatValidationException> ivschatValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _ivschatAccessDeniedExceptionValue = ivschatAccessDeniedExceptionValue;
        _ivschatResourceNotFoundExceptionValue = ivschatResourceNotFoundExceptionValue;
        _ivschatThrottlingExceptionValue = ivschatThrottlingExceptionValue;
        _ivschatValidationExceptionValue = ivschatValidationExceptionValue;
    }

    private static DisconnectUserError AsIvschatAccessDeniedException(IvschatAccessDeniedException value) =>
        new(Optional<IvschatAccessDeniedException>.Some(value), default, default, default, default);

    private static DisconnectUserError AsIvschatResourceNotFoundException(IvschatResourceNotFoundException value) =>
        new(default, Optional<IvschatResourceNotFoundException>.Some(value), default, default, default);

    private static DisconnectUserError AsIvschatThrottlingException(IvschatThrottlingException value) =>
        new(default, default, Optional<IvschatThrottlingException>.Some(value), default, default);

    private static DisconnectUserError AsIvschatValidationException(IvschatValidationException value) =>
        new(default, default, default, Optional<IvschatValidationException>.Some(value), default);

    private static DisconnectUserError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetIvschatAccessDeniedException([NotNullWhen(true)] out IvschatAccessDeniedException? value) =>
        _ivschatAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetIvschatResourceNotFoundException([NotNullWhen(true)] out IvschatResourceNotFoundException? value) =>
        _ivschatResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetIvschatThrottlingException([NotNullWhen(true)] out IvschatThrottlingException? value) =>
        _ivschatThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetIvschatValidationException([NotNullWhen(true)] out IvschatValidationException? value) =>
        _ivschatValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IvschatAccessDeniedException, TResult> onIvschatAccessDeniedException,
        Func<IvschatResourceNotFoundException, TResult> onIvschatResourceNotFoundException,
        Func<IvschatThrottlingException, TResult> onIvschatThrottlingException,
        Func<IvschatValidationException, TResult> onIvschatValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetIvschatAccessDeniedException(
                out var ivschatAccessDeniedExceptionValue) => onIvschatAccessDeniedException(
                ivschatAccessDeniedExceptionValue),
            _ when TryGetIvschatResourceNotFoundException(
                out var ivschatResourceNotFoundExceptionValue) => onIvschatResourceNotFoundException(
                ivschatResourceNotFoundExceptionValue),
            _ when TryGetIvschatThrottlingException(
                out var ivschatThrottlingExceptionValue) => onIvschatThrottlingException(
                ivschatThrottlingExceptionValue),
            _ when TryGetIvschatValidationException(
                out var ivschatValidationExceptionValue) => onIvschatValidationException(
                ivschatValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DisconnectUserError)} holds no value.")
        };

    public void Match(Action<IvschatAccessDeniedException> onIvschatAccessDeniedException,
        Action<IvschatResourceNotFoundException> onIvschatResourceNotFoundException,
        Action<IvschatThrottlingException> onIvschatThrottlingException,
        Action<IvschatValidationException> onIvschatValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetIvschatAccessDeniedException(
            out var ivschatAccessDeniedExceptionValue)) onIvschatAccessDeniedException(
            ivschatAccessDeniedExceptionValue);
        else if (TryGetIvschatResourceNotFoundException(
            out var ivschatResourceNotFoundExceptionValue)) onIvschatResourceNotFoundException(
            ivschatResourceNotFoundExceptionValue);
        else if (TryGetIvschatThrottlingException(
            out var ivschatThrottlingExceptionValue)) onIvschatThrottlingException(ivschatThrottlingExceptionValue);
        else if (TryGetIvschatValidationException(
            out var ivschatValidationExceptionValue)) onIvschatValidationException(ivschatValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DisconnectUserError)} holds no value.");
    }

    private static Task<DisconnectUserError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<IvschatValidationException>().As(AsIvschatValidationException),
            403 => response.Json<IvschatAccessDeniedException>().As(AsIvschatAccessDeniedException),
            404 => response.Json<IvschatResourceNotFoundException>().As(AsIvschatResourceNotFoundException),
            429 => response.Json<IvschatThrottlingException>().As(AsIvschatThrottlingException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DisconnectUserError> Response { get; } = new(Create);
}
