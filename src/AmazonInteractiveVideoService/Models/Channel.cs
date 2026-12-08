using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Extensions;
using AmazonInteractiveVideoService.Core.Models;
using AmazonInteractiveVideoService.Models.Enums;

namespace AmazonInteractiveVideoService.Models;

public record Channel
{
    /// <summary>
    /// Channel ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// Channel name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Channel latency mode. Use NORMAL to broadcast and deliver live video up to Full HD. Use LOW for near-real-time interaction with viewers. Default: LOW.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latencyMode")]
    public string? LatencyMode { get; init; }

    /// <summary>
    /// Channel type, which determines the allowable resolution and bitrate. If you exceed the allowable input resolution or bitrate, the stream probably will disconnect immediately. Default: STANDARD. For details, see Channel Types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeEnum? Type { get; init; }

    /// <summary>
    /// Recording-configuration ARN. A valid ARN value here both specifies the ARN and enables recording. Default: "" (empty string, recording is disabled).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordingConfigurationArn")]
    public string? RecordingConfigurationArn { get; init; }

    /// <summary>
    /// Channel ingest endpoint, part of the definition of an ingest server, used when you set up streaming software.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ingestEndpoint")]
    public string? IngestEndpoint { get; init; }

    /// <summary>
    /// Channel playback URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("playbackUrl")]
    public string? PlaybackUrl { get; init; }

    /// <summary>
    /// Whether the channel is private (enabled for playback authorization). Default: false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorized")]
    public bool? Authorized { get; init; }

    /// <summary>
    /// Tags attached to the resource. Array of 1-50 maps, each of the form string:string (key:value). See Best practices and strategies in Tagging Amazon Web Services Resources and Tag Editor for details, including restrictions that apply to tags and "Tag naming limits and requirements"; Amazon IVS has no service-specific constraints beyond what is documented there.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Whether the channel allows insecure RTMP ingest. Default: false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("insecureIngest")]
    public bool? InsecureIngest { get; init; }

    /// <summary>
    /// Optional transcode preset for the channel. This is selectable only for ADVANCED_HD and ADVANCED_SD channel types. For those channel types, the default preset is HIGHER_BANDWIDTH_DELIVERY. For other channel types (BASIC and STANDARD), preset is the empty string ("").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preset")]
    public Preset? Preset { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("srt")]
    public Srt? Srt { get; init; }

    /// <summary>
    /// Playback-restriction-policy ARN. A valid ARN value here both specifies the ARN and enables playback restriction. Default: "" (empty string, no playback restriction policy is applied).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("playbackRestrictionPolicyArn")]
    public string? PlaybackRestrictionPolicyArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("multitrackInputConfiguration")]
    public MultitrackInputConfiguration? MultitrackInputConfiguration { get; init; }

    /// <summary>
    /// Indicates which content-packaging format is used (MPEG-TS or fMP4). If multitrackInputConfiguration is specified and enabled is true, then containerFormat is required and must be set to FRAGMENTED_MP4. Otherwise, containerFormat may be set to TS or FRAGMENTED_MP4. Default: TS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerFormat")]
    public string? ContainerFormat { get; init; }

    /// <summary>
    /// ARN of the ad configuration associated with the channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adConfigurationArn")]
    public string? AdConfigurationArn { get; init; }

    /// <summary>
    /// Failover-slate-configuration ARN. A valid ARN value here both specifies the ARN and enables failover slate. Default: "" (empty string, no failover slate configuration is applied).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failoverSlateConfigurationArn")]
    public string? FailoverSlateConfigurationArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Channel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Name.ValueEquals(other.Name)
            && LatencyMode.ValueEquals(other.LatencyMode)
            && Type.ValueEquals(other.Type)
            && RecordingConfigurationArn.ValueEquals(other.RecordingConfigurationArn)
            && IngestEndpoint.ValueEquals(other.IngestEndpoint)
            && PlaybackUrl.ValueEquals(other.PlaybackUrl)
            && Authorized.ValueEquals(other.Authorized)
            && Tags.ValueEquals(other.Tags)
            && InsecureIngest.ValueEquals(other.InsecureIngest)
            && Preset.ValueEquals(other.Preset)
            && Srt.ValueEquals(other.Srt)
            && PlaybackRestrictionPolicyArn.ValueEquals(other.PlaybackRestrictionPolicyArn)
            && MultitrackInputConfiguration.ValueEquals(other.MultitrackInputConfiguration)
            && ContainerFormat.ValueEquals(other.ContainerFormat)
            && AdConfigurationArn.ValueEquals(other.AdConfigurationArn)
            && FailoverSlateConfigurationArn.ValueEquals(other.FailoverSlateConfigurationArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Name);
        hash.AddValue(LatencyMode);
        hash.AddValue(Type);
        hash.AddValue(RecordingConfigurationArn);
        hash.AddValue(IngestEndpoint);
        hash.AddValue(PlaybackUrl);
        hash.AddValue(Authorized);
        hash.AddValue(Tags);
        hash.AddValue(InsecureIngest);
        hash.AddValue(Preset);
        hash.AddValue(Srt);
        hash.AddValue(PlaybackRestrictionPolicyArn);
        hash.AddValue(MultitrackInputConfiguration);
        hash.AddValue(ContainerFormat);
        hash.AddValue(AdConfigurationArn);
        hash.AddValue(FailoverSlateConfigurationArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
