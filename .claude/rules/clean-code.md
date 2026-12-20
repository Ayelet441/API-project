# Clean code

All code written or changed in this repo must be clean code:
- **Names**: clear, intention-revealing names in English. PascalCase for types, methods and properties; `_camelCase` for private readonly fields; camelCase for locals and parameters. Interface names start with `I` (`IUserService`). Async methods do not get an `Async` suffix (`GetUserById`, not `GetUserByIdAsync`). No abbreviations or one-letter names (except loop indexes).
- **Small and focused**: each method does one thing; each class has one responsibility, and stays in its layer (controller → service → repository).
- **No duplication**: extract repeated logic instead of copying it.
- **No magic values**: no unexplained numbers or strings in the code. Use named constants, enums or configuration (`appsettings.json`) instead, e.g. `const int MinPasswordScore = 2;` rather than a bare `2`.
- **Guard clauses**: return early instead of deep nesting; no redundant checks such as `if (x == null) return null; return x;`.
- **Clear error handling**:
  - Never swallow exceptions with an empty `catch`. Catch only specific exceptions you can handle, and let the rest propagate.
  - Log errors with the injected `ILogger<T>`, including the exception and useful context.
  - Controllers return the matching HTTP status (`NotFound`, `BadRequest`, `Conflict`) with a clear message, and never expose stack traces or internal details to the client.
  - Validate input at the start of a method and fail fast with a clear message.
- **No dead code**: no commented-out code, unused `using` lines, unused variables or leftover template comments.
- **Consistency**: follow the patterns already used in the project. New code should look like it was written by the same person:
  - Same structure in every layer: each entity gets a matching `I<Name>Repository`/`<Name>Repository`, `I<Name>Service`/`<Name>Service` and `<Name>Controller`.
  - Same naming for the same thing everywhere (e.g. always `GetXById`, not `GetX` in one place and `FindX` in another).
  - Same response style in all controllers, and the same formatting, braces and indentation across files.
- **Readonly dependencies**: injected fields are `private readonly`.
- **Comments** explain *why*, not *what*; prefer clearer code over a comment.
- Fix these issues in any code you touch, but don't refactor unrelated files unless asked.
  