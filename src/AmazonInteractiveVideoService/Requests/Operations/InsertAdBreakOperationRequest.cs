using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the InsertAdBreak operation.
/// </summary>
public sealed record InsertAdBreakOperationRequest
{
    public InsertAdBreakRequest? Body { get; init; }
}
