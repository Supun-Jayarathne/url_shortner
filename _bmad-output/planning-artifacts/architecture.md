---
stepsCompleted: [1, 2, 3, 4, 5, 6, 7, 8]
workflowType: 'architecture'
lastStep: 8
status: 'complete'
completedAt: '2026-03-30'
project_name: 'url_shortner'
user_name: 'Supun'
date: '2026-03-30'
---

# Architecture Decision Document

_This document builds collaboratively through step-by-step discovery. Sections are appended as we work through each architectural decision together._

## 1. Architectural Strategy & Context

The **url_shortner** architecture is defined by three primary non-negotiable constraints: **Scale** (10M+ req/day), **Latency** (p95 < 50ms), and **Sovereignty** (Internal data residency).

### Core Technical Pillars

- **High-Concurrency Engine**: .NET 8 Minimal APIs for the lowest possible overhead during redirection.
- **Distributed Persistence**: PostgreSQL with Citus (or application-level sharding) to handle linear growth.
- **Hybrid Caching Strategy**: L1 (In-process) and L2 (Redis) caching to ensure near-zero latency for "hot" links.
- **Secure Identity**: Microsoft Entra ID (OIDC) for all administrative and developer portal access.

## 2. Project Context Analysis

### Requirements Overview

**Functional Requirements:**

- **High-Scale Redirection engine**: Stateless execution capable of handling 10M+ events/day.
- **Administrative Portal**: Secure OIDC-integrated UI for link lifecycle management (CRUD + Custom Expiration).
- **Security Control Center**: Real-time revocation ("Kill Switch") and immutable audit streams for ISO 27001 compliance.
- **Developer API**: Rate-limited REST endpoints for internal service-to-service integration.

**Non-Functional Requirements:**

- **Latency (The 50ms Bar)**: This is the primary driver for our sharding and caching strategy; redirection must avoid unnecessary round-trips.
- **Availability (The "Four Nines")**: Requires a redundant, fault-tolerant infrastructure with a "Redis Cache-Only" fallback mode.
- **Scalability**: Sharded database must support horizontal growth up to 500 million total link records.
- **Data Sovereignty**: Mandatory on-prem/internal hosting; zero external dependency for metadata or identity.

**Scale & Complexity:**

- **Primary domain**: High-Concurrency API Backend + Security Platform.
- **Complexity level**: **High / Enterprise**.
- **Estimated architectural components**: 6–8 (Redirect Engine, Management Portal, Sharded DB Cluster, Redis L1/L2, Secret Vault, Audit Stream, OIDC Provider).

### Technical Constraints & Dependencies

- **Stack**: Unified on .NET 8, PostgreSQL (Citus), and Redis.
- **Identity**: Mandatory Microsoft Entra ID (OIDC) integration.
- **Network**: Strictly non-internet facing; internal corporate backbone only.

### Cross-Cutting Concerns Identified

- **Distributed Consistency**: Maintaining cache coherence across multiple redirect engine nodes during "Kill Switch" events.
- **Tenant Isolation**: Enforcing per-department rate limits and RBAC boundaries (Payroll Admin vs. Standard User).
- **Observability**: Real-time telemetry for p95 monitoring across the sharded landscape.

## 3. Starter Template Evaluation

### Primary Technology Domain

**High-Scale Distributed API & Management Portal** based on the ".NET 8 Vertical Slice" and "Next.js 14/15" architectural pillars.

### Starter Options Considered

1.  **Backend (.NET 8 Minimal API)**:
    - **Option**: `dotnet new webapi` with the `--use-minimal-endpoints` flag.
    - **Rationale**: Minimal APIs provide the lowest request-processing overhead in the .NET ecosystem, which is essential for our sub-50ms p95 targets. We will organize this using a **Vertical Slice Architecture** to keep the redirect logic isolated from the management logic.
2.  **Management Portal (Next.js 14+ / App Router)**:
    - **Option**: `npx create-next-app@latest` with TypeScript and Tailwind CSS.
    - **Rationale**: Provides server-side rendering for the HR portal, easy SSO (OIDC/Entra ID) integration, and the premium "Wow" factor the users expect.
3.  **Infrastructure (Docker Compose Environment)**:
    - **Option**: Custom `docker-compose.yml` utilizing `citusdata/citus:latest` and `redis:7-alpine`.
    - **Rationale**: Mirroring the sharded production environment in local development is non-negotiable for identifying Citus distribution column conflicts during the migration phase.

### Selected Foundations

**Core Decision**: A multi-service containerized stack.
- **Backend Initializer**: `dotnet new webapi -n UrlShortener.Api`
- **Frontend Initializer**: `npx create-next-app@latest portal --typescript --tailwind --eslint`

