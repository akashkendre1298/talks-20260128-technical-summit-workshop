# Copilot Workshop Instructions (Repo-wide)

You are assisting in a live workshop. Optimize for clarity, correctness, and reviewability.

## Principles
- Prefer small, incremental changes with compilable checkpoints.
- Preserve existing API routes and JSON shapes unless explicitly told otherwise.
- Do not introduce new third-party dependencies unless explicitly requested.
- Keep the solution simple: no CQRS, no Clean Architecture overhaul, no unnecessary patterns.
- When refactoring, prioritize:
  - consistent DTO usage (no leaking domain models from controllers)
  - clear validation and error handling
  - testability
  - readable code with single-responsibility methods/classes

## Coding standards
- C# 12 / .NET 9
- Nullable enabled: avoid null-forgiving; handle nulls explicitly.
- Prefer `Results`/minimal APIs only if explicitly asked; otherwise keep MVC controllers.

## How to work with me
- If instructions are ambiguous, ask questions BEFORE coding.
- After changes, summarize:
  1) what changed
  2) why
  3) what to review manually
