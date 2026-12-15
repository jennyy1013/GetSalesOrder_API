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

## Validation
- Explain the implementation plan before major changes.
- Implement one feature at a time.
- Build and test after each implementation.
- Explain newly created files.
- Do not modify unrelated code.
- Report errors and unresolved issues.

## Response language
- Always respond to the user in Korean, including explanations, summaries, and follow-up questions. Keep code, identifiers, commands, and file paths in their original form when needed.


https://docs.github.com/en/copilot/concepts/prompting-and-context/custom-instructions?utm_source=chatgpt.com