<!-- Generated file — do not edit; regenerated with the SDK. -->

# Getchannel — operations

Accessor: `client.Getchannel` · Source: `src/AmazonInteractiveVideoService/Api/Getchannel.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetChannel

- **Auth**: `options.Sigv4`
- **Signature**: `GetChannel(GetChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetChannelResponse`
- **Result**: `Task<ApiResult<GetChannelResponse, GetChannelError>> GetChannelAsResult(GetChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetChannelOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Getchannel/GetChannelOperationRequest.cs` |
| `GetChannelRequest` | `src/AmazonInteractiveVideoService/Models/GetChannelRequest.cs` |
| `GetChannelResponse` | `src/AmazonInteractiveVideoService/Models/GetChannelResponse.cs` |
| `GetChannelError` | `src/AmazonInteractiveVideoService/Errors/GetChannelError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |

