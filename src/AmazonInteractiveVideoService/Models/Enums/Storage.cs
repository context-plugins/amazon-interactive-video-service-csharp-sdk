using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Enum;

namespace AmazonInteractiveVideoService.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Storage>))]
public sealed class Storage : OpenStringEnum<Storage>
{
    private Storage(string value) : base(value)
    {
    }

    public static readonly Storage Sequential = new("SEQUENTIAL");

    public static readonly Storage Latest = new("LATEST");

    public TResult Match<TResult>(Func<TResult> onSequential,
        Func<TResult> onLatest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sequential => onSequential(),
            _ when this == Latest => onLatest(),
            _ => otherwise(Value)
        };

    public void Match(Action onSequential, Action onLatest, Action<string> otherwise)
    {
        if (this == Sequential) onSequential();
        else if (this == Latest) onLatest();
        else otherwise(Value);
    }
}
