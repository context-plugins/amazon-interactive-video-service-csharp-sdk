<!-- Generated file — do not edit; regenerated with the SDK. -->

# Createchannel — operations

Accessor: `client.Createchannel` · Source: `src/AmazonInteractiveVideoService/Api/Createchannel.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateChannel

- **Auth**: `options.Sigv4`
- **Signature**: `CreateChannel(CreateChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateChannelResponse`
- **Result**: `Task<ApiResult<CreateChannelResponse, CreateChannelError>> CreateChannelAsResult(CreateChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateChannelOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Createchannel/CreateChannelOperationRequest.cs` |
| `CreateChannelRequest` | `src/AmazonInteractiveVideoService/Models/CreateChannelRequest.cs` |
| `CreateChannelResponse` | `src/AmazonInteractiveVideoService/Models/CreateChannelResponse.cs` |
| `CreateChannelError` | `src/AmazonInteractiveVideoService/Errors/CreateChannelError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |

