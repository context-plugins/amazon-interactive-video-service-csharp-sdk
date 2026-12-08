using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record ParticipantReplica
{
    /// <summary>
    /// ARN of the stage from which this participant is replicated.
    /// </summary>
    [JsonPropertyName("sourceStageArn")]
    public required string SourceStageArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Participant ID of the publisher that will be replicated. This is assigned by IVS and returned by CreateParticipantToken or the jti (JWT ID) used to create a self signed token.
    /// </summary>
    [JsonPropertyName("participantId")]
    public required string ParticipantId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ID of the session within the source stage.
    /// </summary>
    [JsonPropertyName("sourceSessionId")]
    public required string SourceSessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ARN of the stage where the participant is replicated.
    /// </summary>
    [JsonPropertyName("destinationStageArn")]
    public required string DestinationStageArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ID of the session within the destination stage.
    /// </summary>
    [JsonPropertyName("destinationSessionId")]
    public required string DestinationSessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Replica’s current replication state.
    /// </summary>
    [JsonPropertyName("replicationState")]
    public required string ReplicationState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
