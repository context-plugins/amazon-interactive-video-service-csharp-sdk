using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Enum;

namespace AmazonInteractiveVideoService.Models.Enums;

/// <summary>
/// Maximum resolution for multitrack input. Required if enabled is true.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MaximumResolution>))]
public sealed class MaximumResolution : OpenStringEnum<MaximumResolution>
{
    private MaximumResolution(string value) : base(value)
    {
    }

    public static readonly MaximumResolution Sd = new("SD");

    public static readonly MaximumResolution Hd = new("HD");

    public static readonly MaximumResolution FullHd = new("FULL_HD");

    public TResult Match<TResult>(Func<TResult> onSd,
        Func<TResult> onHd,
        Func<TResult> onFullHd,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sd => onSd(),
            _ when this == Hd => onHd(),
            _ when this == FullHd => onFullHd(),
            _ => otherwise(Value)
        };

    public void Match(Action onSd, Action onHd, Action onFullHd, Action<string> otherwise)
    {
        if (this == Sd) onSd();
        else if (this == Hd) onHd();
        else if (this == FullHd) onFullHd();
        else otherwise(Value);
    }
}
