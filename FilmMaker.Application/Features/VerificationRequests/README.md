# Verification Request Use Cases

This folder contains Application-layer use cases for user verification workflows.

Controllers must stay thin. They should receive HTTP requests, convert uploaded `IFormFile` values to Application `AssetFile` values when needed, call these use cases, and translate `ApplicationResult<T>` into HTTP responses.

All Verification Request endpoints must return a clear `message` in success and failure responses.

## Current Use Cases

### Submit Verification Request

Path:

- `Submit\SubmitVerificationRequestUseCase.cs`

Responsibilities:

- Read the current authenticated user through `ICurrentUserService`.
- Never accept `UserId` from the request.
- Reject inactive or missing current users.
- Reject Admin submission because Admin users review verification requests.
- Reject submission when the current user is already verified.
- Reject duplicate active `Pending` verification requests for the current user.
- Accept identity document and IBAN document uploads through Application `AssetFile`.
- Validate uploaded documents are not empty.
- Validate uploaded documents are PDF, JPG, PNG, or WebP.
- Validate uploaded documents do not exceed 5 MB.
- Save uploaded documents through `IAssetFileStorage`.
- Store returned paths in `VerificationRequests.IdentityDocumentUrl` and `VerificationRequests.IbanDocumentUrl`.
- Create a `VerificationRequest` with `Status = Pending`.

## Architecture Rule

Verification business logic belongs here, not in `VerificationRequestsController`.

The controller should not:

- Query EF Core directly.
- Create `VerificationRequest` entities directly.
- Save uploaded files directly.
- Save database changes directly.

Those responsibilities belong to Application use cases.
