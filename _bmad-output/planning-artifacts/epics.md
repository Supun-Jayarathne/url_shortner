---
stepsCompleted: ["Requirements Extraction", "Epic Design", "Epic Stories Complete", "Final Validation"]
inputDocuments: 
  - "_bmad-output/planning-artifacts/prd.md"
  - "_bmad-output/planning-artifacts/architecture.md"
  - "_bmad-output/planning-artifacts/ux-design-specification.md"
---

# url_shortner - Epic Breakdown

## Overview

This document provides the complete epic and story breakdown for url_shortner, decomposing the requirements from the PRD, UX Design if it exists, and Architecture requirements into implementable stories.

## Requirements Inventory

### Functional Requirements

- **FR1**: Users can generate unique short-link tokens for any internal destination URL via the portal or secure API.
- **FR2**: Users can set mandatory expiration dates for any shortened link.
- **FR3**: The system must automatically invalidate tokens once they reach their pre-defined expiration date.
- **FR4**: Authorized administrators can manually revoke any active redirection token in real-time.
- **FR5**: The system must resolve valid tokens and redirect users to the correct internal destination URL within the corporate backbone.
- **FR6**: The engine must handle redirection requests for up to 10M+ daily requests without degradation.
- **FR7**: The system must handle requests for invalid, revoked, or expired tokens by redirecting to a trusted "Internal Link Error" page.
- **FR8**: The system must authenticate all users via the organization’s Microsoft Entra ID (OIDC).
- **FR9**: The system must enforce RBAC to restrict link management capabilities by department.
- **FR10**: The system must capture and store metadata for every redirection event (Timestamp, Origin IP, User Agent).
- **FR11**: The system must ensure all metadata and logs remain strictly within private data centers.

### Non-Functional Requirements

- **NFR1 (Latency)**: Core redirection engine must achieve sub-50ms response time (p95) on the main corporate network.
- **NFR2 (Generation)**: Individual link creation must complete in under 200ms.
- **NFR3 (Throughput)**: System must support 10M redirects per 24-hour period and handle peaks of 1M requests per hour.
- **NFR4 (Uptime)**: Core redirection service must maintain 99.99% ("four nines") availability.
- **NFR5 (Data Sovereignty)**: 100% of data must reside on organization-managed infrastructure.
- **NFR6 (Encryption)**: All internal traffic must be protected via TLS 1.3; database metadata must be encrypted at rest.
- **NFR7 (Fault Tolerance)**: System must fall back to a "Redis Cache-Only" mode within 5 seconds if the primary database failover occurs.
- **NFR8 (Observability)**: Real-time telemetry (Latency, Throughput, Errors) must be exported to the internal operations dashboard.

### Additional Requirements (Technical & Architecture)

- **Starter Template**: Backend: `.NET 8 Minimal API` (Vertical Slice Architecture), Frontend: `Next.js 14+ / Tailwind / SSO`.
- **Infrastructure**: Containerized sharded environment using `Docker Compose` with `Citus (PostgreSQL)` and `Redis`.
- **Data Model**: Distribution by `ShortCodeHash` in Citus to ensure linear scale.
- **API Standards**: `kebab-case` URLs, `camelCase` JSON, and `RFC 7807 (Problem Details)` for all error responses.
- **Security**: Application-layer encryption for destination URLs using the .NET 8 Data Protection API.
- **Consistency**: Centralized `HybridCache` (L1 in-memory / L2 Redis) for near-instant redirection.
- **Observability**: Export real-time metrics (p95, through-put) via OpenTelemetry protocol.

### UX Design Requirements

- **UX-DR1**: Implement "Pre-flight Validation Badging" in the Fortify Input bar (real-time internal DNS/policy checks).
- **UX-DR2**: Create the "Residency Seal" Badge component (high-visibility shield SVG for data sovereignty).
- **UX-DR3**: Implement "Masked Link Card" with "Secure Reveal" interaction and audit logging of reveals.
- **UX-DR4**: Build the "Spike Observer" mini-sparkline for real-time traffic monitoring in the SecOps portal.
- **UX-DR5**: Apply "The Clean Room" theme: Light mode base with Secure Blue (Primary), Policy Green (Success), and Revoke Red (Destructive).
- **UX-DR6**: Implement "Optimistic Update" pattern for all management actions (Create, Revoke, Edit).
- **UX-DR7**: Develop high-density "Registry Grid" using Shadcn/ui DataTable primitive (TanStack Table).
- **UX-DR8**: Build a "Role-Scoped Command Palette" (Ctrl+K) for rapid navigation across sharded registries.
- **UX-DR9**: Design "Emergency Mobile View" focused on rapid revocation (High hit-zone buttons).
- **UX-DR10**: Ensure WCAG 2.1 AA compliance (ARIA-enhanced badges, keyboard focus rings, dual-signal icons).
- **UX-DR11**: Adhere to the "8px Registry" linear grid for all layout spacing and padding.
- **UX-DR12**: Typography consolidation: Inter for UI/labels, JetBrains Mono for security tokens/shortcodes.
- **UX-DR13**: Create "Trusted Gateway Error Page" for redirected users of revoked/expired tokens.

### FR Coverage Map

- **FR1 (Link Generation)**: Epic 4 - Lifecycle Management
- **FR2 (Expirations)**: Epic 4 - Lifecycle Management
- **FR3 (Auto-Invalidation)**: Epic 4 - Lifecycle Management
- **FR4 (Manual Revocation)**: Epic 5 - Security & Audit
- **FR5 (Redirection)**: Epic 3 - Redirection Engine
- **FR6 (Scale/Concurrency)**: Epic 3 - Redirection Engine
- **FR7 (Error Handling)**: Epic 3 - Redirection Engine
- **FR8 (OIDC Auth)**: Epic 2 - Identity & Access
- **FR9 (RBAC)**: Epic 2 - Identity & Access
- **FR10 (Metadata Capture)**: Epic 3 - Redirection Engine
- **FR11 (Data Residency)**: Epic 1 & Epic 5

## Epic List

### Epic 1: The Sharded Foundation & Core API

*Establish the containerized sharded environment (Citus/PostgreSQL) and the base .NET 8 Minimal API infrastructure.*

- **User Outcome**: Mark (Developer) can spin up a fully sharded environment and see a 'Healthy' status from the API.
- **FRs Covered**: FR11 (Data Residency), Architecture Foundation.

### Story 1.1: Sharded Infrastructure Setup (Docker Compose)

**As a** Developer,
**I want** to spin up a local sharded environment using Citus (PostgreSQL) and Redis,
**So that** I can develop and test the URL shortener's linear scaling logic on my local machine.

**Acceptance Criteria:**

- **Given** a new project directory with a `docker-compose.yml`,
- **When** I run `docker-compose up -d`,
- **Then** a Citus Master node, a Citus Worker node, and a Redis 7 instance must start successfully.
- **And** the Citus Master must acknowledge the Worker node in the sharded cluster metadata.
- **And** the Redis instance must be reachable on port 6379.

### Story 1.2: .NET 8 Minimal API Bootstrap & Structure

**As a** Developer,
**I want** to initialize the .NET 8 Minimal API with a Vertical Slice project structure,
**So that** I can maintain a clean separation between the high-scale redirect engine and the administrative logic.

**Acceptance Criteria:**

- **Given** the `src/` directory,
- **When** I initialize the project via `dotnet new webapi`,
- **Then** the `UrlShortener.Api` project must follow the Vertical Slice pattern with `/Features`, `/Infrastructure`, and `/Common` directories.
- **And** a `/health` endpoint must return a `200 OK` JSON response following the RFC 7807 error pattern if unhealthy.
- **And** a multi-stage `Dockerfile` must be provided for containerized deployment.

### Story 1.3: Sharded Database Connectivity (EF Core + Citus)

**As a** Developer,
**I want** to establish sharded persistence connectivity using EF Core and Npgsql,
**So that** I can begin persisting link metadata across the sharded Citus cluster.

**Acceptance Criteria:**

- **Given** a running Citus cluster from Story 1.1,
- **When** the API starts up,
- **Then** it must successfully connect to the Citus Master node using the sharded connection string.
- **And** I can run an initial migration that creates a `short_links` table.
- **And** the migration must include a raw SQL command to distribute the table using `create_distributed_table('short_links', 'short_code_hash')`.

### Epic 2: Identity & Access Governance

*Integrate Microsoft Entra ID (OIDC) and establish the sharded RBAC boundaries for departments.*

- **User Outcome**: Sarah (HR) and Alex (SecOps) can log into the skeleton portal with their corporate identities and have their roles recognized.
- **FRs Covered**: FR8, FR9.

### Story 2.1: Entra ID (OIDC) Authentication Integration

**As a** User,
**I want** to log into the url_shortner portal using my organization’s Microsoft Entra ID,
**So that** I don't have to manage a separate password for my link management tasks.

**Acceptance Criteria:**

