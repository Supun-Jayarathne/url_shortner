# Story 1.1: Sharded Infrastructure Setup

Status: done

<!-- Note: Validation is optional. Run validate-create-story for quality check before dev-story. -->

## Story

As a Developer,
I want to spin up a local sharded environment using Citus (PostgreSQL) and Redis,
so that I can develop and test the URL shortener's linear scaling logic on my local machine.

## Acceptance Criteria

1. **Successful Boot**: Running `docker-compose up -d` must start all required containers (Citus Master, Citus Worker, and Redis 7) without error.
2. **Citus Master/Worker Handshake**: The Citus Master node must acknowledge the Worker node in its sharded cluster metadata (verified via `SELECT * FROM master_get_active_worker_nodes()`).
3. **Redis Connectivity**: The Redis instance must be reachable on port `6379` from the local host and other containers in the network.
4. **Data Sovereignty Ready**: The environment must be self-contained; no external cloud dependencies or internet fallback for persistence.
5. **Standard Ports**: All services should map to their standard ports (Citus: 5432, Redis: 6379) to align with convention.

## Tasks / Subtasks

- [x] Create Root `docker-compose.yml` (AC: #1)
  - [x] Define `citus_master` using `citusdata/citus:latest`
  - [x] Define `citus_worker` (depends on master)
  - [x] Define `redis` using `redis:7-alpine`
- [x] Implement Health Checks (AC: #1, #2)
  - [x] Add `pg_isready` check to Citus master
  - [x] Ensure worker health-checks against master
- [x] Network Configuration (AC: #3)
  - [x] Create a dedicated `url-shortener-net` internal bridge
  - [x] Assign static container names for internal resolution
- [x] Volume Persistence (AC: #4)
  - [x] Define named volumes for Citus data blocks
  - [x] (Optional) Define volume for Redis persistence

## Dev Notes

- **Architecture Boundary**: This story establishes the "Infrastructure" layer described in [Source: architecture.md#7].
- **Naming Patterns**: All container services must be lower-case (e.g., `db-master`, `db-worker-1`).
- **Starter Template**: Follow the "Multi-service containerized stack" decision in [Source: architecture.md#3.3].

### Project Structure Notes

- Alignment with unified project structure: The `docker-compose.yml` MUST reside in the project root [Source: architecture.md#6.1].

### References

- [Source: architecture.md#Decision-9-Containerization]
- [Source: epics.md#Story-1.1]

## Dev Agent Record

### Agent Model Used

Antigravity v6.2.2 (Amelia Persona)

### Debug Log References

- Encountered Docker Desktop context error (desktop-windows context in ERROR). Resolved by switching/restarting context (user action).
- Encountered Citus Master node failure due to PGDATA requirement in newer images. Resolved by setting `PGDATA` to a subdirectory.
- Manual worker registration performed via `SELECT citus_add_node('db-worker-1', 5432)`.

### Completion Notes List

- ✅ Successfully provisioned Citus sharded cluster with 1 master and 1 worker node.
- ✅ Verified worker registration via `master_get_active_worker_nodes()`.
- ✅ Successfully provisioned Redis 7 (Alpine) with persistence.
- ✅ Implemented automated health checks for all services.
- ✅ Configured dedicated bridge network for container isolation.

### File List
- docker-compose.yml

### Change Log
- 2026-03-31: Completed story implementation and verification. (Amelia)
