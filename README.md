# .NET 11 Starter for Railway

A minimal ASP.NET Core 11 API on Railway. One service, the app alone. No database, no auth, no variables to fill in: deploy and it answers.

## Stack & versions

| Component | Version | Note |
|---|---|---|
| .NET runtime | 11.0.0 | STS, supported to 14 Nov 2028 |
| .NET SDK (build) | 11.0.100 | |
| C# | 15 | Default for `net11.0`; no `LangVersion` needed |
| ASP.NET Core OpenAPI | 11.0.0 | `Microsoft.AspNetCore.OpenApi` |

Both container images are pinned by digest in the Dockerfile (MCR manifest-list digests, verified 2026-11-26 against the live registry):

- Runtime: `mcr.microsoft.com/dotnet/aspnet:11.0.0@sha256:ca396ece3f2a2e62c7a03f1d7d710b8bc7e8c9dea5597d091178d9f5bfca13f0`
- SDK: `mcr.microsoft.com/dotnet/sdk:11.0.100@sha256:2794448a07118a6eaf00f29ab5d2bf44928517ce5ff86505a63a69230374f599`

## Honest positioning

.NET 11 is a Standard Term Support (STS) release: two years of support, same servicing quality as an LTS, shorter runway. **.NET 10 stays the LTS safe default** if you want three years and would rather skip a release. This template is for the latest features, not the safe default. .NET 8 and .NET 9 both reached end of support on 10 Nov 2026, the day .NET 11 shipped — if you are on either, this is a deadline, not a choice.

## What it deploys

One service, the app. No database is bundled: add Postgres as a separate template when you need one. The app is stateless — no volume, nothing persists across redeploys, and any file the app writes is lost on redeploy.

## Zero-input deploy

No variables at all. The Deploy button works with zero interaction. The app reads Railway's `PORT` environment variable at runtime and listens on it (default 8080 locally). The template pins the HTTP proxy to port 8080 in the Composer so deploy-time auto-detection cannot pick a wrong port.

## Endpoints

| Endpoint | Response |
|---|---|
| `GET /` | `{ name: "dotnet-11-starter", version: "11.0.0", status: "ok", timeUtc }` |
| `GET /health` | `{ status: "ok" }` — the Railway healthcheck |
| `GET /union/{n}` | C# 15 union demo: `n > 0` returns 200 `{ outcome: "found", value, message }`; `n <= 0` returns 404 `{ outcome: "not-found", value }` |
| `GET /openapi/v1.json` | OpenAPI 3.2 document (the ASP.NET Core 11 default) |

The `/union/{n}` endpoint is the proof this template actually runs C# 15: it uses a real union type (`public union LookupResult(Found, NotFound)`), and the compiler rejects a `switch` that misses a case. The union syntax is from Microsoft Learn, "What's new in C# 15".

## How PORT works

`Program.cs` reads `PORT` at runtime and calls `UseUrls($"http://*:{port}")`. There is no `ASPNETCORE_URLS` anywhere in the Dockerfile: baking it in would silently bake in 8080 at build time and ignore Railway's injected `PORT`. That is a known trap; this template does not fall into it.

## Extension path

Need a database? Deploy the Postgres template separately and set `DATABASE_URL` on this service, then add EF Core (`Microsoft.EntityFrameworkCore` + `Npgsql.EntityFrameworkCore.PostgreSQL`) and read the connection string from the environment. The database is deliberately not bundled: most deployers of a minimal API starter do not need one, and bundling it would charge every deployer a service they never use.

## Update policy

.NET ships monthly patches. The digest pins are bumped at each 11.0.x patch release, with a fresh live test before the new pin is published. A monthly patch watch tracks releases. The template page states the exact version; if a patch lands and this template still shows the old one, that is a bug, not a plan.

## Local run

```bash
export PATH="$HOME/dotnet:$PATH"
dotnet run
# App listens on http://localhost:8080 (or $PORT when set)
curl http://localhost:8080/
curl http://localhost:8080/health
curl http://localhost:8080/union/5
curl http://localhost:8080/union/0
curl http://localhost:8080/openapi/v1.json
```

## Verification

Local parity test passed 2026-11-26: `dotnet build` clean, app run with `PORT=8080`, all five endpoints probed with real responses, restart test passed (stop, start again, endpoints still answer).

**Live Railway test PASSED 2026-11-26** (fresh zero-input deploy from the unpublished template, project test-dotnet-11, public URL https://app-production-29960d7c.up.railway.app): deploy asked for no input; build clean, no errors or warnings; all five endpoints returned the exact expected bodies — `/` 200 `{"name":"dotnet-11-starter","version":"11.0.0","status":"ok"}`, `/health` 200 `{"status":"ok"}`, `/union/5` 200 found, `/union/0` 404 not-found, `/openapi/v1.json` valid OpenAPI 3.2.0. Restart test passed (endpoints identical after restart). Logs confirm the digest-pinned runtime `aspnet:11.0.0@sha256:ca396ece…` and SDK `11.0.100@sha256:2794448a…`. Test project deleted after verification.

Still untested: first-day cost.
