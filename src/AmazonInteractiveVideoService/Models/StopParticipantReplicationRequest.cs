using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record StopParticipantReplicationRequest
{
    /// <summary>
    /// ARN of the stage where the participant is publishing.
    /// </summary>
    [JsonPropertyName("sourceStageArn")]
    public required string SourceStageArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ARN of the stage where the participant has been replicated.
    /// </summary>
    [JsonPropertyName("destinationStageArn")]
    public required string DestinationStageArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Participant ID of the publisher that has been replicated. This is assigned by IVS and returned by CreateParticipantToken or the jti (JWT ID) used to create a self signed token.
    /// </summary>
    [JsonPropertyName("participantId")]
    public required string ParticipantId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
