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
using AmazonInteractiveVideoService.Requests.Listchannels;

namespace AmazonInteractiveVideoService.Api;

public sealed class Listchannels
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Listchannels(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Channels
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListChannelsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListChannelsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets summary information about all channels in your account, in the Amazon Web Services region where the API request is processed. This list can be filtered to match a specified name or recording-configuration ARN. Filters are mutually exclusive and cannot be used together. If you try to use both filters, you will get an error (409 ConflictException).
    /// </remarks>
    public Task<ListChannelsResponse> ListChannels(ListChannelsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ListChannels"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListChannelsResponse>(),
            ListChannelsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Channels
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListChannelsResponse"/> of <see cref="ListChannelsError"/> instance.</returns>
    /// <remarks>
    /// Gets summary information about all channels in your account, in the Amazon Web Services region where the API request is processed. This list can be filtered to match a specified name or recording-configuration ARN. Filters are mutually exclusive and cannot be used together. If you try to use both filters, you will get an error (409 ConflictException).
    /// </remarks>
    public Task<ApiResult<ListChannelsResponse, ListChannelsError>> ListChannelsAsResult(ListChannelsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ListChannels"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListChannelsResponse>(),
            ListChannelsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
