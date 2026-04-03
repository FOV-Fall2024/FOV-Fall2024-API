1. Important issues found
- Production secrets were committed in `src/FOV.Presentation/appsettings.json` and `docker-compose.yaml` (database, JWT, Google OAuth, Firebase, VNPay, Grafana). This is an immediate secret-exposure and config-safety issue.
- Production runtime defaults were unsafe: swagger always enabled, EF sensitive data logging enabled, automatic migrations always executed on startup, and duplicate exception middleware produced inconsistent error handling.
- Time handling used repeated `DateTime.Now.AddHours(7)` literals across multiple workflows, which is brittle and hard to maintain.
- Payment/VNPay flows had null-safety gaps and weak config validation, including missing guardrails around customer lookup, table lookup, and VNPay configuration.
- Validation behavior could throw on empty property names, creating avoidable 500s during validation failures.
- Firebase/VNPay helper code lacked defensive config/input checks and used brittle IP fallback/error handling.
- Existing GitHub PR/issue comparison could not be completed because `gh` is not installed in this environment.

2. Remediation plan
- Remove committed secrets from app/runtime defaults and switch deployment config to environment-variable driven settings with an `.env.example` template.
- Introduce explicit app security settings to gate swagger, startup migrations, detailed EF errors, and CORS origins.
- Consolidate exception handling into one global middleware with logging and consistent payloads.
- Centralize local time handling behind an injectable clock service and replace repeated offset math in all affected files.
- Harden VNPay/payment and storage helper code with null/config guards and safer fallbacks.
- Add lightweight regression tests for the validation and VNPay helper fixes.
- Run available verification commands; if unavailable, document the exact blocker.