- **Given** a user with a valid organizational account,
- **When** I click the 'Sign In' button on the portal,
- **Then** I am redirected to the official Microsoft Entra ID login page.
- **And** upon successful login, I am redirected back to the URL shortener dashboard with my `Name` and `Email` visible.

### Story 2.2: Department-Based RBAC Enforcement

**As a** Payroll Admin,
**I want** to see and manage only the links belonging to my department,
**So that** I don't accidentally interfere with other departments' sensitive communications.

**Acceptance Criteria:**

- **Given** a logged-in user with a `Department` claim (e.g., 'Payroll'),
- **When** I view the link registry,
- **Then** the API must filter the results to only show links where the `department_id` matches the user's claim.
- **And** any attempt to access a link ID from another department must return a `403 Forbidden` response.

### Story 2.3: Security Auditor 'Read-Only' Role

**As a** Security Auditor,
**I want** to view all system links and audit logs without the ability to create or delete them,
**So that** I can perform ISO-compliant audits without risk of modifying data.

**Acceptance Criteria:**

- **Given** a user with the 'SecurityAuditor' role,
- **When** I view the management portal,
- **Then** the 'Create Link' and 'Revoke' buttons are disabled/hidden.
- **And** any `POST/DELETE` requests to the API from this user must be rejected with a `403 Forbidden`.

### Epic 3: The High-Scale Redirection Engine

*Implement the stateless redirect engine with L1/L2 HybridCaching and sub-50ms resolution.*

- **User Outcome**: David (Employee) can click a `links.internal` URL and land on the destination with zero perceived delay.
- **FRs Covered**: FR5, FR6, FR7, FR10, NFR1, NFR3, NFR4.

### Story 3.1: Stateless Redirection Logic (Minimal API)

**As a** David (Employee),
**I want** to click a simplified internal URL,
**So that** I am redirected to my destination instantly without seeing an intermediate loading page.

**Acceptance Criteria:**

- **Given** a valid and active ShortCode in the database,
- **When** I perform a `GET /{shortCode}` request,
- **Then** the system must return a `302 Found` redirect to the destination URL.
- **And** the processing overhead (excluding network) must be <10ms.

### Story 3.2: HybridCache Orchestration (L1/L2)

**As a** David (Employee),
**I want** high-traffic links to be resolved from memory,
**So that** the redirection engine can handle clusters of thousands of clicks per second without hitting the database.

**Acceptance Criteria:**

- **Given** a frequently clicked link,
- **When** the first redirect occurs, it is cached in both Redis (L2) and the API's local memory (L1).
- **Then** subsequent requests for that ShortCode must be resolved from L1/L2 without a PostgreSQL round-trip.
- **And** the `Microsoft.Extensions.Caching.Hybrid` must handle cache-stampede protection.

### Story 3.3: Silent Metadata Capture (Click-Stream)

**As a** Security Auditor,
**I want** the system to log every redirection event silently,
**So that** we have an internal audit trail of all click-stream metadata without impacting user latency.

**Acceptance Criteria:**

- **Given** a successful redirection,
- **When** the user is redirected,
- **Then** the system must asynchronously capture the `Timestamp`, `Origin IP`, and `User Agent`.
- **And** this data must be queued for sharded persistence in the PostgreSQL audit table.

### Story 3.4: 'Internal Link Error' Trusted Gateway

**As a** David (Employee),
**I want** to see a branded error page if a link is expired or invalid,
**So that** I know I haven't been phished or reached a dead-end.

**Acceptance Criteria:**

- **Given** an invalid, expired, or revoked token,
- **When** I click the link,
- **Then** the system must redirect me to a trusted `links.internal/error` page.
- **And** the page must clearly state the reason for the error (e.g., 'Link Expired') using the organization's branding.

### Epic 4: Link Lifecycle Management (The HR Portal)

*Build the "Clean Room" management UI for bulk link creation, expiration, and metadata management.*

- **User Outcome**: Sarah can paste a payroll URL and see it "Fortify" into a sharded corporate asset with a "Residency Seal."
- **FRs Covered**: FR1, FR2, FR3.
- **UX Requirements**: UX-DR1, UX-DR2, UX-DR5, UX-DR7, UX-DR11, UX-DR12.

### Story 4.1: The "Fortify" Input Bar (Creation)

**As a** Sarah (HR),
**I want** to paste a destination URL and see it "fortify" into a sharded internal asset,
**So that** I feel 100% confident the link is secure and sharded within our private firewalls.

**Acceptance Criteria:**

