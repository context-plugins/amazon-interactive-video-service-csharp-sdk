<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonInteractiveVideoService/Api/Operations.cs` · 67 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAdConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAdConfiguration(CreateAdConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateAdConfigurationResponse`
- **Result**: `Task<ApiResult<CreateAdConfigurationResponse, CreateAdConfigurationError>> CreateAdConfigurationAsResult(CreateAdConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAdConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAdConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/CreateAdConfigurationOperationRequest.cs` |
| `CreateAdConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/CreateAdConfigurationRequest.cs` |
| `CreateAdConfigurationResponse` | `src/AmazonInteractiveVideoService/Models/CreateAdConfigurationResponse.cs` |
| `CreateAdConfigurationError` | `src/AmazonInteractiveVideoService/Errors/CreateAdConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInteractiveVideoService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### CreateChatToken

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateChatToken(CreateChatTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateChatTokenResponse`
- **Result**: `Task<ApiResult<CreateChatTokenResponse, CreateChatTokenError>> CreateChatTokenAsResult(CreateChatTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateChatTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetIvschatValidationException([NotNullWhen(true)] out IvschatValidationException? value)` [400] · `TryGetIvschatAccessDeniedException([NotNullWhen(true)] out IvschatAccessDeniedException? value)` [403] · `TryGetIvschatResourceNotFoundException([NotNullWhen(true)] out IvschatResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateChatTokenOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/CreateChatTokenOperationRequest.cs` |
| `CreateChatTokenRequest` | `src/AmazonInteractiveVideoService/Models/CreateChatTokenRequest.cs` |
| `CreateChatTokenResponse` | `src/AmazonInteractiveVideoService/Models/CreateChatTokenResponse.cs` |
| `CreateChatTokenError` | `src/AmazonInteractiveVideoService/Errors/CreateChatTokenError.cs` |
| `IvschatValidationException` | `src/AmazonInteractiveVideoService/Models/IvschatValidationException.cs` |
| `IvschatAccessDeniedException` | `src/AmazonInteractiveVideoService/Models/IvschatAccessDeniedException.cs` |
| `IvschatResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/IvschatResourceNotFoundException.cs` |

