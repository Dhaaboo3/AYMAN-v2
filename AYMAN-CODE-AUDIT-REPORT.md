# AYMAN code-audit and repair notes

Audit input: `AYMAN-master (1).zip` supplied by the user.

## Repairs applied

1. **Provider registration**
   - `AddAymanProviders` now registers each provider only when its required configuration values are present.
   - A missing key no longer prevents the entire application from starting.
   - Expected configuration keys:
     - `Groq:ApiKey`
     - `Gemini:ApiKey`
     - `OpenRouter:ApiKey`
     - `Nvidia:ApiKey`
     - `Cloudflare:AccountId`
     - `Cloudflare:ApiToken`

2. **Provider availability meaning**
   - `AiProviderRegistry` lists registered/configured providers.
   - `IsAvailable` means configured and registered; it is not a live network-health check.

3. **Gemini request handling**
   - System instructions are passed through Gemini's `SystemInstruction` configuration.
   - Request temperature and maximum output tokens are passed to the SDK.
   - The request cancellation token is forwarded to `GenerateContentAsync`.
   - Assistant history entries are labelled as model turns in the text context.

4. **Fallback model selection**
   - When a selected provider fails and AYMAN falls back to Groq, the original provider's model override is cleared so Groq uses its own configured model.

5. **Retry handling**
   - Retry classification now includes HTTP 408 and HTTP 500 in addition to 429, 502, 503, and 504.

6. **Console chat consistency and shutdown**
   - A user message already saved to SQL Server is also retained in the current in-memory history when generation fails.
   - The `quit` command now exits through the normal application flow instead of calling `Environment.Exit`, allowing scoped services to be disposed.

## Checks performed

- Inspected the source files in all four projects.
- Confirmed all four project files target `net11.0`.
- Confirmed the project XML files are well-formed.
- Checked the supplied snapshot for obvious API-key patterns; none were detected by a basic scan.
- Reviewed the EF Core context, migration, and model snapshot for visible model-shape consistency.

## Not verified in this environment

The .NET CLI/SDK is not installed in the audit environment. Therefore `dotnet restore`, `dotnet build`, database migration execution, and live provider API calls were **not run**. This ZIP contains static-review repairs, not a claim of a successful compile or live API test.

## Existing scope limitations (not new features)

- Vision, image input, voice, and Windows computer control are not implemented as complete features in this snapshot.
- `NvidiaNemotronSuperVlProvider` currently uses the shared text-only OpenAI-compatible message builder; the model name alone does not make the provider accept image input.
- `AYMAN.Brain.Test` is a console test harness, not an automated unit-test suite.
- Database behavior still requires testing against the user's SQL Server instance and existing User Secrets.
