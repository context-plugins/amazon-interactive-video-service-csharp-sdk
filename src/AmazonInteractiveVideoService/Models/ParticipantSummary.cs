using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record ParticipantSummary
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
    /// Whether the participant ever published to the stage session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("published")]
    public bool? Published { get; init; }

    /// <summary>
    /// The participant’s recording state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordingState")]
    public string? RecordingState { get; init; }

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
}
