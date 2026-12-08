using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Enum;

namespace AmazonInteractiveVideoService.Models.Enums;

/// <summary>
/// Thumbnail recording mode. Default: DISABLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RecordingMode>))]
public sealed class RecordingMode : OpenStringEnum<RecordingMode>
{
    private RecordingMode(string value) : base(value)
    {
    }

    public static readonly RecordingMode Interval = new("INTERVAL");

    public static readonly RecordingMode Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onInterval,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Interval => onInterval(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onInterval, Action onDisabled, Action<string> otherwise)
    {
        if (this == Interval) onInterval();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
