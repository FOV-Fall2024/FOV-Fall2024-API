## Summary
Harden Firebase integration adapters, tighten ELK maintenance endpoints, and improve operational error handling for background infrastructure paths.

## Issues found
- Firebase realtime database client construction was duplicated across handlers, increasing drift risk and config validation inconsistencies.
- FCM notification sending lacked payload validation, explicit failure escalation for non-user-fixable upstream errors, and HTTP retry configuration.
- ELK maintenance endpoints were exposed without an authorization guard and without a production kill switch.
- Background workers logged empty error messages on failure/cancellation paths, reducing diagnosability.
- Ingredient repository threw a generic exception for missing units, which reduced correctness and observability.
- Storage upload failures did not emit structured logs before surfacing an application exception.

## Root causes
- Repeated ad-hoc integration setup instead of a shared factory/adapter boundary.
- Missing defensive validation at external API boundaries.
- Operational/test endpoints were left enabled in code without explicit environment/security gating.
- Exception handling favored broad catch blocks with weak log context.
- Some domain/repository paths used placeholder exceptions instead of meaningful argument failures.

## Files changed
- `src/FOV.Infrastructure/Helpers/FirebaseHandler/FirebaseClientFactory.cs`
- `src/FOV.Infrastructure/DependencyInjection.cs`
- `src/FOV.Infrastructure/FCM/CloudMessagingHandlers.cs`
- `src/FOV.Infrastructure/FirebaseDB/FCMTokenHandler.cs`
- `src/FOV.Infrastructure/FirebaseDB/NotificationHandler.cs`
- `src/FOV.Infrastructure/Helpers/FirebaseHelper/StorageHandler.cs`
- `src/FOV.Infrastructure/Repository/Repositories/IngredientRepository.cs`
- `src/FOV.Infrastructure/FOV.Infrastructure.csproj`
- `src/FOV.Presentation/Controllers/V1/TestELkController.cs`
- `src/FOV.Presentation/Infrastructure/BackgroundServer/ScheduleCronJobWorker.cs`
- `src/FOV.Presentation/Infrastructure/BackgroundServer/ScheduleCheckIngredientDailyWorker.cs`
- `src/FOV.Presentation/Infrastructure/DependencyInjection.cs`
- `src/FOV.Presentation/Infrastructure/Settings/AppSecuritySettings.cs`
- `src/FOV.Presentation/appsettings.json`
- `src/FOV.Application.Tests/FirebaseClientFactoryTests.cs`
- `src/FOV.Application.Tests/CloudMessagingHandlersTests.cs`

## Verification steps
- Reviewed repository-wide open and closed PRs/issues to avoid overlapping with existing startup/config/payment/auth hardening work.
- Performed targeted static review of presentation, infrastructure, Firebase/FCM, background worker, and repository layers.
- Added unit tests for Firebase config guardrails and notification input validation.
- Attempted local test execution with `dotnet test src/FOV_BackEnd.sln`, but the environment does not have the `dotnet` CLI installed (`/bin/bash: dotnet: command not found`).

## Remaining risks
- Full compile/test verification is still pending until a .NET SDK-capable environment or CI runner is used.
- Firebase retry logging currently uses simple console output inside the retry policy; this is intentionally lightweight but not as rich as DI-backed structured logging.
- Other controllers may still contain broader design/authorization inconsistencies outside this PR’s unique scope.
