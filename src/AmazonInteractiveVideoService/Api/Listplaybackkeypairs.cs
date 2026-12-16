using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonInteractiveVideoService.Core;
using AmazonInteractiveVideoService.Core.Exceptions;
using AmazonInteractiveVideoService.Core.Models;
using AmazonInteractiveVideoService.Core.Request;
using AmazonInteractiveVideoService.Core.Response;
using AmazonInteractiveVideoService.Errors;
using AmazonInteractiveVideoService.Models;
using AmazonInteractiveVideoService.Requests.Listplaybackkeypairs;

namespace AmazonInteractiveVideoService.Api;

public sealed class Listplaybackkeypairs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Listplaybackkeypairs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Playback Key Pairs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPlaybackKeyPairsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPlaybackKeyPairsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets summary information about playback key pairs. For more information, see Setting Up Private Channels in the Amazon IVS User Guide.
    /// </remarks>
    public Task<ListPlaybackKeyPairsResponse> ListPlaybackKeyPairs(ListPlaybackKeyPairsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ListPlaybackKeyPairs"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListPlaybackKeyPairsResponse>(),
            ListPlaybackKeyPairsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Playback Key Pairs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListPlaybackKeyPairsResponse"/> of <see cref="ListPlaybackKeyPairsError"/> instance.</returns>
    /// <remarks>
    /// Gets summary information about playback key pairs. For more information, see Setting Up Private Channels in the Amazon IVS User Guide.
    /// </remarks>
    public Task<ApiResult<ListPlaybackKeyPairsResponse, ListPlaybackKeyPairsError>> ListPlaybackKeyPairsAsResult(ListPlaybackKeyPairsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ListPlaybackKeyPairs"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListPlaybackKeyPairsResponse>(),
            ListPlaybackKeyPairsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
