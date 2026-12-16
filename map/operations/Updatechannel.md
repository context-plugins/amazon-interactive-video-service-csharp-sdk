<!-- Generated file — do not edit; regenerated with the SDK. -->

# Updatechannel — operations

Accessor: `client.Updatechannel` · Source: `src/AmazonInteractiveVideoService/Api/Updatechannel.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### UpdateChannel

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateChannel(UpdateChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateChannelResponse`
- **Result**: `Task<ApiResult<UpdateChannelResponse, UpdateChannelError>> UpdateChannelAsResult(UpdateChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateChannelOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Updatechannel/UpdateChannelOperationRequest.cs` |
| `UpdateChannelRequest` | `src/AmazonInteractiveVideoService/Models/UpdateChannelRequest.cs` |
| `UpdateChannelResponse` | `src/AmazonInteractiveVideoService/Models/UpdateChannelResponse.cs` |
| `UpdateChannelError` | `src/AmazonInteractiveVideoService/Errors/UpdateChannelError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInteractiveVideoService/Models/ThrottlingException.cs` |

