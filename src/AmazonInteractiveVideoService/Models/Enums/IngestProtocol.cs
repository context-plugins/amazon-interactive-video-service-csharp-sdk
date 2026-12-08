using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Enum;

namespace AmazonInteractiveVideoService.Models.Enums;

/// <summary>
/// Type of ingest protocol that the user employs for broadcasting.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IngestProtocol>))]
public sealed class IngestProtocol : OpenStringEnum<IngestProtocol>
{
    private IngestProtocol(string value) : base(value)
    {
    }

    public static readonly IngestProtocol Rtmp = new("RTMP");

    public static readonly IngestProtocol Rtmps = new("RTMPS");

    public TResult Match<TResult>(Func<TResult> onRtmp, Func<TResult> onRtmps, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rtmp => onRtmp(),
            _ when this == Rtmps => onRtmps(),
            _ => otherwise(Value)
        };

    public void Match(Action onRtmp, Action onRtmps, Action<string> otherwise)
    {
        if (this == Rtmp) onRtmp();
        else if (this == Rtmps) onRtmps();
        else otherwise(Value);
    }
}
