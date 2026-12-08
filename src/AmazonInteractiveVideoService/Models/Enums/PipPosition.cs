using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Enum;

namespace AmazonInteractiveVideoService.Models.Enums;

/// <summary>
/// Determines the corner position of the PiP window. Default: BOTTOM_RIGHT.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PipPosition>))]
public sealed class PipPosition : OpenStringEnum<PipPosition>
{
    private PipPosition(string value) : base(value)
    {
    }

    public static readonly PipPosition TopLeft = new("TOP_LEFT");

    public static readonly PipPosition TopRight = new("TOP_RIGHT");

    public static readonly PipPosition BottomLeft = new("BOTTOM_LEFT");

    public static readonly PipPosition BottomRight = new("BOTTOM_RIGHT");

    public TResult Match<TResult>(Func<TResult> onTopLeft,
        Func<TResult> onTopRight,
        Func<TResult> onBottomLeft,
        Func<TResult> onBottomRight,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TopLeft => onTopLeft(),
            _ when this == TopRight => onTopRight(),
            _ when this == BottomLeft => onBottomLeft(),
            _ when this == BottomRight => onBottomRight(),
            _ => otherwise(Value)
        };

    public void Match(Action onTopLeft,
        Action onTopRight,
        Action onBottomLeft,
        Action onBottomRight,
        Action<string> otherwise)
    {
        if (this == TopLeft) onTopLeft();
        else if (this == TopRight) onTopRight();
        else if (this == BottomLeft) onBottomLeft();
        else if (this == BottomRight) onBottomRight();
        else otherwise(Value);
    }
}
