# Repository Instructions

- 2026-07-25: Use `https://api.youversion.com/v1/`, `Accept: application/json`, and `X-YVP-App-Key` for YouVersion requests.
- 2026-07-25: Resolve Verse of the Day through `verse_of_the_days/{dayOfYear}` followed by the encoded Bible passage endpoint; do not restore the retired singular/page API.
- 2026-07-25: Keep Verse of the Day cache keys scoped to the local `YYYY-MM-DD` and Bible ID, and preserve the documented unavailable fallbacks.
- 2026-07-25: Validate contract changes with fake HTTP responses; never place a real YouVersion API key in source or tests.
- 2026-07-25: Keep live endpoint tests in the manual integration project; require `RUN_YOUVERSION_INTEGRATION_TESTS=true` and skip them whenever CI markers are present.
- 2026-07-25: Use `Invoke-YouVersionIntegrationTests.ps1` to load the ignored local `.env` for manually invoked live tests; do not add credentials to test code, CI, or version control.
- 2026-07-25: Treat v1 Bible IDs as integers and require `language_ranges[]` when listing Bibles. Do not reintroduce retired Versions or Bearer-token Highlights endpoints to this app-key client.
- 2026-07-25: Resolve the API key exclusively from the required `YOUVERSION_API_KEY` environment variable.
- 2026-07-25: Keep the root README accurate for every public client operation and retain it as the NuGet package readme through `PackageReadmeFile` and the packed root README item.