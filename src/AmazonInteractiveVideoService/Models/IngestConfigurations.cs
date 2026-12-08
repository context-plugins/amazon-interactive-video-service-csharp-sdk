using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Extensions;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record IngestConfigurations
{
    /// <summary>
    /// Encoder settings for video
    /// </summary>
    [JsonPropertyName("videoConfigurations")]
    public required IReadOnlyList<VideoConfiguration> VideoConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Encoder settings for audio.
    /// </summary>
    [JsonPropertyName("audioConfigurations")]
    public required IReadOnlyList<AudioConfiguration> AudioConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IngestConfigurations? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VideoConfigurations.ValueEquals(other.VideoConfigurations)
            && AudioConfigurations.ValueEquals(other.AudioConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VideoConfigurations);
        hash.AddValue(AudioConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
