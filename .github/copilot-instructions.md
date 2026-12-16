# Repository-wide instructions

## Project and architecture
- Use ASP.NET Core Web API for backend operations.
- Use Razor Pages for frontend operations.
- Razor Pages must access backend data through REST APIs.
- Keep controllers and PageModels thin.
- Place business logic in services.

## Change guidance
- Follow SOLID principles.
- Use dependency injection.
- Use async/await for I/O operations.
- Use strongly typed DTOs.
- Enable nullable reference types.
- Use IHttpClientFactory for external API calls.
- Use structured logging.
- Never hardcode credentials or secrets.
- Avoid unnecessary abstractions and complexity.
- Keep method and constructor declarations and calls with fewer than five parameters on one line; format those with five or more parameters across multiple lines.

## Validation
- Explain the implementation plan before major changes.
- Implement one feature at a time.
- Build and test after each implementation.
- Explain newly created files.
- Do not modify unrelated code.
- Report errors and unresolved issues.

