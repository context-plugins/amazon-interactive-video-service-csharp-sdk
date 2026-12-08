using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Extensions;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record IvsrealtimeS3DestinationConfiguration
{
    /// <summary>
    /// ARN of the StorageConfiguration where recorded videos will be stored.
    /// </summary>
    [JsonPropertyName("storageConfigurationArn")]
    public required string StorageConfigurationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ARNs of the EncoderConfiguration resource. The encoder configuration and stage resources must be in the same AWS account and region.
    /// </summary>
    [JsonPropertyName("encoderConfigurationArns")]
    public required IReadOnlyList<string> EncoderConfigurationArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordingConfiguration")]
    public IvsrealtimeRecordingConfiguration? RecordingConfiguration { get; init; }

    /// <summary>
    /// A complex type that allows you to enable/disable the recording of thumbnails for a Composition and modify the interval at which thumbnails are generated for the live session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thumbnailConfigurations")]
    public IReadOnlyList<CompositionThumbnailConfiguration>? ThumbnailConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IvsrealtimeS3DestinationConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StorageConfigurationArn.ValueEquals(other.StorageConfigurationArn)
            && EncoderConfigurationArns.ValueEquals(other.EncoderConfigurationArns)
            && RecordingConfiguration.ValueEquals(other.RecordingConfiguration)
            && ThumbnailConfigurations.ValueEquals(other.ThumbnailConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StorageConfigurationArn);
        hash.AddValue(EncoderConfigurationArns);
        hash.AddValue(RecordingConfiguration);
        hash.AddValue(ThumbnailConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
