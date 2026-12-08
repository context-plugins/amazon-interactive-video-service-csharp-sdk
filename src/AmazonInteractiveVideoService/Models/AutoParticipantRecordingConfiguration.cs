using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Extensions;
using AmazonInteractiveVideoService.Core.Models;
using AmazonInteractiveVideoService.Models.Enums;

namespace AmazonInteractiveVideoService.Models;

public record AutoParticipantRecordingConfiguration
{
    /// <summary>
    /// ARN of the StorageConfiguration resource to use for individual participant recording. Default: "" (empty string, no storage configuration is specified). Individual participant recording cannot be started unless a storage configuration is specified, when a Stage is created or updated. To disable individual participant recording, set this to ""; other fields in this object will get reset to their defaults when sending "".
    /// </summary>
    [JsonPropertyName("storageConfigurationArn")]
    public required string StorageConfigurationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Types of media to be recorded. Default: AUDIO_VIDEO.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mediaTypes")]
    public IReadOnlyList<MediaType>? MediaTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thumbnailConfiguration")]
    public ParticipantThumbnailConfiguration? ThumbnailConfiguration { get; init; }

    /// <summary>
    /// If a stage publisher disconnects and then reconnects within the specified interval, the multiple recordings will be considered a single recording and merged together. The default value is 0, which disables merging.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordingReconnectWindowSeconds")]
    public int? RecordingReconnectWindowSeconds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hlsConfiguration")]
    public ParticipantRecordingHlsConfiguration? HlsConfiguration { get; init; }

    /// <summary>
    /// Optional field to disable replica participant recording. If this is set to false when a participant is a replica, replica participants are not recorded. Default: true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordParticipantReplicas")]
    public bool? RecordParticipantReplicas { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutoParticipantRecordingConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StorageConfigurationArn.ValueEquals(other.StorageConfigurationArn)
            && MediaTypes.ValueEquals(other.MediaTypes)
            && ThumbnailConfiguration.ValueEquals(other.ThumbnailConfiguration)
            && RecordingReconnectWindowSeconds.ValueEquals(other.RecordingReconnectWindowSeconds)
            && HlsConfiguration.ValueEquals(other.HlsConfiguration)
            && RecordParticipantReplicas.ValueEquals(other.RecordParticipantReplicas)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StorageConfigurationArn);
        hash.AddValue(MediaTypes);
        hash.AddValue(ThumbnailConfiguration);
        hash.AddValue(RecordingReconnectWindowSeconds);
        hash.AddValue(HlsConfiguration);
        hash.AddValue(RecordParticipantReplicas);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
