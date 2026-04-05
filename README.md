# Meditate

Monorepo layout:

```text
backend/   ASP.NET Core Web API
frontend/  Frontend app
```

## Backend

```bash
cd backend
dotnet run
```

## Secrets

Do not commit real API keys, JWT secrets, or local database passwords.

Use one of these instead:

- environment variables
- .NET user secrets
- local-only config files ignored by Git

For OpenAI, `AiService` checks `OPENAI_API_KEY` first, then `OpenAI:ApiKey` from configuration.
