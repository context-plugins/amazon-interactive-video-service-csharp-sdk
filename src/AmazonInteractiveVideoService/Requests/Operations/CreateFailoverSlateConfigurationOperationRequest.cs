using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the CreateFailoverSlateConfiguration operation.
/// </summary>
public sealed record CreateFailoverSlateConfigurationOperationRequest
{
    public CreateFailoverSlateConfigurationRequest? Body { get; init; }
}
