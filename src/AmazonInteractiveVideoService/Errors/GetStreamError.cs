using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonInteractiveVideoService.Core.ErrorResponse;
using AmazonInteractiveVideoService.Core.Models;
using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Errors;

public sealed class GetStreamError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<ChannelNotBroadcasting> _channelNotBroadcastingValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private GetStreamError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<ChannelNotBroadcasting> channelNotBroadcastingValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _channelNotBroadcastingValue = channelNotBroadcastingValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static GetStreamError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default);

    private static GetStreamError AsChannelNotBroadcasting(ChannelNotBroadcasting value) =>
        new(default, Optional<ChannelNotBroadcasting>.Some(value), default, default);

    private static GetStreamError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, default, Optional<ValidationExceptionModel>.Some(value), default);

    private static GetStreamError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetChannelNotBroadcasting([NotNullWhen(true)] out ChannelNotBroadcasting? value) =>
        _channelNotBroadcastingValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<ChannelNotBroadcasting, TResult> onChannelNotBroadcasting,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetChannelNotBroadcasting(out var channelNotBroadcastingValue) => onChannelNotBroadcasting(
                channelNotBroadcastingValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetStreamError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<ChannelNotBroadcasting> onChannelNotBroadcasting,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetChannelNotBroadcasting(out var channelNotBroadcastingValue)) onChannelNotBroadcasting(
            channelNotBroadcastingValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetStreamError)} holds no value.");
    }

    private static Task<GetStreamError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ChannelNotBroadcasting>().As(AsChannelNotBroadcasting),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetStreamError> Response { get; } = new(Create);
}
