using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Extensions;
using AmazonInteractiveVideoService.Core.Models;
using AmazonInteractiveVideoService.Models.Enums;

namespace AmazonInteractiveVideoService.Models;

public record Participant
{
    /// <summary>
    /// Unique identifier for this participant, assigned by IVS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("participantId")]
    public string? ParticipantId { get; init; }

    /// <summary>
    /// Customer-assigned name to help identify the token; this can be used to link a participant to a user in the customer’s own systems. This can be any UTF-8 encoded text. This field is exposed to all stage participants and should not be used for personally identifying, confidential, or sensitive information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userId")]
    public string? UserId { get; init; }

    /// <summary>
    /// Whether the participant is connected to or disconnected from the stage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public string? State { get; init; }

    /// <summary>
    /// ISO 8601 timestamp (returned as a string) when the participant first joined the stage session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstJoinTime")]
    public DateTimeOffset? FirstJoinTime { get; init; }

    /// <summary>
    /// Application-provided attributes to encode into the token and attach to a stage. Map keys and values can contain UTF-8 encoded text. The maximum length of this field is 1 KB total. This field is exposed to all stage participants and should not be used for personally identifying, confidential, or sensitive information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyDictionary<string, string>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Whether the participant ever published to the stage session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("published")]
    public bool? Published { get; init; }

    /// <summary>
    /// The participant’s Internet Service Provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ispName")]
    public string? IspName { get; init; }

    /// <summary>
    /// The participant’s operating system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("osName")]
    public string? OsName { get; init; }

    /// <summary>
    /// The participant’s operating system version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("osVersion")]
    public string? OsVersion { get; init; }

    /// <summary>
    /// The participant’s browser.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("browserName")]
    public string? BrowserName { get; init; }

    /// <summary>
    /// The participant’s browser version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("browserVersion")]
    public string? BrowserVersion { get; init; }

    /// <summary>
    /// The participant’s SDK version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sdkVersion")]
    public string? SdkVersion { get; init; }

    /// <summary>
    /// Name of the S3 bucket to where the participant is being recorded, if individual participant recording is enabled, or "" (empty string), if recording is not enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordingS3BucketName")]
    public string? RecordingS3BucketName { get; init; }

    /// <summary>
    /// S3 prefix of the S3 bucket where the participant is being recorded, if individual participant recording is enabled, or "" (empty string), if recording is not enabled. If individual participant recording merge is enabled, and if a stage publisher disconnects from a stage and then reconnects, IVS tries to record to the same S3 prefix as the previous session. See Merge Fragmented Individual Participant Recordings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordingS3Prefix")]
    public string? RecordingS3Prefix { get; init; }

    /// <summary>
    /// The participant’s recording state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordingState")]
    public string? RecordingState { get; init; }

    /// <summary>
    /// Type of ingest protocol that the participant employs for broadcasting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocol")]
    public Protocol? Protocol { get; init; }

    /// <summary>
    /// Indicates if the participant has been replicated to another stage or is a replica from another stage. Default: NONE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicationType")]
    public string? ReplicationType { get; init; }

    /// <summary>
    /// The participant's replication state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicationState")]
    public string? ReplicationState { get; init; }

    /// <summary>
    /// Source stage ARN from which this participant is replicated, if replicationType is REPLICA.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceStageArn")]
    public string? SourceStageArn { get; init; }

    /// <summary>
    /// ID of the session within the source stage, if replicationType is REPLICA.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceSessionId")]
    public string? SourceSessionId { get; init; }

    /// <summary>
    /// Indicates whether redundant ingest is enabled for the participant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redundantIngest")]
    public bool? RedundantIngest { get; init; }

    /// <summary>
    /// The participant’s ingest configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ingestConfigurationArn")]
    public string? IngestConfigurationArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Participant? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ParticipantId.ValueEquals(other.ParticipantId)
            && UserId.ValueEquals(other.UserId)
            && State.ValueEquals(other.State)
            && FirstJoinTime.ValueEquals(other.FirstJoinTime)
            && Attributes.ValueEquals(other.Attributes)
            && Published.ValueEquals(other.Published)
            && IspName.ValueEquals(other.IspName)
            && OsName.ValueEquals(other.OsName)
            && OsVersion.ValueEquals(other.OsVersion)
            && BrowserName.ValueEquals(other.BrowserName)
            && BrowserVersion.ValueEquals(other.BrowserVersion)
            && SdkVersion.ValueEquals(other.SdkVersion)
            && RecordingS3BucketName.ValueEquals(other.RecordingS3BucketName)
            && RecordingS3Prefix.ValueEquals(other.RecordingS3Prefix)
            && RecordingState.ValueEquals(other.RecordingState)
            && Protocol.ValueEquals(other.Protocol)
            && ReplicationType.ValueEquals(other.ReplicationType)
            && ReplicationState.ValueEquals(other.ReplicationState)
            && SourceStageArn.ValueEquals(other.SourceStageArn)
            && SourceSessionId.ValueEquals(other.SourceSessionId)
            && RedundantIngest.ValueEquals(other.RedundantIngest)
            && IngestConfigurationArn.ValueEquals(other.IngestConfigurationArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ParticipantId);
        hash.AddValue(UserId);
        hash.AddValue(State);
        hash.AddValue(FirstJoinTime);
        hash.AddValue(Attributes);
        hash.AddValue(Published);
        hash.AddValue(IspName);
        hash.AddValue(OsName);
        hash.AddValue(OsVersion);
        hash.AddValue(BrowserName);
        hash.AddValue(BrowserVersion);
        hash.AddValue(SdkVersion);
        hash.AddValue(RecordingS3BucketName);
        hash.AddValue(RecordingS3Prefix);
        hash.AddValue(RecordingState);
        hash.AddValue(Protocol);
        hash.AddValue(ReplicationType);
        hash.AddValue(ReplicationState);
        hash.AddValue(SourceStageArn);
        hash.AddValue(SourceSessionId);
        hash.AddValue(RedundantIngest);
        hash.AddValue(IngestConfigurationArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
