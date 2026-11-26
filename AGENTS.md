# AGENTS.md — working in this repo

Read this before changing anything. The user of this repo is a
developer deploying a minimal ASP.NET Core 11 starter on Railway;
keep it runnable, minimal, and honest.

## Stack (pinned — do not bump majors casually)

.NET **11.0.0** (digest pinned, via
`mcr.microsoft.com/dotnet/aspnet:11.0.0@sha256:ca396ece…` in the
Dockerfile) + C# **15** (default for `net11.0`, no `LangVersion`
needed) + ASP.NET Core OpenAPI **11.0.0**
(`Microsoft.AspNetCore.OpenApi`). Build SDK **11.0.100**
(digest pinned). Versions verified 2026-11-26 — Microsoft Learn
for C# 15, the MCR registry tag list for both images; see README
"Stack & versions". No database, no auth scaffolding, no billing,
no frontend: this is an API-only starter.

## The one rule that matters

**Never fake a capability.** `/health` reports the REAL app
status. The `/union/{n}` endpoint uses a REAL C# 15 union type
(`public union LookupResult(Found, NotFound)`); if the union
syntax ever fails to compile, that is a build failure to fix,
never a reason to drop the endpoint for a plain if/else. The
README says plainly what is still untested (live Railway deploy,
first-day cost) and those notes stay until a real Railway deploy
actually passes.

## Why this template exists

No Railway template covers .NET 11. Checked live 2026-11-26:
the nearest starters are .NET 8 Web API (177 deploys, .NET 8
EOL 10 Nov 2026), ASP.NET Minimal API (.NET 9, EOL), and Minimal
API .NET 10 (unpinned, unverified). .NET 8 and 9 both reached
end of support on 10 Nov 2026, the day .NET 11 shipped. This
template is the minimal starting point for .NET 11: one demo
endpoint per feature, healthcheck, zero required env vars at
deploy. .NET 11 is STS (supported to 14 Nov 2028); .NET 10
stays the LTS safe default — the README says so plainly.

## Layout

- `Dotnet11Starter.csproj` — `net11.0`, Nullable + ImplicitUsings
  enabled, one package reference (`Microsoft.AspNetCore.OpenApi`
  11.0.0).
- `Program.cs` — top-level statements. Reads Railway's `PORT`
  at runtime and calls `UseUrls($"http://*:{port}")` (default
  8080). Endpoints: `GET /`, `GET /health`, `GET /union/{n}`
  (union demo, exhaustive switch), `MapOpenApi()` at
  `/openapi/v1.json`. Type declarations (the two record cases
  and the union) sit after the top-level statements, as C#
  requires.
- `Dockerfile` — multi-stage. Build stage: SDK 11.0.100
  (digest pinned), restore + publish. Runtime stage: ASP.NET
  11.0.0 (digest pinned), runs as the non-root `app` user,
  `EXPOSE 8080`, `ENTRYPOINT ["dotnet", "Dotnet11Starter.dll"]`.
  No `ENV ASPNETCORE_URLS` anywhere: baking it in would silently
  bake in 8080 at build time and ignore Railway's injected PORT.
- `railway/railway-template.json` — transcription of the exact
  Template Composer settings. Railway does NOT read it
  automatically.
- `.dockerignore` / `.gitignore` — keep `bin/` and `obj/` out
  of the build context and the repo.

## Commands

```bash
export PATH="$HOME/dotnet:$PATH"   # .NET 11 SDK 11.0.100, installed via dotnet-install
dotnet build
PORT=8080 dotnet run
curl http://localhost:8080/
curl http://localhost:8080/health
curl http://localhost:8080/union/5
curl http://localhost:8080/union/0
curl http://localhost:8080/openapi/v1.json
```

## Do / Don't

- DO re-verify a version on the MCR registry before pinning
  it, and update the README version table in the same change.
- DO run `dotnet build` after changes and fix real errors. Do
  not claim a test passes if it did not. Do not claim a flow
  works from a status code alone — check the response body.
- DO keep the repo secret-free. There are no secrets in this
  repo at all: the template has zero variables.
- DON'T add a feature that needs a new env var without
  documenting it in the README and the template spec.
- DON'T bake `ASPNETCORE_URLS` into the Dockerfile. The app
  reads `PORT` at runtime; that is the whole point.
- DON'T claim the Railway deploy works. No Railway deploy has
  happened from this repo; the README says so plainly.
- DON'T push, deploy, or publish from here. This repo is
  prepared locally; pushing and Railway template creation are
  separate, human-approved steps.

## Railway notes

- One service, the app, built from the repo Dockerfile. The
  Dockerfile is the .NET pin: Railway builds the exact
  `aspnet:11.0.0` image. If that tag ever disappears from MCR,
  the build fails loudly instead of silently using a different
  .NET — that is the intended behaviour.
- Pin the HTTP proxy to application port 8080 in the Composer.
  Never leave the port to deploy-time auto-detection: on the
  hardened Laravel template it picked the wrong port and every
  request 502d.
- Healthcheck path is `/health`.
- Monthly patch watch: .NET ships monthly patches. Bump the
  digest pins at each 11.0.x release and re-run the live test
  before publishing the new pin.