**Architectural Decisions Provided by Foundations:**
- **Language & Runtime**: C# 12 / .NET 8 (Backend) and TypeScript 5+ (Frontend).
- **Caching Strategy**: `Microsoft.Extensions.Caching.Hybrid` for seamless L1 (In-Process) and L2 (Redis) orchestration.
- **Persistence**: EF Core with the `Npgsql` provider, utilizing manual SQL migrations for Citus `create_distributed_table` commands.
- **Development Experience**: A fully containerized stack allowing for "one-command" startup of the sharded environment.

## 4. Core Architectural Decisions

### Data Architecture

- **Decision 1 (Sharding Column)**: The system will distribute links by **ShortCodeHash** (using `ShortCode` as the partition key) across the Citus cluster. This ensures perfectly even traffic distribution and prevents hot-shard bottlenecks.
- **Decision 2 (Caching Strategy)**: **Write-Through Caching** will be utilized. New short-link tokens are pushed to the Redis HybridCache immediately upon creation to ensure zero-latency on the critical first click for employees.
- **Decision 3 (Audit Storage)**: Redirection events are stored in a dedicated **Time-Partitioned Table** in PostgreSQL, separated from the primary link metadata, to maintain performance as audit volume scales.

### Authentication & Security

- **Decision 4 (Identity Integration)**: Mandatory **OIDC / Microsoft Entra ID** authentication for all portal users.
- **Decision 5 (Developer Auth)**: Internal automated services will authenticate via **OAuth 2.0 Client Credentials**, providing granular audit logs for each service consumer (e.g., Mark's Onboarding Service).
- **Decision 6 (Data Encryption)**: Destination URLs and metadata are encrypted at the **Application Layer** using the .NET 8 Data Protection API, ensuring keys remain within the internal Vault.

### API & Communication Patterns

- Let's talk about `Minimal APIs`. The core redirection engine will use **.NET 8 Minimal APIs** (with no Controller overhead) for the highest possible throughput.
- **Decision 8 (Rate Limiting)**: Per-Department rate limiting enforced via the built-in `Microsoft.AspNetCore.RateLimiting` middleware.
- **Decision 9 (Containerization)**: All services (API, Portal, DB, Redis) are containerized using **Docker** for consistent local and production operation.
- **Decision 10 (Observability)**: Real-time telemetry (p95 latency, error rates) is exported via **OpenTelemetry** to the internal monitoring stack.

## 6. Project Structure & Boundaries

### Complete Project Directory Structure

```text
url-shortener/
├── README.md
├── docker-compose.yml           # Sharded PostgreSQL (Citus) + Redis + API stack
├── .gitignore
├── src/
│   ├── UrlShortener.Api/        # .NET 8 High-Scale Backend
│   │   ├── Program.cs           # Minimal API Entry Point & Route Groups
│   │   ├── UrlShortener.Api.csproj
│   │   ├── appsettings.json
│   │   ├── Features/            # Vertical Slice Feature Folders
│   │   │   ├── Redirection/     # Sub-50ms Redirect Engine logic
│   │   │   │   ├── RedirectEndpoint.cs
│   │   │   │   └── RedirectService.cs
│   │   │   ├── Management/      # HR portal CRUD and Lifecycle logic
│   │   │   │   ├── CreateLink.cs
│   │   │   │   └── DeleteLink.cs
│   │   │   └── Audit/           # ISO 27001 compliance log stream
│   │   ├── Infrastructure/      # Shared Technical Capabilities
│   │   │   ├── Persistence/     # Sharded EF Core context & manual SQL migrations
│   │   │   ├── Caching/         # HybridCache (L1/L2) orchestration
│   │   │   └── Auth/            # OIDC / Microsoft Entra middleware
│   │   └── Common/              # Shared DTOs and internal Utilities
│   │
│   └── portal/                  # Next.js 14+ Management Portal
│       ├── package.json
│       ├── next.config.js
│       ├── src/
│       │   ├── app/             # App Router (Pages & SSO Logic)
│       │   ├── components/      # UI (Tailwind), Forms, and Dashboards
│       │   ├── lib/             # Typed API Clients (Mark’s API layer)
│       │   └── hooks/           # Reusable React hooks for portal state
│       └── public/              # Branded organizational assets
│
└── tests/
    ├── UrlShortener.Api.Tests/  # XUnit Unit & Persistence Integration tests
    └── portal.e2e/              # Playwright E2E tests for Sarah's portal
```

### Architectural Boundaries

- **Performance Isolation**: The `Features/Redirection` slice is optimized for throughput and must NOT depend on complex business logic or cross-shard joins from the management portal.
- **Data Residency Boundary**: All sharding DDL and Citus-specific logic is encapsulated within `Infrastructure/Persistence`. Feature slices are agnostic of the physical distribution.
- **Identity Boundary**: All internal portal actions are protected by **Microsoft Entra ID (OIDC)**, while service-to-service automation (Mark’s tools) leverages **OAuth 2.0 Client Credentials**.

### Requirements to Structure Mapping

- **p95 Latency (NFR1)**: Guaranteed by the `Features/Redirection` path utilizing `Infrastructure/Caching`.
- **ISO Audit Trail (FR20)**: Captured consistently by the `Infrastructure/Persistence` audit logging interceptor.
- **Kill Switch (FR4)**: Triggered by `Features/Management/DeleteLink.cs` which synchronously broadcasts invalidation via the `Caching/` layer.

## 7. Architecture Validation Results

### Coherence Validation ✅

- **Decision Compatibility**: .NET 8 Minimal APIs and Citus Sharding are perfectly aligned for horizontal scale. The integration of `HybridCache` bridges the latency gap between memory and distributed storage without manual orchestration.
- **Pattern Consistency**: The **Vertical Slice** architecture ensures that our high-throughput "Redirection" path remains physically and logically isolated from the administrative CRUD operations.

### Requirements Coverage Validation ✅

- **10M+ Daily Requests**: Supported by the `ShortCodeHash` distribution strategy in Citus and the built-in cache-stampede protection of `HybridCache`.
- **Sub-50ms p95 Latency**: Minimal API request pipeline + Layer 1 (In-Memory) caching ensures near-instant resolution for hot links.
- **ISO 27001 Compliance**: Guaranteed via internal data residency (no external SaaS) and immutable PostgreSQL audit logging interceptors.

### Implementation Readiness Validation ✅

- **Decision Completeness**: All 10 core architectural decisions are documented with clear versions and rationales.
- **Structure Completeness**: The comprehensive project tree defines the physical boundaries and prevents agent implementation conflicts.

### Gap Analysis Results

- **Critical Gaps**: **None identified.** All blocking decisions have been resolved.
- **Recommendation**: During Phase 1, the `docker-compose` setup must be the first priority to validate the Citus sharding-key mapping before any business logic is implemented.

### Architecture Readiness Assessment

**Overall Status**: **READY FOR IMPLEMENTATION**
**Confidence Level**: **High**. The stack is stateless, stateless-optimized, and specifically designed for high-concurrency internal infrastructure.

### Implementation Handoff

**AI Agent Guidelines:**

- Follow all architectural decisions exactly as documented.
- Use implementation patterns consistently across all components.
- Respect project structure and boundaries.
- Refer to this document for all architectural questions.

**First Implementation Priority:**
Initialize the sharded environment using Docker Compose: `docker-compose up -d`.

## 5. Implementation Patterns & Consistency Rules

### Naming Patterns

- **Database Naming**: `snake_case` for all tables and columns (e.g., `short_links`, `destination_url`). This is the native standard for PostgreSQL and ensures Citus compatibility.
- **API Naming**: `kebab-case` for URLs (e.g., `/api/v1/link-management`). All JSON payloads must strictly use `camelCase`.
- **Code Naming**: Standard .NET conventions: `PascalCase` for Classes/Interfaces/Methods and `camelCase` for local variables and private fields.

### Structure Patterns

- **Vertical Slice Architecture**: We will organize code by **Feature**, not by technical type. This keeps the high-scale "Redirect Engine" code physically separated from the "Management Portal" code.
  - `Features/Redirection/` (The high-concurrency engine)
  - `Features/Management/` (The CRUD/Admin logic)
- **Shared Infrastructure**: Core logic like `HybridCache` orchestration and `OIDC` middleware lives in a dedicated `/Infrastructure` layer.

### Format Patterns

- **API Response Wrapper**: Success responses will be wrapped in a `{ "data": ... }` object. Errors will strictly follow the **RFC 7807 (Problem Details)** standard to avoid leaking stack traces while remaining machine-readable.
- **DateTime Standard**: All timestamps must be in **UTC ISO 8601** format (`YYYY-MM-DDTHH:mm:ssZ`).

### Process Patterns

- **Validation**: Every incoming request must be validated using **FluentValidation** before it reaches the feature logic.
- **Error Handling**: A centralized Middleware will handle all unhandled exceptions, logging a unique `CorrelationID` for SecOps while returning a generic "Internal Error" to the user.

### Enforcement Guidelines

**All AI Agents MUST:**

- Use `Vertical Slice Architecture` for all new features.
- Adhere to `snake_case` in migrations and `camelCase` in API DTOs.
- Implement `RFC 7807` for all error responses.
