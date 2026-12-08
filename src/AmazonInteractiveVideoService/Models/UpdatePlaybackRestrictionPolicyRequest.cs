using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Extensions;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record UpdatePlaybackRestrictionPolicyRequest
{
    /// <summary>
    /// ARN of the playback-restriction-policy to be updated.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of country codes that control geoblocking restriction. Allowed values are the officially assigned ISO 3166-1 alpha-2 codes. Default: All countries (an empty array).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedCountries")]
    public IReadOnlyList<string>? AllowedCountries { get; init; }

    /// <summary>
    /// A list of origin sites that control CORS restriction. Allowed values are the same as valid values of the Origin header defined at https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/Origin. Default: All origins (an empty array).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedOrigins")]
    public IReadOnlyList<string>? AllowedOrigins { get; init; }

    /// <summary>
    /// Whether channel playback is constrained by origin site. Default: false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableStrictOriginEnforcement")]
    public bool? EnableStrictOriginEnforcement { get; init; }

    /// <summary>
    /// Playback-restriction-policy name. The value does not need to be unique.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdatePlaybackRestrictionPolicyRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && AllowedCountries.ValueEquals(other.AllowedCountries)
            && AllowedOrigins.ValueEquals(other.AllowedOrigins)
            && EnableStrictOriginEnforcement.ValueEquals(other.EnableStrictOriginEnforcement)
            && Name.ValueEquals(other.Name)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(AllowedCountries);
        hash.AddValue(AllowedOrigins);
        hash.AddValue(EnableStrictOriginEnforcement);
        hash.AddValue(Name);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
