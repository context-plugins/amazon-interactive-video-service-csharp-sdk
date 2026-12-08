using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the CreateChatToken operation.
/// </summary>
public sealed record CreateChatTokenOperationRequest
{
    public CreateChatTokenRequest? Body { get; init; }
}
