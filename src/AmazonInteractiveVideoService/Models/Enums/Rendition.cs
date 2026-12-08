using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Enum;

namespace AmazonInteractiveVideoService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Rendition>))]
public sealed class Rendition : OpenStringEnum<Rendition>
{
    private Rendition(string value) : base(value)
    {
    }

    public static readonly Rendition Sd = new("SD");

    public static readonly Rendition Hd = new("HD");

    public static readonly Rendition FullHd = new("FULL_HD");

    public static readonly Rendition LowestResolution = new("LOWEST_RESOLUTION");

    public TResult Match<TResult>(Func<TResult> onSd,
        Func<TResult> onHd,
        Func<TResult> onFullHd,
        Func<TResult> onLowestResolution,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sd => onSd(),
            _ when this == Hd => onHd(),
            _ when this == FullHd => onFullHd(),
            _ when this == LowestResolution => onLowestResolution(),
            _ => otherwise(Value)
        };

    public void Match(Action onSd, Action onHd, Action onFullHd, Action onLowestResolution, Action<string> otherwise)
    {
        if (this == Sd) onSd();
        else if (this == Hd) onHd();
        else if (this == FullHd) onFullHd();
        else if (this == LowestResolution) onLowestResolution();
        else otherwise(Value);
    }
}
