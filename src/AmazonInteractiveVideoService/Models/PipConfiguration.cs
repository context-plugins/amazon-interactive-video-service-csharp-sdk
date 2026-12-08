using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;
using AmazonInteractiveVideoService.Models.Enums;

namespace AmazonInteractiveVideoService.Models;

public record PipConfiguration
{
    /// <summary>
    /// This attribute name identifies the featured slot. A participant with this attribute set to "true" (as a string value) in ParticipantTokenConfiguration is placed in the featured slot. Default: "" (no featured participant).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("featuredParticipantAttribute")]
    public string? FeaturedParticipantAttribute { get; init; }

    /// <summary>
    /// Determines whether to omit participants with stopped video in the composition. Default: false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("omitStoppedVideo")]
    public bool? OmitStoppedVideo { get; init; }

    /// <summary>
    /// Defines how video content fits within the participant tile: FILL (stretched), COVER (cropped), or CONTAIN (letterboxed). Default: COVER.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("videoFillMode")]
    public VideoFillModePipConfiguration? VideoFillMode { get; init; }

    /// <summary>
    /// Specifies the spacing between participant tiles in pixels. Default: 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gridGap")]
    public int? GridGap { get; init; }

    /// <summary>
    /// Specifies the participant for the PiP window. A participant with this attribute set to "true" (as a string value) in ParticipantTokenConfiguration is placed in the PiP slot. Default: "" (no PiP participant).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipParticipantAttribute")]
    public string? PipParticipantAttribute { get; init; }

    /// <summary>
    /// Defines PiP behavior when all participants have left: STATIC (maintains original position/size) or DYNAMIC (expands to full composition). Default: STATIC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipBehavior")]
    public PipBehavior? PipBehavior { get; init; }

    /// <summary>
    /// Sets the PiP window’s offset position in pixels from the closest edges determined by PipPosition. Default: 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipOffset")]
    public int? PipOffset { get; init; }

    /// <summary>
    /// Determines the corner position of the PiP window. Default: BOTTOM_RIGHT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipPosition")]
    public PipPosition? PipPosition { get; init; }

    /// <summary>
    /// Specifies the width of the PiP window in pixels. When this is not set explicitly, pipWidth’s value will be based on the size of the composition and the aspect ratio of the participant’s video.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipWidth")]
    public int? PipWidth { get; init; }

    /// <summary>
    /// Specifies the height of the PiP window in pixels. When this is not set explicitly, pipHeight’s value will be based on the size of the composition and the aspect ratio of the participant’s video.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipHeight")]
    public int? PipHeight { get; init; }

    /// <summary>
    /// Attribute name in ParticipantTokenConfiguration identifying the participant ordering key. Participants with participantOrderAttribute set to "" or not specified are ordered based on their arrival time into the stage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("participantOrderAttribute")]
    public string? ParticipantOrderAttribute { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
