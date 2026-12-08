using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;
using AmazonInteractiveVideoService.Models.Enums;

namespace AmazonInteractiveVideoService.Models;

public record IngestConfigurationSummary
{
    /// <summary>
    /// Ingest name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Ingest configuration ARN.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Type of ingest protocol that the user employs for broadcasting.
    /// </summary>
    [JsonPropertyName("ingestProtocol")]
    public required IngestProtocol IngestProtocol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ARN of the stage with which the IngestConfiguration is associated.
    /// </summary>
    [JsonPropertyName("stageArn")]
    public required string StageArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ID of the participant within the stage.
    /// </summary>
    [JsonPropertyName("participantId")]
    public required string ParticipantId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// State of the ingest configuration. It is ACTIVE if a publisher currently is publishing to the stage associated with the ingest configuration.
    /// </summary>
    [JsonPropertyName("state")]
    public required string State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Customer-assigned name to help identify the participant using the IngestConfiguration; this can be used to link a participant to a user in the customer’s own systems. This can be any UTF-8 encoded text. This field is exposed to all stage participants and should not be used for personally identifying, confidential, or sensitive information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userId")]
    public string? UserId { get; init; }

    /// <summary>
    /// Indicates whether redundant ingest is enabled for the ingest configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redundantIngest")]
    public bool? RedundantIngest { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
