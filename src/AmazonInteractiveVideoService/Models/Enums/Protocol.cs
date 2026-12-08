using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Enum;

namespace AmazonInteractiveVideoService.Models.Enums;

/// <summary>
/// Type of ingest protocol that the participant employs for broadcasting.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Protocol>))]
public sealed class Protocol : OpenStringEnum<Protocol>
{
    private Protocol(string value) : base(value)
    {
    }

    public static readonly Protocol Unknown = new("UNKNOWN");

    public static readonly Protocol Whip = new("WHIP");

    public static readonly Protocol Rtmp = new("RTMP");

    public static readonly Protocol Rtmps = new("RTMPS");

    public TResult Match<TResult>(Func<TResult> onUnknown,
        Func<TResult> onWhip,
        Func<TResult> onRtmp,
        Func<TResult> onRtmps,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unknown => onUnknown(),
            _ when this == Whip => onWhip(),
            _ when this == Rtmp => onRtmp(),
            _ when this == Rtmps => onRtmps(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknown, Action onWhip, Action onRtmp, Action onRtmps, Action<string> otherwise)
    {
        if (this == Unknown) onUnknown();
        else if (this == Whip) onWhip();
        else if (this == Rtmp) onRtmp();
        else if (this == Rtmps) onRtmps();
        else otherwise(Value);
    }
}
