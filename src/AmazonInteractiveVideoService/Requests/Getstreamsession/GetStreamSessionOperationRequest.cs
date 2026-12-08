using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Getstreamsession;

/// <summary>
/// The inputs of the GetStreamSession operation.
/// </summary>
public sealed record GetStreamSessionOperationRequest
{
    public GetStreamSessionRequest? Body { get; init; }
}