### CreateEncoderConfiguration

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateEncoderConfiguration(CreateEncoderConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateEncoderConfigurationResponse`
- **Result**: `Task<ApiResult<CreateEncoderConfigurationResponse, CreateEncoderConfigurationError>> CreateEncoderConfigurationAsResult(CreateEncoderConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateEncoderConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEncoderConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/CreateEncoderConfigurationOperationRequest.cs` |
| `CreateEncoderConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/CreateEncoderConfigurationRequest.cs` |
| `CreateEncoderConfigurationResponse` | `src/AmazonInteractiveVideoService/Models/CreateEncoderConfigurationResponse.cs` |
| `CreateEncoderConfigurationError` | `src/AmazonInteractiveVideoService/Errors/CreateEncoderConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### CreateFailoverSlateConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFailoverSlateConfiguration(CreateFailoverSlateConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateFailoverSlateConfigurationResponse`
- **Result**: `Task<ApiResult<CreateFailoverSlateConfigurationResponse, CreateFailoverSlateConfigurationError>> CreateFailoverSlateConfigurationAsResult(CreateFailoverSlateConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateFailoverSlateConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFailoverSlateConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/CreateFailoverSlateConfigurationOperationRequest.cs` |
| `CreateFailoverSlateConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/CreateFailoverSlateConfigurationRequest.cs` |
| `CreateFailoverSlateConfigurationResponse` | `src/AmazonInteractiveVideoService/Models/CreateFailoverSlateConfigurationResponse.cs` |
| `CreateFailoverSlateConfigurationError` | `src/AmazonInteractiveVideoService/Errors/CreateFailoverSlateConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInteractiveVideoService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### CreateIngestConfiguration

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateIngestConfiguration(CreateIngestConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateIngestConfigurationResponse`
- **Result**: `Task<ApiResult<CreateIngestConfigurationResponse, CreateIngestConfigurationError>> CreateIngestConfigurationAsResult(CreateIngestConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateIngestConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIngestConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/CreateIngestConfigurationOperationRequest.cs` |
| `CreateIngestConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/CreateIngestConfigurationRequest.cs` |
| `CreateIngestConfigurationResponse` | `src/AmazonInteractiveVideoService/Models/CreateIngestConfigurationResponse.cs` |
| `CreateIngestConfigurationError` | `src/AmazonInteractiveVideoService/Errors/CreateIngestConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |

### CreateLoggingConfiguration

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateLoggingConfiguration(CreateLoggingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateLoggingConfigurationResponse`
- **Result**: `Task<ApiResult<CreateLoggingConfigurationResponse, CreateLoggingConfigurationError>> CreateLoggingConfigurationAsResult(CreateLoggingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLoggingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetIvschatValidationException([NotNullWhen(true)] out IvschatValidationException? value)` [400] · `TryGetIvschatServiceQuotaExceededException([NotNullWhen(true)] out IvschatServiceQuotaExceededException? value)` [402] · `TryGetIvschatAccessDeniedException([NotNullWhen(true)] out IvschatAccessDeniedException? value)` [403] · `TryGetIvschatResourceNotFoundException([NotNullWhen(true)] out IvschatResourceNotFoundException? value)` [404] · `TryGetIvschatConflictException([NotNullWhen(true)] out IvschatConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLoggingConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/CreateLoggingConfigurationOperationRequest.cs` |
| `CreateLoggingConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/CreateLoggingConfigurationRequest.cs` |
| `CreateLoggingConfigurationResponse` | `src/AmazonInteractiveVideoService/Models/CreateLoggingConfigurationResponse.cs` |
| `CreateLoggingConfigurationError` | `src/AmazonInteractiveVideoService/Errors/CreateLoggingConfigurationError.cs` |
| `IvschatValidationException` | `src/AmazonInteractiveVideoService/Models/IvschatValidationException.cs` |
| `IvschatServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/IvschatServiceQuotaExceededException.cs` |
| `IvschatAccessDeniedException` | `src/AmazonInteractiveVideoService/Models/IvschatAccessDeniedException.cs` |
| `IvschatResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/IvschatResourceNotFoundException.cs` |
| `IvschatConflictException` | `src/AmazonInteractiveVideoService/Models/IvschatConflictException.cs` |

### CreateParticipantToken

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateParticipantToken(CreateParticipantTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateParticipantTokenResponse`
- **Result**: `Task<ApiResult<CreateParticipantTokenResponse, CreateParticipantTokenError>> CreateParticipantTokenAsResult(CreateParticipantTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateParticipantTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateParticipantTokenOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/CreateParticipantTokenOperationRequest.cs` |
| `CreateParticipantTokenRequest` | `src/AmazonInteractiveVideoService/Models/CreateParticipantTokenRequest.cs` |
| `CreateParticipantTokenResponse` | `src/AmazonInteractiveVideoService/Models/CreateParticipantTokenResponse.cs` |
| `CreateParticipantTokenError` | `src/AmazonInteractiveVideoService/Errors/CreateParticipantTokenError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |

### CreatePlaybackRestrictionPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePlaybackRestrictionPolicy(CreatePlaybackRestrictionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreatePlaybackRestrictionPolicyResponse`
- **Result**: `Task<ApiResult<CreatePlaybackRestrictionPolicyResponse, CreatePlaybackRestrictionPolicyError>> CreatePlaybackRestrictionPolicyAsResult(CreatePlaybackRestrictionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePlaybackRestrictionPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePlaybackRestrictionPolicyOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/CreatePlaybackRestrictionPolicyOperationRequest.cs` |
| `CreatePlaybackRestrictionPolicyRequest` | `src/AmazonInteractiveVideoService/Models/CreatePlaybackRestrictionPolicyRequest.cs` |
| `CreatePlaybackRestrictionPolicyResponse` | `src/AmazonInteractiveVideoService/Models/CreatePlaybackRestrictionPolicyResponse.cs` |
| `CreatePlaybackRestrictionPolicyError` | `src/AmazonInteractiveVideoService/Errors/CreatePlaybackRestrictionPolicyError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInteractiveVideoService/Models/ThrottlingException.cs` |

### CreateRoom

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateRoom(CreateRoomOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateRoomResponse`
- **Result**: `Task<ApiResult<CreateRoomResponse, CreateRoomError>> CreateRoomAsResult(CreateRoomOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateRoomError>` — **Case A (typed)**
- **Error accessors**: `TryGetIvschatValidationException([NotNullWhen(true)] out IvschatValidationException? value)` [400] · `TryGetIvschatServiceQuotaExceededException([NotNullWhen(true)] out IvschatServiceQuotaExceededException? value)` [402] · `TryGetIvschatAccessDeniedException([NotNullWhen(true)] out IvschatAccessDeniedException? value)` [403] · `TryGetIvschatResourceNotFoundException([NotNullWhen(true)] out IvschatResourceNotFoundException? value)` [404] · `TryGetIvschatConflictException([NotNullWhen(true)] out IvschatConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRoomOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/CreateRoomOperationRequest.cs` |
| `CreateRoomRequest` | `src/AmazonInteractiveVideoService/Models/CreateRoomRequest.cs` |
| `CreateRoomResponse` | `src/AmazonInteractiveVideoService/Models/CreateRoomResponse.cs` |
| `CreateRoomError` | `src/AmazonInteractiveVideoService/Errors/CreateRoomError.cs` |
| `IvschatValidationException` | `src/AmazonInteractiveVideoService/Models/IvschatValidationException.cs` |
| `IvschatServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/IvschatServiceQuotaExceededException.cs` |
| `IvschatAccessDeniedException` | `src/AmazonInteractiveVideoService/Models/IvschatAccessDeniedException.cs` |
| `IvschatResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/IvschatResourceNotFoundException.cs` |
| `IvschatConflictException` | `src/AmazonInteractiveVideoService/Models/IvschatConflictException.cs` |

### CreateStage

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateStage(CreateStageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateStageResponse`
- **Result**: `Task<ApiResult<CreateStageResponse, CreateStageError>> CreateStageAsResult(CreateStageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateStageError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStageOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/CreateStageOperationRequest.cs` |
| `CreateStageRequest` | `src/AmazonInteractiveVideoService/Models/CreateStageRequest.cs` |
| `CreateStageResponse` | `src/AmazonInteractiveVideoService/Models/CreateStageResponse.cs` |
| `CreateStageError` | `src/AmazonInteractiveVideoService/Errors/CreateStageError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |

### CreateStorageConfiguration

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateStorageConfiguration(CreateStorageConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateStorageConfigurationResponse`
- **Result**: `Task<ApiResult<CreateStorageConfigurationResponse, CreateStorageConfigurationError>> CreateStorageConfigurationAsResult(CreateStorageConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateStorageConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStorageConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/CreateStorageConfigurationOperationRequest.cs` |
| `CreateStorageConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/CreateStorageConfigurationRequest.cs` |
| `CreateStorageConfigurationResponse` | `src/AmazonInteractiveVideoService/Models/CreateStorageConfigurationResponse.cs` |
| `CreateStorageConfigurationError` | `src/AmazonInteractiveVideoService/Errors/CreateStorageConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### DeleteAdConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAdConfiguration(DeleteAdConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteAdConfigurationError>> DeleteAdConfigurationAsResult(DeleteAdConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAdConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAdConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/DeleteAdConfigurationOperationRequest.cs` |
| `DeleteAdConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/DeleteAdConfigurationRequest.cs` |
| `DeleteAdConfigurationError` | `src/AmazonInteractiveVideoService/Errors/DeleteAdConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### DeleteEncoderConfiguration

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEncoderConfiguration(DeleteEncoderConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteEncoderConfigurationError>> DeleteEncoderConfigurationAsResult(DeleteEncoderConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteEncoderConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEncoderConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/DeleteEncoderConfigurationOperationRequest.cs` |
| `DeleteEncoderConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/DeleteEncoderConfigurationRequest.cs` |
| `DeleteEncoderConfigurationError` | `src/AmazonInteractiveVideoService/Errors/DeleteEncoderConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### DeleteFailoverSlateConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFailoverSlateConfiguration(DeleteFailoverSlateConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteFailoverSlateConfigurationError>> DeleteFailoverSlateConfigurationAsResult(DeleteFailoverSlateConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteFailoverSlateConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFailoverSlateConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/DeleteFailoverSlateConfigurationOperationRequest.cs` |
| `DeleteFailoverSlateConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/DeleteFailoverSlateConfigurationRequest.cs` |
| `DeleteFailoverSlateConfigurationError` | `src/AmazonInteractiveVideoService/Errors/DeleteFailoverSlateConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### DeleteIngestConfiguration

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIngestConfiguration(DeleteIngestConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteIngestConfigurationError>> DeleteIngestConfigurationAsResult(DeleteIngestConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteIngestConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIngestConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/DeleteIngestConfigurationOperationRequest.cs` |
| `DeleteIngestConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/DeleteIngestConfigurationRequest.cs` |
| `DeleteIngestConfigurationError` | `src/AmazonInteractiveVideoService/Errors/DeleteIngestConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |

### DeleteLoggingConfiguration

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLoggingConfiguration(DeleteLoggingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteLoggingConfigurationError>> DeleteLoggingConfigurationAsResult(DeleteLoggingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLoggingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetIvschatValidationException([NotNullWhen(true)] out IvschatValidationException? value)` [400] · `TryGetIvschatAccessDeniedException([NotNullWhen(true)] out IvschatAccessDeniedException? value)` [403] · `TryGetIvschatResourceNotFoundException([NotNullWhen(true)] out IvschatResourceNotFoundException? value)` [404] · `TryGetIvschatConflictException([NotNullWhen(true)] out IvschatConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLoggingConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/DeleteLoggingConfigurationOperationRequest.cs` |
| `DeleteLoggingConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/DeleteLoggingConfigurationRequest.cs` |
| `DeleteLoggingConfigurationError` | `src/AmazonInteractiveVideoService/Errors/DeleteLoggingConfigurationError.cs` |
| `IvschatValidationException` | `src/AmazonInteractiveVideoService/Models/IvschatValidationException.cs` |
| `IvschatAccessDeniedException` | `src/AmazonInteractiveVideoService/Models/IvschatAccessDeniedException.cs` |
| `IvschatResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/IvschatResourceNotFoundException.cs` |
| `IvschatConflictException` | `src/AmazonInteractiveVideoService/Models/IvschatConflictException.cs` |

### DeleteMessage

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMessage(DeleteMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DeleteMessageResponse`
- **Result**: `Task<ApiResult<DeleteMessageResponse, DeleteMessageError>> DeleteMessageAsResult(DeleteMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteMessageError>` — **Case A (typed)**
- **Error accessors**: `TryGetIvschatValidationException([NotNullWhen(true)] out IvschatValidationException? value)` [400] · `TryGetIvschatAccessDeniedException([NotNullWhen(true)] out IvschatAccessDeniedException? value)` [403] · `TryGetIvschatResourceNotFoundException([NotNullWhen(true)] out IvschatResourceNotFoundException? value)` [404] · `TryGetIvschatThrottlingException([NotNullWhen(true)] out IvschatThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMessageOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/DeleteMessageOperationRequest.cs` |
| `DeleteMessageRequest` | `src/AmazonInteractiveVideoService/Models/DeleteMessageRequest.cs` |
| `DeleteMessageResponse` | `src/AmazonInteractiveVideoService/Models/DeleteMessageResponse.cs` |
| `DeleteMessageError` | `src/AmazonInteractiveVideoService/Errors/DeleteMessageError.cs` |
| `IvschatValidationException` | `src/AmazonInteractiveVideoService/Models/IvschatValidationException.cs` |
| `IvschatAccessDeniedException` | `src/AmazonInteractiveVideoService/Models/IvschatAccessDeniedException.cs` |
| `IvschatResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/IvschatResourceNotFoundException.cs` |
| `IvschatThrottlingException` | `src/AmazonInteractiveVideoService/Models/IvschatThrottlingException.cs` |

### DeletePlaybackRestrictionPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePlaybackRestrictionPolicy(DeletePlaybackRestrictionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeletePlaybackRestrictionPolicyError>> DeletePlaybackRestrictionPolicyAsResult(DeletePlaybackRestrictionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePlaybackRestrictionPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePlaybackRestrictionPolicyOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/DeletePlaybackRestrictionPolicyOperationRequest.cs` |
| `DeletePlaybackRestrictionPolicyRequest` | `src/AmazonInteractiveVideoService/Models/DeletePlaybackRestrictionPolicyRequest.cs` |
| `DeletePlaybackRestrictionPolicyError` | `src/AmazonInteractiveVideoService/Errors/DeletePlaybackRestrictionPolicyError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |

### DeletePublicKey

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeletePublicKey(DeletePublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeletePublicKeyError>> DeletePublicKeyAsResult(DeletePublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePublicKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePublicKeyOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/DeletePublicKeyOperationRequest.cs` |
| `DeletePublicKeyRequest` | `src/AmazonInteractiveVideoService/Models/DeletePublicKeyRequest.cs` |
| `DeletePublicKeyError` | `src/AmazonInteractiveVideoService/Errors/DeletePublicKeyError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |

### DeleteRoom

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRoom(DeleteRoomOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteRoomError>> DeleteRoomAsResult(DeleteRoomOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRoomError>` — **Case A (typed)**
- **Error accessors**: `TryGetIvschatValidationException([NotNullWhen(true)] out IvschatValidationException? value)` [400] · `TryGetIvschatAccessDeniedException([NotNullWhen(true)] out IvschatAccessDeniedException? value)` [403] · `TryGetIvschatResourceNotFoundException([NotNullWhen(true)] out IvschatResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRoomOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/DeleteRoomOperationRequest.cs` |
| `DeleteRoomRequest` | `src/AmazonInteractiveVideoService/Models/DeleteRoomRequest.cs` |
| `DeleteRoomError` | `src/AmazonInteractiveVideoService/Errors/DeleteRoomError.cs` |
| `IvschatValidationException` | `src/AmazonInteractiveVideoService/Models/IvschatValidationException.cs` |
| `IvschatAccessDeniedException` | `src/AmazonInteractiveVideoService/Models/IvschatAccessDeniedException.cs` |
| `IvschatResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/IvschatResourceNotFoundException.cs` |

### DeleteStage

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteStage(DeleteStageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteStageError>> DeleteStageAsResult(DeleteStageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteStageError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteStageOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/DeleteStageOperationRequest.cs` |
| `DeleteStageRequest` | `src/AmazonInteractiveVideoService/Models/DeleteStageRequest.cs` |
| `DeleteStageError` | `src/AmazonInteractiveVideoService/Errors/DeleteStageError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |

### DeleteStorageConfiguration

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteStorageConfiguration(DeleteStorageConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteStorageConfigurationError>> DeleteStorageConfigurationAsResult(DeleteStorageConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteStorageConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteStorageConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/DeleteStorageConfigurationOperationRequest.cs` |
| `DeleteStorageConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/DeleteStorageConfigurationRequest.cs` |
| `DeleteStorageConfigurationError` | `src/AmazonInteractiveVideoService/Errors/DeleteStorageConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### DisconnectParticipant

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DisconnectParticipant(DisconnectParticipantOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisconnectParticipantError>> DisconnectParticipantAsResult(DisconnectParticipantOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisconnectParticipantError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisconnectParticipantOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/DisconnectParticipantOperationRequest.cs` |
| `DisconnectParticipantRequest` | `src/AmazonInteractiveVideoService/Models/DisconnectParticipantRequest.cs` |
| `DisconnectParticipantError` | `src/AmazonInteractiveVideoService/Errors/DisconnectParticipantError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |

### DisconnectUser

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DisconnectUser(DisconnectUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisconnectUserError>> DisconnectUserAsResult(DisconnectUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisconnectUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetIvschatValidationException([NotNullWhen(true)] out IvschatValidationException? value)` [400] · `TryGetIvschatAccessDeniedException([NotNullWhen(true)] out IvschatAccessDeniedException? value)` [403] · `TryGetIvschatResourceNotFoundException([NotNullWhen(true)] out IvschatResourceNotFoundException? value)` [404] · `TryGetIvschatThrottlingException([NotNullWhen(true)] out IvschatThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisconnectUserOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/DisconnectUserOperationRequest.cs` |
| `DisconnectUserRequest` | `src/AmazonInteractiveVideoService/Models/DisconnectUserRequest.cs` |
| `DisconnectUserError` | `src/AmazonInteractiveVideoService/Errors/DisconnectUserError.cs` |
| `IvschatValidationException` | `src/AmazonInteractiveVideoService/Models/IvschatValidationException.cs` |
| `IvschatAccessDeniedException` | `src/AmazonInteractiveVideoService/Models/IvschatAccessDeniedException.cs` |
| `IvschatResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/IvschatResourceNotFoundException.cs` |
| `IvschatThrottlingException` | `src/AmazonInteractiveVideoService/Models/IvschatThrottlingException.cs` |

### GetAdConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetAdConfiguration(GetAdConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetAdConfigurationResponse`
- **Result**: `Task<ApiResult<GetAdConfigurationResponse, GetAdConfigurationError>> GetAdConfigurationAsResult(GetAdConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAdConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAdConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/GetAdConfigurationOperationRequest.cs` |
| `GetAdConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/GetAdConfigurationRequest.cs` |
| `GetAdConfigurationResponse` | `src/AmazonInteractiveVideoService/Models/GetAdConfigurationResponse.cs` |
| `GetAdConfigurationError` | `src/AmazonInteractiveVideoService/Errors/GetAdConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### GetComposition

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetComposition(GetCompositionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetCompositionResponse`
- **Result**: `Task<ApiResult<GetCompositionResponse, GetCompositionError>> GetCompositionAsResult(GetCompositionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCompositionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCompositionOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/GetCompositionOperationRequest.cs` |
| `GetCompositionRequest` | `src/AmazonInteractiveVideoService/Models/GetCompositionRequest.cs` |
| `GetCompositionResponse` | `src/AmazonInteractiveVideoService/Models/GetCompositionResponse.cs` |
| `GetCompositionError` | `src/AmazonInteractiveVideoService/Errors/GetCompositionError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### GetEncoderConfiguration

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetEncoderConfiguration(GetEncoderConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetEncoderConfigurationResponse`
- **Result**: `Task<ApiResult<GetEncoderConfigurationResponse, GetEncoderConfigurationError>> GetEncoderConfigurationAsResult(GetEncoderConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEncoderConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEncoderConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/GetEncoderConfigurationOperationRequest.cs` |
| `GetEncoderConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/GetEncoderConfigurationRequest.cs` |
| `GetEncoderConfigurationResponse` | `src/AmazonInteractiveVideoService/Models/GetEncoderConfigurationResponse.cs` |
| `GetEncoderConfigurationError` | `src/AmazonInteractiveVideoService/Errors/GetEncoderConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### GetFailoverSlateConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetFailoverSlateConfiguration(GetFailoverSlateConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetFailoverSlateConfigurationResponse`
- **Result**: `Task<ApiResult<GetFailoverSlateConfigurationResponse, GetFailoverSlateConfigurationError>> GetFailoverSlateConfigurationAsResult(GetFailoverSlateConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFailoverSlateConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFailoverSlateConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/GetFailoverSlateConfigurationOperationRequest.cs` |
| `GetFailoverSlateConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/GetFailoverSlateConfigurationRequest.cs` |
| `GetFailoverSlateConfigurationResponse` | `src/AmazonInteractiveVideoService/Models/GetFailoverSlateConfigurationResponse.cs` |
| `GetFailoverSlateConfigurationError` | `src/AmazonInteractiveVideoService/Errors/GetFailoverSlateConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### GetIngestConfiguration

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetIngestConfiguration(GetIngestConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetIngestConfigurationResponse`
- **Result**: `Task<ApiResult<GetIngestConfigurationResponse, GetIngestConfigurationError>> GetIngestConfigurationAsResult(GetIngestConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetIngestConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIngestConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/GetIngestConfigurationOperationRequest.cs` |
| `GetIngestConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/GetIngestConfigurationRequest.cs` |
| `GetIngestConfigurationResponse` | `src/AmazonInteractiveVideoService/Models/GetIngestConfigurationResponse.cs` |
| `GetIngestConfigurationError` | `src/AmazonInteractiveVideoService/Errors/GetIngestConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |

### GetLoggingConfiguration

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetLoggingConfiguration(GetLoggingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetLoggingConfigurationResponse`
- **Result**: `Task<ApiResult<GetLoggingConfigurationResponse, GetLoggingConfigurationError>> GetLoggingConfigurationAsResult(GetLoggingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLoggingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetIvschatValidationException([NotNullWhen(true)] out IvschatValidationException? value)` [400] · `TryGetIvschatAccessDeniedException([NotNullWhen(true)] out IvschatAccessDeniedException? value)` [403] · `TryGetIvschatResourceNotFoundException([NotNullWhen(true)] out IvschatResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLoggingConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/GetLoggingConfigurationOperationRequest.cs` |
| `GetLoggingConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/GetLoggingConfigurationRequest.cs` |
| `GetLoggingConfigurationResponse` | `src/AmazonInteractiveVideoService/Models/GetLoggingConfigurationResponse.cs` |
| `GetLoggingConfigurationError` | `src/AmazonInteractiveVideoService/Errors/GetLoggingConfigurationError.cs` |
| `IvschatValidationException` | `src/AmazonInteractiveVideoService/Models/IvschatValidationException.cs` |
| `IvschatAccessDeniedException` | `src/AmazonInteractiveVideoService/Models/IvschatAccessDeniedException.cs` |
| `IvschatResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/IvschatResourceNotFoundException.cs` |

### GetParticipant

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetParticipant(GetParticipantOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetParticipantResponse`
- **Result**: `Task<ApiResult<GetParticipantResponse, GetParticipantError>> GetParticipantAsResult(GetParticipantOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetParticipantError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetParticipantOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/GetParticipantOperationRequest.cs` |
| `GetParticipantRequest` | `src/AmazonInteractiveVideoService/Models/GetParticipantRequest.cs` |
| `GetParticipantResponse` | `src/AmazonInteractiveVideoService/Models/GetParticipantResponse.cs` |
| `GetParticipantError` | `src/AmazonInteractiveVideoService/Errors/GetParticipantError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |

### GetPlaybackRestrictionPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetPlaybackRestrictionPolicy(GetPlaybackRestrictionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetPlaybackRestrictionPolicyResponse`
- **Result**: `Task<ApiResult<GetPlaybackRestrictionPolicyResponse, GetPlaybackRestrictionPolicyError>> GetPlaybackRestrictionPolicyAsResult(GetPlaybackRestrictionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPlaybackRestrictionPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPlaybackRestrictionPolicyOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/GetPlaybackRestrictionPolicyOperationRequest.cs` |
| `GetPlaybackRestrictionPolicyRequest` | `src/AmazonInteractiveVideoService/Models/GetPlaybackRestrictionPolicyRequest.cs` |
| `GetPlaybackRestrictionPolicyResponse` | `src/AmazonInteractiveVideoService/Models/GetPlaybackRestrictionPolicyResponse.cs` |
| `GetPlaybackRestrictionPolicyError` | `src/AmazonInteractiveVideoService/Errors/GetPlaybackRestrictionPolicyError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |

### GetPublicKey

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPublicKey(GetPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetPublicKeyResponse`
- **Result**: `Task<ApiResult<GetPublicKeyResponse, GetPublicKeyError>> GetPublicKeyAsResult(GetPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPublicKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPublicKeyOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/GetPublicKeyOperationRequest.cs` |
| `GetPublicKeyRequest` | `src/AmazonInteractiveVideoService/Models/GetPublicKeyRequest.cs` |
| `GetPublicKeyResponse` | `src/AmazonInteractiveVideoService/Models/GetPublicKeyResponse.cs` |
| `GetPublicKeyError` | `src/AmazonInteractiveVideoService/Errors/GetPublicKeyError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |

### GetRoom

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetRoom(GetRoomOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetRoomResponse`
- **Result**: `Task<ApiResult<GetRoomResponse, GetRoomError>> GetRoomAsResult(GetRoomOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRoomError>` — **Case A (typed)**
- **Error accessors**: `TryGetIvschatValidationException([NotNullWhen(true)] out IvschatValidationException? value)` [400] · `TryGetIvschatAccessDeniedException([NotNullWhen(true)] out IvschatAccessDeniedException? value)` [403] · `TryGetIvschatResourceNotFoundException([NotNullWhen(true)] out IvschatResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRoomOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/GetRoomOperationRequest.cs` |
| `GetRoomRequest` | `src/AmazonInteractiveVideoService/Models/GetRoomRequest.cs` |
| `GetRoomResponse` | `src/AmazonInteractiveVideoService/Models/GetRoomResponse.cs` |
| `GetRoomError` | `src/AmazonInteractiveVideoService/Errors/GetRoomError.cs` |
| `IvschatValidationException` | `src/AmazonInteractiveVideoService/Models/IvschatValidationException.cs` |
| `IvschatAccessDeniedException` | `src/AmazonInteractiveVideoService/Models/IvschatAccessDeniedException.cs` |
| `IvschatResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/IvschatResourceNotFoundException.cs` |

### GetStage

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetStage(GetStageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetStageResponse`
- **Result**: `Task<ApiResult<GetStageResponse, GetStageError>> GetStageAsResult(GetStageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetStageError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStageOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/GetStageOperationRequest.cs` |
| `GetStageRequest` | `src/AmazonInteractiveVideoService/Models/GetStageRequest.cs` |
| `GetStageResponse` | `src/AmazonInteractiveVideoService/Models/GetStageResponse.cs` |
| `GetStageError` | `src/AmazonInteractiveVideoService/Errors/GetStageError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |

### GetStageSession

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetStageSession(GetStageSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetStageSessionResponse`
- **Result**: `Task<ApiResult<GetStageSessionResponse, GetStageSessionError>> GetStageSessionAsResult(GetStageSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetStageSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStageSessionOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/GetStageSessionOperationRequest.cs` |
| `GetStageSessionRequest` | `src/AmazonInteractiveVideoService/Models/GetStageSessionRequest.cs` |
| `GetStageSessionResponse` | `src/AmazonInteractiveVideoService/Models/GetStageSessionResponse.cs` |
| `GetStageSessionError` | `src/AmazonInteractiveVideoService/Errors/GetStageSessionError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |

### GetStorageConfiguration

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetStorageConfiguration(GetStorageConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetStorageConfigurationResponse`
- **Result**: `Task<ApiResult<GetStorageConfigurationResponse, GetStorageConfigurationError>> GetStorageConfigurationAsResult(GetStorageConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetStorageConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStorageConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/GetStorageConfigurationOperationRequest.cs` |
| `GetStorageConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/GetStorageConfigurationRequest.cs` |
| `GetStorageConfigurationResponse` | `src/AmazonInteractiveVideoService/Models/GetStorageConfigurationResponse.cs` |
| `GetStorageConfigurationError` | `src/AmazonInteractiveVideoService/Errors/GetStorageConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### ImportPublicKey

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ImportPublicKey(ImportPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ImportPublicKeyResponse`
- **Result**: `Task<ApiResult<ImportPublicKeyResponse, ImportPublicKeyError>> ImportPublicKeyAsResult(ImportPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ImportPublicKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportPublicKeyOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/ImportPublicKeyOperationRequest.cs` |
| `ImportPublicKeyRequest` | `src/AmazonInteractiveVideoService/Models/ImportPublicKeyRequest.cs` |
| `ImportPublicKeyResponse` | `src/AmazonInteractiveVideoService/Models/ImportPublicKeyResponse.cs` |
| `ImportPublicKeyError` | `src/AmazonInteractiveVideoService/Errors/ImportPublicKeyError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |

### InsertAdBreak

- **Auth**: `options.Sigv4`
- **Signature**: `InsertAdBreak(InsertAdBreakOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `InsertAdBreakResponse`
- **Result**: `Task<ApiResult<InsertAdBreakResponse, InsertAdBreakError>> InsertAdBreakAsResult(InsertAdBreakOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<InsertAdBreakError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetChannelNotBroadcasting([NotNullWhen(true)] out ChannelNotBroadcasting? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InsertAdBreakOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/InsertAdBreakOperationRequest.cs` |
| `InsertAdBreakRequest` | `src/AmazonInteractiveVideoService/Models/InsertAdBreakRequest.cs` |
| `InsertAdBreakResponse` | `src/AmazonInteractiveVideoService/Models/InsertAdBreakResponse.cs` |
| `InsertAdBreakError` | `src/AmazonInteractiveVideoService/Errors/InsertAdBreakError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ChannelNotBroadcasting` | `src/AmazonInteractiveVideoService/Models/ChannelNotBroadcasting.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInteractiveVideoService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### ListAdConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `ListAdConfigurations(ListAdConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListAdConfigurationsResponse`
- **Result**: `Task<ApiResult<ListAdConfigurationsResponse, ListAdConfigurationsError>> ListAdConfigurationsAsResult(ListAdConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAdConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAdConfigurationsOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/ListAdConfigurationsOperationRequest.cs` |
| `ListAdConfigurationsRequest` | `src/AmazonInteractiveVideoService/Models/ListAdConfigurationsRequest.cs` |
| `ListAdConfigurationsResponse` | `src/AmazonInteractiveVideoService/Models/ListAdConfigurationsResponse.cs` |
| `ListAdConfigurationsError` | `src/AmazonInteractiveVideoService/Errors/ListAdConfigurationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### ListCompositions

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListCompositions(ListCompositionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListCompositionsResponse`
- **Result**: `Task<ApiResult<ListCompositionsResponse, ListCompositionsError>> ListCompositionsAsResult(ListCompositionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCompositionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCompositionsOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/ListCompositionsOperationRequest.cs` |
| `ListCompositionsRequest` | `src/AmazonInteractiveVideoService/Models/ListCompositionsRequest.cs` |
| `ListCompositionsResponse` | `src/AmazonInteractiveVideoService/Models/ListCompositionsResponse.cs` |
| `ListCompositionsError` | `src/AmazonInteractiveVideoService/Errors/ListCompositionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### ListEncoderConfigurations

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListEncoderConfigurations(ListEncoderConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListEncoderConfigurationsResponse`
- **Result**: `Task<ApiResult<ListEncoderConfigurationsResponse, ListEncoderConfigurationsError>> ListEncoderConfigurationsAsResult(ListEncoderConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEncoderConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEncoderConfigurationsOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/ListEncoderConfigurationsOperationRequest.cs` |
| `ListEncoderConfigurationsRequest` | `src/AmazonInteractiveVideoService/Models/ListEncoderConfigurationsRequest.cs` |
| `ListEncoderConfigurationsResponse` | `src/AmazonInteractiveVideoService/Models/ListEncoderConfigurationsResponse.cs` |
| `ListEncoderConfigurationsError` | `src/AmazonInteractiveVideoService/Errors/ListEncoderConfigurationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### ListFailoverSlateConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `ListFailoverSlateConfigurations(ListFailoverSlateConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListFailoverSlateConfigurationsResponse`
- **Result**: `Task<ApiResult<ListFailoverSlateConfigurationsResponse, ListFailoverSlateConfigurationsError>> ListFailoverSlateConfigurationsAsResult(ListFailoverSlateConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFailoverSlateConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFailoverSlateConfigurationsOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/ListFailoverSlateConfigurationsOperationRequest.cs` |
| `ListFailoverSlateConfigurationsRequest` | `src/AmazonInteractiveVideoService/Models/ListFailoverSlateConfigurationsRequest.cs` |
| `ListFailoverSlateConfigurationsResponse` | `src/AmazonInteractiveVideoService/Models/ListFailoverSlateConfigurationsResponse.cs` |
| `ListFailoverSlateConfigurationsError` | `src/AmazonInteractiveVideoService/Errors/ListFailoverSlateConfigurationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### ListIngestConfigurations

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListIngestConfigurations(ListIngestConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListIngestConfigurationsResponse`
- **Result**: `Task<ApiResult<ListIngestConfigurationsResponse, ListIngestConfigurationsError>> ListIngestConfigurationsAsResult(ListIngestConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListIngestConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIngestConfigurationsOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/ListIngestConfigurationsOperationRequest.cs` |
| `ListIngestConfigurationsRequest` | `src/AmazonInteractiveVideoService/Models/ListIngestConfigurationsRequest.cs` |
| `ListIngestConfigurationsResponse` | `src/AmazonInteractiveVideoService/Models/ListIngestConfigurationsResponse.cs` |
| `ListIngestConfigurationsError` | `src/AmazonInteractiveVideoService/Errors/ListIngestConfigurationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |

### ListLoggingConfigurations

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListLoggingConfigurations(ListLoggingConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListLoggingConfigurationsResponse`
- **Result**: `Task<ApiResult<ListLoggingConfigurationsResponse, ListLoggingConfigurationsError>> ListLoggingConfigurationsAsResult(ListLoggingConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListLoggingConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetIvschatValidationException([NotNullWhen(true)] out IvschatValidationException? value)` [400] · `TryGetIvschatAccessDeniedException([NotNullWhen(true)] out IvschatAccessDeniedException? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLoggingConfigurationsOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/ListLoggingConfigurationsOperationRequest.cs` |
| `ListLoggingConfigurationsRequest` | `src/AmazonInteractiveVideoService/Models/ListLoggingConfigurationsRequest.cs` |
| `ListLoggingConfigurationsResponse` | `src/AmazonInteractiveVideoService/Models/ListLoggingConfigurationsResponse.cs` |
| `ListLoggingConfigurationsError` | `src/AmazonInteractiveVideoService/Errors/ListLoggingConfigurationsError.cs` |
| `IvschatValidationException` | `src/AmazonInteractiveVideoService/Models/IvschatValidationException.cs` |
| `IvschatAccessDeniedException` | `src/AmazonInteractiveVideoService/Models/IvschatAccessDeniedException.cs` |

### ListParticipantEvents

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListParticipantEvents(ListParticipantEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListParticipantEventsResponse`
- **Result**: `Task<ApiResult<ListParticipantEventsResponse, ListParticipantEventsError>> ListParticipantEventsAsResult(ListParticipantEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListParticipantEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListParticipantEventsOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/ListParticipantEventsOperationRequest.cs` |
| `ListParticipantEventsRequest` | `src/AmazonInteractiveVideoService/Models/ListParticipantEventsRequest.cs` |
| `ListParticipantEventsResponse` | `src/AmazonInteractiveVideoService/Models/ListParticipantEventsResponse.cs` |
| `ListParticipantEventsError` | `src/AmazonInteractiveVideoService/Errors/ListParticipantEventsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |

### ListParticipantReplicas

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListParticipantReplicas(ListParticipantReplicasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListParticipantReplicasResponse`
- **Result**: `Task<ApiResult<ListParticipantReplicasResponse, ListParticipantReplicasError>> ListParticipantReplicasAsResult(ListParticipantReplicasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListParticipantReplicasError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListParticipantReplicasOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/ListParticipantReplicasOperationRequest.cs` |
| `ListParticipantReplicasRequest` | `src/AmazonInteractiveVideoService/Models/ListParticipantReplicasRequest.cs` |
| `ListParticipantReplicasResponse` | `src/AmazonInteractiveVideoService/Models/ListParticipantReplicasResponse.cs` |
| `ListParticipantReplicasError` | `src/AmazonInteractiveVideoService/Errors/ListParticipantReplicasError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |

### ListParticipants

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListParticipants(ListParticipantsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListParticipantsResponse`
- **Result**: `Task<ApiResult<ListParticipantsResponse, ListParticipantsError>> ListParticipantsAsResult(ListParticipantsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListParticipantsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListParticipantsOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/ListParticipantsOperationRequest.cs` |
| `ListParticipantsRequest` | `src/AmazonInteractiveVideoService/Models/ListParticipantsRequest.cs` |
| `ListParticipantsResponse` | `src/AmazonInteractiveVideoService/Models/ListParticipantsResponse.cs` |
| `ListParticipantsError` | `src/AmazonInteractiveVideoService/Errors/ListParticipantsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |

### ListPlaybackRestrictionPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListPlaybackRestrictionPolicies(ListPlaybackRestrictionPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListPlaybackRestrictionPoliciesResponse`
- **Result**: `Task<ApiResult<ListPlaybackRestrictionPoliciesResponse, ListPlaybackRestrictionPoliciesError>> ListPlaybackRestrictionPoliciesAsResult(ListPlaybackRestrictionPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPlaybackRestrictionPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPlaybackRestrictionPoliciesOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/ListPlaybackRestrictionPoliciesOperationRequest.cs` |
| `ListPlaybackRestrictionPoliciesRequest` | `src/AmazonInteractiveVideoService/Models/ListPlaybackRestrictionPoliciesRequest.cs` |
| `ListPlaybackRestrictionPoliciesResponse` | `src/AmazonInteractiveVideoService/Models/ListPlaybackRestrictionPoliciesResponse.cs` |
| `ListPlaybackRestrictionPoliciesError` | `src/AmazonInteractiveVideoService/Errors/ListPlaybackRestrictionPoliciesError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |

### ListPublicKeys

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPublicKeys(ListPublicKeysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListPublicKeysResponse`
- **Result**: `Task<ApiResult<ListPublicKeysResponse, ListPublicKeysError>> ListPublicKeysAsResult(ListPublicKeysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPublicKeysError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPublicKeysOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/ListPublicKeysOperationRequest.cs` |
| `ListPublicKeysRequest` | `src/AmazonInteractiveVideoService/Models/ListPublicKeysRequest.cs` |
| `ListPublicKeysResponse` | `src/AmazonInteractiveVideoService/Models/ListPublicKeysResponse.cs` |
| `ListPublicKeysError` | `src/AmazonInteractiveVideoService/Errors/ListPublicKeysError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |

### ListRooms

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListRooms(ListRoomsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListRoomsResponse`
- **Result**: `Task<ApiResult<ListRoomsResponse, ListRoomsError>> ListRoomsAsResult(ListRoomsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRoomsError>` — **Case A (typed)**
- **Error accessors**: `TryGetIvschatValidationException([NotNullWhen(true)] out IvschatValidationException? value)` [400] · `TryGetIvschatAccessDeniedException([NotNullWhen(true)] out IvschatAccessDeniedException? value)` [403] · `TryGetIvschatResourceNotFoundException([NotNullWhen(true)] out IvschatResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRoomsOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/ListRoomsOperationRequest.cs` |
| `ListRoomsRequest` | `src/AmazonInteractiveVideoService/Models/ListRoomsRequest.cs` |
| `ListRoomsResponse` | `src/AmazonInteractiveVideoService/Models/ListRoomsResponse.cs` |
| `ListRoomsError` | `src/AmazonInteractiveVideoService/Errors/ListRoomsError.cs` |
| `IvschatValidationException` | `src/AmazonInteractiveVideoService/Models/IvschatValidationException.cs` |
| `IvschatAccessDeniedException` | `src/AmazonInteractiveVideoService/Models/IvschatAccessDeniedException.cs` |
| `IvschatResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/IvschatResourceNotFoundException.cs` |

### ListStageSessions

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListStageSessions(ListStageSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListStageSessionsResponse`
- **Result**: `Task<ApiResult<ListStageSessionsResponse, ListStageSessionsError>> ListStageSessionsAsResult(ListStageSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListStageSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStageSessionsOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/ListStageSessionsOperationRequest.cs` |
| `ListStageSessionsRequest` | `src/AmazonInteractiveVideoService/Models/ListStageSessionsRequest.cs` |
| `ListStageSessionsResponse` | `src/AmazonInteractiveVideoService/Models/ListStageSessionsResponse.cs` |
| `ListStageSessionsError` | `src/AmazonInteractiveVideoService/Errors/ListStageSessionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |

### ListStages

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListStages(ListStagesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListStagesResponse`
- **Result**: `Task<ApiResult<ListStagesResponse, ListStagesError>> ListStagesAsResult(ListStagesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListStagesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStagesOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/ListStagesOperationRequest.cs` |
| `ListStagesRequest` | `src/AmazonInteractiveVideoService/Models/ListStagesRequest.cs` |
| `ListStagesResponse` | `src/AmazonInteractiveVideoService/Models/ListStagesResponse.cs` |
| `ListStagesError` | `src/AmazonInteractiveVideoService/Errors/ListStagesError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |

### ListStorageConfigurations

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListStorageConfigurations(ListStorageConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListStorageConfigurationsResponse`
- **Result**: `Task<ApiResult<ListStorageConfigurationsResponse, ListStorageConfigurationsError>> ListStorageConfigurationsAsResult(ListStorageConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListStorageConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStorageConfigurationsOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/ListStorageConfigurationsOperationRequest.cs` |
| `ListStorageConfigurationsRequest` | `src/AmazonInteractiveVideoService/Models/ListStorageConfigurationsRequest.cs` |
| `ListStorageConfigurationsResponse` | `src/AmazonInteractiveVideoService/Models/ListStorageConfigurationsResponse.cs` |
| `ListStorageConfigurationsError` | `src/AmazonInteractiveVideoService/Errors/ListStorageConfigurationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### RevokeConnectionToken

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RevokeConnectionToken(RevokeConnectionTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, RevokeConnectionTokenError>> RevokeConnectionTokenAsResult(RevokeConnectionTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RevokeConnectionTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokeConnectionTokenOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/RevokeConnectionTokenOperationRequest.cs` |
| `RevokeConnectionTokenRequest` | `src/AmazonInteractiveVideoService/Models/RevokeConnectionTokenRequest.cs` |
| `RevokeConnectionTokenError` | `src/AmazonInteractiveVideoService/Errors/RevokeConnectionTokenError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### SendEvent

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `SendEvent(SendEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SendEventResponse`
- **Result**: `Task<ApiResult<SendEventResponse, SendEventError>> SendEventAsResult(SendEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SendEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetIvschatValidationException([NotNullWhen(true)] out IvschatValidationException? value)` [400] · `TryGetIvschatAccessDeniedException([NotNullWhen(true)] out IvschatAccessDeniedException? value)` [403] · `TryGetIvschatResourceNotFoundException([NotNullWhen(true)] out IvschatResourceNotFoundException? value)` [404] · `TryGetIvschatThrottlingException([NotNullWhen(true)] out IvschatThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendEventOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/SendEventOperationRequest.cs` |
| `SendEventRequest` | `src/AmazonInteractiveVideoService/Models/SendEventRequest.cs` |
| `SendEventResponse` | `src/AmazonInteractiveVideoService/Models/SendEventResponse.cs` |
| `SendEventError` | `src/AmazonInteractiveVideoService/Errors/SendEventError.cs` |
| `IvschatValidationException` | `src/AmazonInteractiveVideoService/Models/IvschatValidationException.cs` |
| `IvschatAccessDeniedException` | `src/AmazonInteractiveVideoService/Models/IvschatAccessDeniedException.cs` |
| `IvschatResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/IvschatResourceNotFoundException.cs` |
| `IvschatThrottlingException` | `src/AmazonInteractiveVideoService/Models/IvschatThrottlingException.cs` |

### StartComposition

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartComposition(StartCompositionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartCompositionResponse`
- **Result**: `Task<ApiResult<StartCompositionResponse, StartCompositionError>> StartCompositionAsResult(StartCompositionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartCompositionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartCompositionOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/StartCompositionOperationRequest.cs` |
| `StartCompositionRequest` | `src/AmazonInteractiveVideoService/Models/StartCompositionRequest.cs` |
| `StartCompositionResponse` | `src/AmazonInteractiveVideoService/Models/StartCompositionResponse.cs` |
| `StartCompositionError` | `src/AmazonInteractiveVideoService/Errors/StartCompositionError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### StartParticipantReplication

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartParticipantReplication(StartParticipantReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartParticipantReplicationResponse`
- **Result**: `Task<ApiResult<StartParticipantReplicationResponse, StartParticipantReplicationError>> StartParticipantReplicationAsResult(StartParticipantReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartParticipantReplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartParticipantReplicationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/StartParticipantReplicationOperationRequest.cs` |
| `StartParticipantReplicationRequest` | `src/AmazonInteractiveVideoService/Models/StartParticipantReplicationRequest.cs` |
| `StartParticipantReplicationResponse` | `src/AmazonInteractiveVideoService/Models/StartParticipantReplicationResponse.cs` |
| `StartParticipantReplicationError` | `src/AmazonInteractiveVideoService/Errors/StartParticipantReplicationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### StopComposition

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StopComposition(StopCompositionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopCompositionError>> StopCompositionAsResult(StopCompositionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopCompositionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopCompositionOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/StopCompositionOperationRequest.cs` |
| `StopCompositionRequest` | `src/AmazonInteractiveVideoService/Models/StopCompositionRequest.cs` |
| `StopCompositionError` | `src/AmazonInteractiveVideoService/Errors/StopCompositionError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### StopParticipantReplication

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StopParticipantReplication(StopParticipantReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StopParticipantReplicationResponse`
- **Result**: `Task<ApiResult<StopParticipantReplicationResponse, StopParticipantReplicationError>> StopParticipantReplicationAsResult(StopParticipantReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopParticipantReplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopParticipantReplicationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/StopParticipantReplicationOperationRequest.cs` |
| `StopParticipantReplicationRequest` | `src/AmazonInteractiveVideoService/Models/StopParticipantReplicationRequest.cs` |
| `StopParticipantReplicationResponse` | `src/AmazonInteractiveVideoService/Models/StopParticipantReplicationResponse.cs` |
| `StopParticipantReplicationError` | `src/AmazonInteractiveVideoService/Errors/StopParticipantReplicationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### UpdateAdConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAdConfiguration(UpdateAdConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateAdConfigurationResponse`
- **Result**: `Task<ApiResult<UpdateAdConfigurationResponse, UpdateAdConfigurationError>> UpdateAdConfigurationAsResult(UpdateAdConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAdConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAdConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/UpdateAdConfigurationOperationRequest.cs` |
| `UpdateAdConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/UpdateAdConfigurationRequest.cs` |
| `UpdateAdConfigurationResponse` | `src/AmazonInteractiveVideoService/Models/UpdateAdConfigurationResponse.cs` |
| `UpdateAdConfigurationError` | `src/AmazonInteractiveVideoService/Errors/UpdateAdConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInteractiveVideoService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### UpdateFailoverSlateConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFailoverSlateConfiguration(UpdateFailoverSlateConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateFailoverSlateConfigurationResponse`
- **Result**: `Task<ApiResult<UpdateFailoverSlateConfigurationResponse, UpdateFailoverSlateConfigurationError>> UpdateFailoverSlateConfigurationAsResult(UpdateFailoverSlateConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFailoverSlateConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFailoverSlateConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/UpdateFailoverSlateConfigurationOperationRequest.cs` |
| `UpdateFailoverSlateConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/UpdateFailoverSlateConfigurationRequest.cs` |
| `UpdateFailoverSlateConfigurationResponse` | `src/AmazonInteractiveVideoService/Models/UpdateFailoverSlateConfigurationResponse.cs` |
| `UpdateFailoverSlateConfigurationError` | `src/AmazonInteractiveVideoService/Errors/UpdateFailoverSlateConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInteractiveVideoService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

### UpdateIngestConfiguration

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateIngestConfiguration(UpdateIngestConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateIngestConfigurationResponse`
- **Result**: `Task<ApiResult<UpdateIngestConfigurationResponse, UpdateIngestConfigurationError>> UpdateIngestConfigurationAsResult(UpdateIngestConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateIngestConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateIngestConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/UpdateIngestConfigurationOperationRequest.cs` |
| `UpdateIngestConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/UpdateIngestConfigurationRequest.cs` |
| `UpdateIngestConfigurationResponse` | `src/AmazonInteractiveVideoService/Models/UpdateIngestConfigurationResponse.cs` |
| `UpdateIngestConfigurationError` | `src/AmazonInteractiveVideoService/Errors/UpdateIngestConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |

### UpdateLoggingConfiguration

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLoggingConfiguration(UpdateLoggingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateLoggingConfigurationResponse`
- **Result**: `Task<ApiResult<UpdateLoggingConfigurationResponse, UpdateLoggingConfigurationError>> UpdateLoggingConfigurationAsResult(UpdateLoggingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateLoggingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetIvschatValidationException([NotNullWhen(true)] out IvschatValidationException? value)` [400] · `TryGetIvschatAccessDeniedException([NotNullWhen(true)] out IvschatAccessDeniedException? value)` [403] · `TryGetIvschatResourceNotFoundException([NotNullWhen(true)] out IvschatResourceNotFoundException? value)` [404] · `TryGetIvschatConflictException([NotNullWhen(true)] out IvschatConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLoggingConfigurationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/UpdateLoggingConfigurationOperationRequest.cs` |
| `UpdateLoggingConfigurationRequest` | `src/AmazonInteractiveVideoService/Models/UpdateLoggingConfigurationRequest.cs` |
| `UpdateLoggingConfigurationResponse` | `src/AmazonInteractiveVideoService/Models/UpdateLoggingConfigurationResponse.cs` |
| `UpdateLoggingConfigurationError` | `src/AmazonInteractiveVideoService/Errors/UpdateLoggingConfigurationError.cs` |
| `IvschatValidationException` | `src/AmazonInteractiveVideoService/Models/IvschatValidationException.cs` |
| `IvschatAccessDeniedException` | `src/AmazonInteractiveVideoService/Models/IvschatAccessDeniedException.cs` |
| `IvschatResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/IvschatResourceNotFoundException.cs` |
| `IvschatConflictException` | `src/AmazonInteractiveVideoService/Models/IvschatConflictException.cs` |

### UpdatePlaybackRestrictionPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePlaybackRestrictionPolicy(UpdatePlaybackRestrictionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdatePlaybackRestrictionPolicyResponse`
- **Result**: `Task<ApiResult<UpdatePlaybackRestrictionPolicyResponse, UpdatePlaybackRestrictionPolicyError>> UpdatePlaybackRestrictionPolicyAsResult(UpdatePlaybackRestrictionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePlaybackRestrictionPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePlaybackRestrictionPolicyOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/UpdatePlaybackRestrictionPolicyOperationRequest.cs` |
| `UpdatePlaybackRestrictionPolicyRequest` | `src/AmazonInteractiveVideoService/Models/UpdatePlaybackRestrictionPolicyRequest.cs` |
| `UpdatePlaybackRestrictionPolicyResponse` | `src/AmazonInteractiveVideoService/Models/UpdatePlaybackRestrictionPolicyResponse.cs` |
| `UpdatePlaybackRestrictionPolicyError` | `src/AmazonInteractiveVideoService/Errors/UpdatePlaybackRestrictionPolicyError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |

### UpdateRoom

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRoom(UpdateRoomOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateRoomResponse`
- **Result**: `Task<ApiResult<UpdateRoomResponse, UpdateRoomError>> UpdateRoomAsResult(UpdateRoomOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRoomError>` — **Case A (typed)**
- **Error accessors**: `TryGetIvschatValidationException([NotNullWhen(true)] out IvschatValidationException? value)` [400] · `TryGetIvschatAccessDeniedException([NotNullWhen(true)] out IvschatAccessDeniedException? value)` [403] · `TryGetIvschatResourceNotFoundException([NotNullWhen(true)] out IvschatResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRoomOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/UpdateRoomOperationRequest.cs` |
| `UpdateRoomRequest` | `src/AmazonInteractiveVideoService/Models/UpdateRoomRequest.cs` |
| `UpdateRoomResponse` | `src/AmazonInteractiveVideoService/Models/UpdateRoomResponse.cs` |
| `UpdateRoomError` | `src/AmazonInteractiveVideoService/Errors/UpdateRoomError.cs` |
| `IvschatValidationException` | `src/AmazonInteractiveVideoService/Models/IvschatValidationException.cs` |
| `IvschatAccessDeniedException` | `src/AmazonInteractiveVideoService/Models/IvschatAccessDeniedException.cs` |
| `IvschatResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/IvschatResourceNotFoundException.cs` |

### UpdateStage

- **Server group**: `DefaultAmazonInteractiveVideoServiceOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateStage(UpdateStageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateStageResponse`
- **Result**: `Task<ApiResult<UpdateStageResponse, UpdateStageError>> UpdateStageAsResult(UpdateStageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateStageError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateStageOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Operations/UpdateStageOperationRequest.cs` |
| `UpdateStageRequest` | `src/AmazonInteractiveVideoService/Models/UpdateStageRequest.cs` |
| `UpdateStageResponse` | `src/AmazonInteractiveVideoService/Models/UpdateStageResponse.cs` |
| `UpdateStageError` | `src/AmazonInteractiveVideoService/Errors/UpdateStageError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |

