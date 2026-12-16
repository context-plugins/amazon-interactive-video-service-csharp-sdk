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
using AmazonInteractiveVideoService.Requests.Createrecordingconfiguration;

namespace AmazonInteractiveVideoService.Api;

public sealed class Createrecordingconfiguration
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Createrecordingconfiguration(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Recording Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateRecordingConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRecordingConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new recording configuration, used to enable recording to Amazon S3. Known issue: In the us-east-1 region, if you use the Amazon Web Services CLI to create a recording configuration, it returns success even if the S3 bucket is in a different region. In this case, the state of the recording configuration is CREATE_FAILED (instead of ACTIVE). (In other regions, the CLI correctly returns failure if the bucket is in a different region.) Workaround: Ensure that your S3 bucket is in the same region as the recording configuration. If you create a recording configuration in a different region as your S3 bucket, delete that recording configuration and create a new one with an S3 bucket from the correct region.
    /// </remarks>
    public Task<CreateRecordingConfigurationResponse> CreateRecordingConfiguration(CreateRecordingConfigurationOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/CreateRecordingConfiguration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRecordingConfigurationResponse>(),
            CreateRecordingConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Recording Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateRecordingConfigurationResponse"/> of <see cref="CreateRecordingConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Creates a new recording configuration, used to enable recording to Amazon S3. Known issue: In the us-east-1 region, if you use the Amazon Web Services CLI to create a recording configuration, it returns success even if the S3 bucket is in a different region. In this case, the state of the recording configuration is CREATE_FAILED (instead of ACTIVE). (In other regions, the CLI correctly returns failure if the bucket is in a different region.) Workaround: Ensure that your S3 bucket is in the same region as the recording configuration. If you create a recording configuration in a different region as your S3 bucket, delete that recording configuration and create a new one with an S3 bucket from the correct region.
    /// </remarks>
    public Task<ApiResult<CreateRecordingConfigurationResponse, CreateRecordingConfigurationError>> CreateRecordingConfigurationAsResult(CreateRecordingConfigurationOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/CreateRecordingConfiguration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRecordingConfigurationResponse>(),
            CreateRecordingConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
