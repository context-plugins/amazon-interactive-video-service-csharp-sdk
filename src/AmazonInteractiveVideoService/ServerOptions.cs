using AmazonInteractiveVideoService.Servers;

namespace AmazonInteractiveVideoService;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAmazonInteractiveVideoServiceOperationsApiOptions DefaultAmazonInteractiveVideoServiceOperationsApi { get; set; } = new();
    public TertiaryOptions Tertiary { get; set; } = new();
}
