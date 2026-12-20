# Workflow Responsibility Matrix

Status: **Initial incomplete matrix. Update only after implementation and experiments.**

| Workflow | Primary responsibility | Trigger events | Permissions | Tools | Inputs | Outputs | Failure conditions | Policy | Security / cost notes |
|---|---|---|---|---|---|---|---|---|---|
| Integration CI | Restore, compile, and run baseline tests | TBD | TBD | .NET SDK | Source and project files | Validation result | Restore/build/test failure | TBD | Fast feedback; no secrets |
| Quality CI | Formatting and static analysis | TBD | TBD | `dotnet format`, .NET analyzers | Solution and `.editorconfig` | Quality result/report | Formatting or analyzer policy failure | TBD | Keep policy actionable |
| Security CI | Dependency and secret-risk checks | TBD | TBD | NuGet audit, Gitleaks; CodeQL if eligible | Source, dependency graph | Findings/report | Policy-defined vulnerability or secret finding | TBD | Scheduled checks; least privilege |
| Packaging CI | Produce and validate application publish output | TBD | TBD | `dotnet publish`, artifact action | Trusted source revision | ZIP/publish artifact | Missing or invalid package files | TBD | Avoid publishing untrusted PR code |

## Evidence rule

Do not fill the matrix with assumptions and later describe them as observed results. Mark each decision as proposed, tested, or confirmed, and link it to the relevant experiment.
