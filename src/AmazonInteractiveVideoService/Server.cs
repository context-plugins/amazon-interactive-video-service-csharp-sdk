using AmazonInteractiveVideoService.Core.Models;
using AmazonInteractiveVideoService.Servers;

namespace AmazonInteractiveVideoService;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonInteractiveVideoServiceOperationsApi(string path) =>
        _options.DefaultAmazonInteractiveVideoServiceOperationsApi.Resolve(_environment, path);
    internal UrlTemplate Tertiary(string path) => _options.Tertiary.Resolve(_environment, path);
}
