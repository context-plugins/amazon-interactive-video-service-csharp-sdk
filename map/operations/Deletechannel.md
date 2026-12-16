<!-- Generated file — do not edit; regenerated with the SDK. -->

# Deletechannel — operations

Accessor: `client.Deletechannel` · Source: `src/AmazonInteractiveVideoService/Api/Deletechannel.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteChannel

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteChannel(DeleteChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteChannelError>> DeleteChannelAsResult(DeleteChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteChannelOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Deletechannel/DeleteChannelOperationRequest.cs` |
| `DeleteChannelRequest` | `src/AmazonInteractiveVideoService/Models/DeleteChannelRequest.cs` |
| `DeleteChannelError` | `src/AmazonInteractiveVideoService/Errors/DeleteChannelError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |

