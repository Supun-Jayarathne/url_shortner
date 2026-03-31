---
stepsCompleted: ["Initialization", "Project Discovery", "Product Vision Discovery", "Executive Summary Generation", "Success Criteria Definition", "User Journey Mapping", "Domain-Specific Requirements", "Innovation Discovery", "Project-Type Deep Dive", "Scoping Exercise", "Functional Requirements Synthesis", "Non-Functional Requirements", "Document Polish"]
inputDocuments: 
  - "_bmad-output/planning-artifacts/product-brief-url_shortner.md"
  - "_bmad-output/planning-artifacts/research/market-competitor-scale-2026-03-30.md"
  - "_bmad-output/brainstorming/brainstorming-session-2026-03-30-2104.md"
workflowType: 'prd'
documentCounts:
  briefCount: 1
  researchCount: 1
  brainstormingCount: 1
  projectDocsCount: 0
classification:
  projectType: "api_backend + saas_b2b"
  domain: "general (Enterprise Infrastructure & Security)"
  complexity: "high"
  projectContext: "greenfield"
---

# Product Requirements Document: url_shortner

**Author:** Supun
**Date:** 2026-03-30
**Status:** Polished Draft

## Executive Summary

The **url_shortner** project is a high-performance, enterprise-grade link management system engineered to handle **10M+ requests per day** with a **sub-50ms redirect latency (p95)**. Moving beyond standard URL shortening, this platform serves as an **Internal Data Sovereignty Engine**, ensuring that 100% of the organization’s sensitive click-stream metadata remains within private network firewalls. 

The project is primarily driven by the immediate requirement for **ISO compliance** and the secure management of highly sensitive **Human Resources (HR)** communications—specifically payroll, benefits, and performance data—where 3rd-party data exposure presents an unacceptable organizational risk.

### What Makes This Special

Unlike commercial SaaS alternatives, this platform is a **Confidentiality Guard** optimized for the enterprise intranet. It leverages a **.NET 8 high-concurrency architecture** to provide near-instant redirects while acting as a **Security Intelligence Layer**. By owning the entire redirection pipeline, the organization unlocks real-time anomaly detection and absolute auditability, transforming simple links into trusted, branded assets that satisfy stringent regulatory and privacy standards.

## Project Classification

- **Project Type:** `api_backend` (Redirect Engine) + `saas_b2b` (Internal Portal)
- **Domain:** `general` (Enterprise Infrastructure & Security)
- **Complexity:** `High` (ISO Compliance + 10M+ req/day Scale)
- **Project Context:** `Greenfield`

## Success Criteria

### User Success
- **HR Trust**: HR and internal stakeholders report **100% security trust** for all sensitive employee communications.
- **Migration**: 100% of internal "sensitive" links (HR, Finance, Legal) migrated to the platform within 6 months.

### Business Success
- **Cost Reduction**: Achieve a **Total Cost of Ownership (TCO)** that is **70-80% lower** than an equivalent high-scale third-party SaaS license.
- **Compliance**: ISO 27001 audit successfully passed with zero findings related to internal redirection and link data residency.

### Technical Success
- **Performance**: Consistently maintain **sub-50ms redirect latency (p95)** at peak load.
- **Reliability**: **99.99% ("four nines") uptime** for the core redirect engine.
- **Throughput**: Redirection throughput of **1M+ req/hour** sustained during stress testing.

## Product Scope & Roadmap

### MVP - Phase 1 (The Guardian)
Focuses on the high-scale core and HR security requirements.
- **High-scale Redirect Engine**: .NET 8 / Minimal APIs / Redis HybridCache.
- **PostgreSQL Persistence**: Sharded data store for link redirection metadata.
- **SSO-Integrated Portal**: Management UI for HR and SecOps users.
- **Compliance Baseline**: Real-time auditing and private-hosted click-stream metadata.
- **Security "Kill Switch"**: Real-time API-driven revocation of short-link tokens.

### Growth - Phase 2 (The Platform)
Expands features and organizational adoption.
- **Advanced Anomaly Detection**: Automated flagging of suspicious redirect pattern spikes.
- **Custom Internal Domains**: Branded shortcut aliases (e.g., `benefits.corp/link`).
- **Self-Service API**: Documentation and portal for automated internal service integration.

### Vision - Phase 3 (Intelligence)
Advanced global traffic and insight optimization.
- **Intelligent Global Routing**: Automated optimization of traffic across multiple data centers.
- **Deep Link Intelligence Hub**: Visualisation of organizational communication trends.

## User Journeys

### Journey 1: Sarah from HR (The Sensitive Sender)
- **Situation**: Sarah is preparing annual performance review links for 5,000 employees and fears a metadata leak.
- **Action**: She logs into the portal via SSO and uploads her secure CSV manifest of employee IDs and destinations.
- **Result**: She sees a real-time **Compliance Badge** confirming 100% data localization. Sarah sends the links with absolute confidence.

### Journey 2: David the Employee (The Link Clicker)
- **Situation**: David receives an internal payroll notification but usually hesitates to click shortened URLs that look like phishing.
- **Action**: He sees a branded `links.yourcorp.com/benefits-2026` URL and recognizes the trusted domain.
- **Result**: The redirect is near-instant (sub-50ms), and he lands safely on the internal portal. David feels protected by the company's professional infrastructure.

### Journey 3: Alex from SecOps (The Silent Guardian)
- **Situation**: Alex monitors the 10M+ daily redirects and receives an alert for a suspicious traffic spike from an unknown internal IP range.
- **Action**: He logs into the **Security Kill Switch** dashboard and identifies the specific token. He revokes the token with one click.
- **Result**: The redirect is instantly killed globally, and the ISO audit log is automatically updated. Alex maintains absolute control over the link surface.

### Journey 4: Mark the Developer (The API Power-User)
- **Situation**: Mark is building an automated onboarding service and needs to generate thousands of links without hitting bottlenecks.
- **Action**: He integrates his service with the **url_shortner API** and runs a stress test of 1M requests.
- **Result**: The engine processes the load with sub-20ms generation latency. Mark finishes ahead of schedule due to the system's reliability.

## Domain-Specific Requirements

### Compliance & Regulatory
- **ISO 27001 Alignment**: Redirection metadata must be stored on internal, sharded PostgreSQL nodes; no 3rd-party exposure is permitted.
- **Data Residency**: Click-stream metadata must remain localized within primary data centers.
- **Audit Logging**: Immutable event logs for all link actions to satisfy internal "Chain of Custody" requirements.

### Technical Constraints
- **Latency Optimization**: Strict **sub-50ms redirect latency (p95)** for the **Main Corporate Network**. Remote/VPN locations target sub-200ms p95.
- **Secret Management**: Mandatory use of the internal secure vault for all credentials; no hardcoded secrets or environment variables.

### Risk Mitigations
- **Internal-Only Exposure**: Portal and redirect engine are strictly non-internet facing.
- **Internal DDoS Protection**: API rate-limiting policies prevent internal service misfire from impacting performance.

## API & Platform Requirements

### Endpoint Specification
- **Link Creation (`POST /links`)**: Secure endpoint for generating tokens with mandatory expiration dates.
- **Link Redirection (`GET /{shortCode}`)**: High-performance, stateless redirection engine.
- **Security Kill Switch (`DELETE /links/{id}`)**: Real-time revocation of any active redirect token.
- **Audit Trail (`GET /audit-logs`)**: Secure retrieval of ISO-compliant event trails.

### RBAC Matrix
- **Payroll Admin**: Full control over payroll links and global audit logs.
- **Standard Department User**: Can only manage links within their authorized department scope.
- **Security Auditor**: Read-only access to audit logs and the anomaly dashboard.

## Functional Requirements

### Link Lifecycle Management
- **FR1**: Users can generate unique short-link tokens for any internal destination URL via the portal or secure API.
- **FR2**: Users can set mandatory expiration dates for any shortened link.
- **FR3**: The system must automatically invalidate tokens once they reach their pre-defined expiration date.
- **FR4**: Authorized administrators can manually revoke any active redirection token in real-time.

### Redirection Engine
- **FR5**: The system must resolve valid tokens and redirect users to the correct internal destination URL within the corporate backbone.
- **FR6**: The engine must handle redirection requests for up to **10M+ daily requests** without degradation.
- **FR7**: The system must handle requests for invalid, revoked, or expired tokens by redirecting to a trusted "Internal Link Error" page.

### Identity & Security
- **FR8**: The system must authenticate all users via the organization’s **Microsoft Entra ID (OIDC)**.
- **FR9**: The system must enforce RBAC to restrict link management capabilities by department.
- **FR10**: The system must capture and store metadata for every redirection event (Timestamp, Origin IP, User Agent).
- **FR11**: The system must ensure all metadata and logs remain strictly within private data centers.

## Non-Functional Requirements

### Performance & Scalability
- **NFR1 (Latency)**: Core redirection engine must achieve **sub-50ms response time (p95)** on the main corporate network.
- **NFR2 (Generation)**: Individual link creation must complete in under **200ms**.
- **NFR3 (Throughput)**: System must support **10M redirects per 24-hour period** and handle peaks of **1M requests per hour**.
- **NFR4 (Uptime)**: Core redirection service must maintain **99.99% ("four nines") availability**.

### Security & Reliability
- **NFR5 (Data Sovereignty)**: 100% of data must reside on organization-managed infrastructure.
- **NFR6 (Encryption)**: All internal traffic must be protected via **TLS 1.3**; database metadata must be encrypted at rest.
- **NFR7 (Fault Tolerance)**: System must fall back to a **"Redis Cache-Only" mode** within 5 seconds if the primary database failover occurs.
- **NFR8 (Observability)**: Real-time telemetry (Latency, Throughput, Errors) must be exported to the internal operations dashboard.
