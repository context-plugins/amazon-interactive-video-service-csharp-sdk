using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Enum;

namespace AmazonInteractiveVideoService.Models.Enums;

/// <summary>
/// Indicates whether multitrack input is allowed or required. Required if enabled is true.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Policy>))]
public sealed class Policy : OpenStringEnum<Policy>
{
    private Policy(string value) : base(value)
    {
    }

    public static readonly Policy Allow = new("ALLOW");

    public static readonly Policy Require = new("REQUIRE");

    public TResult Match<TResult>(Func<TResult> onAllow, Func<TResult> onRequire, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Allow => onAllow(),
            _ when this == Require => onRequire(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllow, Action onRequire, Action<string> otherwise)
    {
        if (this == Allow) onAllow();
        else if (this == Require) onRequire();
        else otherwise(Value);
    }
}
