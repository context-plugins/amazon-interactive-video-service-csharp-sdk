using System.Net.Http;
using AmazonInteractiveVideoService.Api;
using AmazonInteractiveVideoService.Core;
using AmazonInteractiveVideoService.Core.Configuration;
using AmazonInteractiveVideoService.Core.Logging;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon Interactive Video Service. 1 operation(s).
/// </summary>
public sealed class AmazonInteractiveVideoServiceClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonInteractiveVideoServiceClient(HttpClient httpClient,
        AmazonInteractiveVideoServiceClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonInteractiveVideoServiceClient/2020-07-14 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2020-07-14"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_INTERACTIVE_VIDEO_SERVICE_LOG"),
            "AmazonInteractiveVideoServiceClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Batchgetchannel Batchgetchannel => field ??= new Batchgetchannel(_rawClient, _server, _auth);

    public Batchgetstreamkey Batchgetstreamkey => field ??= new Batchgetstreamkey(_rawClient, _server, _auth);

    public Batchstartviewersessionrevocation Batchstartviewersessionrevocation =>
        field ??= new Batchstartviewersessionrevocation(_rawClient, _server, _auth);

    public Createchannel Createchannel => field ??= new Createchannel(_rawClient, _server, _auth);

    public Createrecordingconfiguration Createrecordingconfiguration =>
        field ??= new Createrecordingconfiguration(_rawClient, _server, _auth);

    public Createstreamkey Createstreamkey => field ??= new Createstreamkey(_rawClient, _server, _auth);

    public Deletechannel Deletechannel => field ??= new Deletechannel(_rawClient, _server, _auth);

    public Deleteplaybackkeypair Deleteplaybackkeypair =>
        field ??= new Deleteplaybackkeypair(_rawClient, _server, _auth);

    public Deleterecordingconfiguration Deleterecordingconfiguration =>
        field ??= new Deleterecordingconfiguration(_rawClient, _server, _auth);

    public Deletestreamkey Deletestreamkey => field ??= new Deletestreamkey(_rawClient, _server, _auth);

    public Getchannel Getchannel => field ??= new Getchannel(_rawClient, _server, _auth);

    public Getplaybackkeypair Getplaybackkeypair => field ??= new Getplaybackkeypair(_rawClient, _server, _auth);

    public Getrecordingconfiguration Getrecordingconfiguration =>
        field ??= new Getrecordingconfiguration(_rawClient, _server, _auth);

    public Getstream Getstream => field ??= new Getstream(_rawClient, _server, _auth);

    public Getstreamkey Getstreamkey => field ??= new Getstreamkey(_rawClient, _server, _auth);

    public Getstreamsession Getstreamsession => field ??= new Getstreamsession(_rawClient, _server, _auth);

    public Importplaybackkeypair Importplaybackkeypair =>
        field ??= new Importplaybackkeypair(_rawClient, _server, _auth);

    public Listchannels Listchannels => field ??= new Listchannels(_rawClient, _server, _auth);

    public Listplaybackkeypairs Listplaybackkeypairs => field ??= new Listplaybackkeypairs(_rawClient, _server, _auth);

    public Listrecordingconfigurations Listrecordingconfigurations =>
        field ??= new Listrecordingconfigurations(_rawClient, _server, _auth);

    public Liststreamkeys Liststreamkeys => field ??= new Liststreamkeys(_rawClient, _server, _auth);

    public Liststreams Liststreams => field ??= new Liststreams(_rawClient, _server, _auth);

    public Liststreamsessions Liststreamsessions => field ??= new Liststreamsessions(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Putmetadata Putmetadata => field ??= new Putmetadata(_rawClient, _server, _auth);

    public Startviewersessionrevocation Startviewersessionrevocation =>
        field ??= new Startviewersessionrevocation(_rawClient, _server, _auth);

    public Stopstream Stopstream => field ??= new Stopstream(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public Updatechannel Updatechannel => field ??= new Updatechannel(_rawClient, _server, _auth);
}