- **Given** the "Clean Room" dashboard,
- **When** I paste a valid internal destination URL into the Fortify Bar,
- **Then** the UI must show animated **"Trust Ticks"** (UX-DR1) representing background DNS and internal-policy validation.
- **And** upon clicking 'Create', the short-link must be generated, sharded, and displayed with its persistent **"Residency Seal"** (UX-DR2).

### Story 4.2: High-Density Registry Grid (Shadcn/ui)

**As a** Sarah (HR),
**I want** to see a searchable list of all my active links,
**So that** I can monitor link health, manage expirations, and perform bulk actions across my department.

**Acceptance Criteria:**

- **Given** several active links in the system,
- **When** I view the Links Registry,
- **Then** a high-density `DataTable` (UX-DR7) must display the ShortCode, Destination (Masked), Creation Date, and Status.
- **And** I can sort, filter, and search the registry by 'Department', 'Status', or 'ShortCode' with sub-200ms UI latency.

### Story 4.3: Mandatory Expiration & Status Badging

**As a** Sarah (HR),
**I want** to set a mandatory expiration date for every link I create,
**So that** sensitive employee data doesn't remain accessible after a payroll campaign ends.

**Acceptance Criteria:**

- **Given** the link creation flow,
- **When** I define a new link,
- **Then** I must select an expiration date (defaulting to 30 days).
- **And** the system must automatically flag any link expiring within 48 hours with a **"Warning Amber"** status badge in the registry.

### Story 4.4: Bulk Manifest Upload (CSV)

**As a** Sarah (HR),
**I want** to upload a CSV manifest of destinations,
**So that** I don't have to create 5,000 links manually for a massive payroll notification cycle.

**Acceptance Criteria:**

- **Given** a valid CSV manifest file containing destination URLs,
- **When** I drag it into the "Clean Room" portal,
- **Then** the system must perform a bulk sharded write to the Citus cluster.
- **And** the portal must show real-time progress of the sharding/encryption process before providing a downloadable results manifest for Sarah's email campaign.

### Epic 5: Security & Audit Governance

*Implement the "Kill Switch" interaction and the ISO-compliant immutable audit log stream.*

- **User Outcome**: Alex can neutralize a compromised token globally in under 1 second and see the immutable ledger update.
- **FRs Covered**: FR4, FR11.
- **UX Requirements**: UX-DR3, UX-DR4, UX-DR8, UX-DR9, UX-DR10, UX-DR13.

### Story 5.1: The Security "Kill Switch" (Revocation)

**As a** Alex (SecOps),
**I want** to revoke any compromised link token with a single click,
**So that** I can neutralize security threats instantly across all shards and cache layers.

**Acceptance Criteria:**

- **Given** an active short-link token in the system,
- **When** I click the high-impact **'Revoke'** button in the registry grid,
- **Then** the system must invalidate the token in the sharded PostgreSQL database and broadcast a cache-invalidation event.
- **And** the token must redirect to the 'Trusted Gateway Error' page globally in <1 second.

### Story 5.2: Role-Scoped Command Palette (Audit Navigation)

**As a** Security Auditor,
**I want** to use a command palette to quickly search all sharded audit logs,
**So that** I can perform rapid forensic investigations during an ISO 27001 audit.

**Acceptance Criteria:**

- **Given** a logged-in User with 'Auditor' claims,
- **When** I press `Ctrl+K` (UX-DR8),
- **Then** a search modal must appear allowing for fuzzy-filtering by `ShortCode`, `Origin IP`, or `Department`.
- **And** selecting a result must navigate directly to the sharded audit event details page.

### Story 5.3: Immutable Audit Stream (ISO 27001 Compliance)

**As a** Security Auditor,
**I want** the system to maintain an immutable log of all link creation and destruction events,
**So that** I can prove the "Chain of Custody" for sensitive HR links during compliance reviews.

**Acceptance Criteria:**

- **Given** a link lifecycle event (Created, Revoked, Expired),
- **When** the event occurs,
- **Then** a record must be written to the time-partitioned PostgreSQL audit table.
- **And** each record must include the `Actor ID`, `Action Type`, `Timestamp`, and `Shard Index`.

### Story 5.4: The "Spike Observer" (Real-time Telemetry)

**As a** Alex (SecOps),
**I want** to see real-time traffic spikes on the SecOps dashboard,
**So that** I can identify potential bot activity or mass-anomalies before they impact sharded CPU performance.

**Acceptance Criteria:**

- **Given** the SecOps dashboard view,
- **When** traffic flows through the redirect engine,
- **Then** a high-refresh **"Spike Observer"** sparkline (UX-DR4) must update every 5 seconds.
- **And** significant anomalies must trigger a visual alert highlighting the high-risk token.
