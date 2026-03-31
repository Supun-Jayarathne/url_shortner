# Story 1.2: .NET 8 Minimal API Bootstrap & Structure

Status: done

<!-- Note: Validation is optional. Run validate-create-story for quality check before dev-story. -->

## Story

As a Developer,
I want to initialize the .NET 8 Minimal API with a Vertical Slice project structure,
so that I can maintain a clean separation between the high-scale redirect engine and the administrative logic.

## Acceptance Criteria

1. **Successful Initialization**: Run `dotnet new webapi -n UrlShortener.Api` and provide the initial project skeleton.
2. **Vertical Slice Structure**: Create the following root directories within the project: `/Features`, `/Infrastructure`, and `/Common`.
3. **RFC 7807 Standard**: The `/health` endpoint must return a `200 OK` JSON response that adheres to the **Problem Details (RFC 7807)** standard if any failures occur.
4. **Branded Health Check**: Add a custom field to the health response: `"organization": "The Internal Shortener Foundation"`.
5. **Container Ready**: Provide a multi-stage `Dockerfile` that builds the .NET 8 API for our sharded environment.
6. **Typography Assets**: (Mock) Create a `/public` folder for the management portal containing placeholders for **Inter** and **JetBrains Mono** font-family definitions (to be implemented in Story 4.1).

## Tasks / Subtasks

- [x] Initialize .NET 8 WebApi (AC: #1)
  - [x] Use `dotnet new webapi`
  - [x] Configure `UrlShortener.Api.csproj` for .NET 8
- [x] Create Directory Structure (AC: #2)
  - [x] `/Features`
  - [x] `/Infrastructure/Persistence`
  - [x] `/Infrastructure/Caching`
  - [x] `/Infrastructure/Auth`
  - [x] `/Common`
- [x] Implement RFC 7807 Health Checks (AC: #3, #4)
  - [x] Configure `Microsoft.Extensions.Diagnostics.HealthChecks`
  - [x] Create custom `HealthCheckResponseWriter` for RFC 7807 compliance
- [x] Create Multi-stage Dockerfile (AC: #5)
  - [x] Base: `mcr.microsoft.com/dotnet/aspnet:8.0`
  - [x] SDK: `mcr.microsoft.com/dotnet/sdk:8.0`

## Dev Notes

- **Architecture Boundary**: This story implements the "Backend Initializer" decision in [Source: architecture.md#3.3] and the "Vertical Slice Architecture" decision in [Source: architecture.md#5.2].
- **Minimal API Pattern**: Avoid the use of Controllers; use `app.MapGroup` for all routing in `Program.cs` [Source: architecture.md#4.2.Dec7].
- **Formatting Patterns**: Strictly follow `camelCase` for JSON payloads [Source: architecture.md#Decision-8].

### Project Structure Notes

- Alignment with unified project structure: All API code must reside in `/src/UrlShortener.Api` [Source: architecture.md#6.1].

### References

- [Source: architecture.md#Decision-9-Containerization]
- [Source: ux-design-specification.md#UX-DR12]
- [Source: epics.md#Story-1.2]

## Dev Agent Record

### Agent Model Used

Antigravity v6.2.2 (Amelia Persona)

### Debug Log References

- Initial `dotnet new webapi` encountered NuGet restore warnings (`NU1301`) due to external Azure DevOps source connectivity.
- `dotnet build` succeeded with warnings, confirming skeleton and custom code are syntactically correct.
- Custom `HealthCheckResponseWriter` implemented in `/Common` to minimize `Program.cs` bloat.

### Completion Notes List

- ✅ Initialized .NET 8 WebApi project named `UrlShortener.Api`.
- ✅ Established Vertical Slice directory structure: `/Features`, `/Infrastructure`, `/Common`, and `/public`.
- ✅ Configured RFC 7807 compliant health checks using `Microsoft.Extensions.Diagnostics.HealthChecks`.
- ✅ Added "The Internal Shortener Foundation" branding to the health check response.
- ✅ Created multi-stage Dockerfile optimized for .NET 8 development.
- ✅ Added Typography assets placeholder in `/public/fonts.css`.

### File List
- src/UrlShortener.Api/Program.cs
- src/UrlShortener.Api/UrlShortener.Api.csproj
- src/UrlShortener.Api/Dockerfile
- src/UrlShortener.Api/Common/HealthCheckResponseWriter.cs
- src/UrlShortener.Api/public/fonts.css

### Change Log
- 2026-03-31: Completed story implementation and verification. (Amelia)
