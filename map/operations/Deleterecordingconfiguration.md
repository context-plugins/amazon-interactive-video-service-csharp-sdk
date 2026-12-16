<!-- Generated file — do not edit; regenerated with the SDK. -->

# Deleterecordingconfiguration — operations

Accessor: `client.Deleterecordingconfiguration` · Source: `src/AmazonInteractiveVideoService/Api/Deleterecordingconfiguration.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteRecordingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRecordingConfiguration(DeleteRecordingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteRecordingConfigurationError>> DeleteRecordingConfigurationAsResult(DeleteRecordingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRecordingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRecordingConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Deleterecordingconfiguration/DeleteRecordingConfigurationOperationRequest.cs` |
| `DeleteRecordingConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/DeleteRecordingConfigurationRequest.cs` |
| `DeleteRecordingConfigurationError` | `src/AmazonInteractiveVideoService/Errors/DeleteRecordingConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

