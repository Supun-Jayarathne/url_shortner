# Story 1.3: Sharded Database Connectivity (EF Core + Citus)

Status: in-progress

<!-- Note: Validation is optional. Run validate-create-story for quality check before dev-story. -->

## Story

As a Developer,
I want to establish sharded persistence connectivity using EF Core and Npgsql,
so that I can begin persisting link metadata across the sharded Citus cluster.

## Acceptance Criteria

1. **Successful Handshake**: The .NET 8 API must successfully connect to the Citus Master node on port `5432` during startup.
2. **Npgsql Setup**: Configure the `UrlShortenerDbContext` using the `Npgsql.EntityFrameworkCore.PostgreSQL` provider.
3. **Distribution Migration**: Create an initial EF Core migration that:
    - Creates the `short_links` table with a `short_code_hash` column.
    - Executes a raw SQL command: `SELECT create_distributed_table('short_links', 'short_code_hash');`.
4. **Sharding Validation**: Verify that the table is distributed by checking the `pg_dist_partition` table after migration.
5. **Kebab-Case Mapping**: EF Core must map entity properties to `snake_case` PostgreSQL columns (e.g., `DestinationUrl` -> `destination_url`) [Source: architecture.md#213].

## Tasks / Subtasks

- [ ] Add NuGet Packages (AC: #2)
  - [ ] `Npgsql.EntityFrameworkCore.PostgreSQL`
  - [ ] `Microsoft.EntityFrameworkCore.Design`
- [ ] Implement DbContext (AC: #2, #5)
  - [ ] Define `UrlShortenerDbContext` in `Infrastructure/Persistence`
  - [ ] Configure `snake_case` naming convention using `UseSnakeCaseNamingConvention()`
- [ ] Define Initial Migration (AC: #3)
  - [ ] Create `short_links` entity with `short_code_hash` as partitioning key
  - [ ] Add raw SQL distribution command to the `Up()` method
- [ ] Configure Connection Management (AC: #1)
  - [ ] Define `Postgres` connection string in `appsettings.json`
  - [ ] Ensure the API waits for Citus Master to be ready (Retry policy)

## Dev Notes

- **Architecture Boundary**: This story implements the "Distributed Persistence" pillar in [Source: architecture.md#23] and the `Infrastructure/Persistence` boundary in [Source: architecture.md#137].
- **Citus Specifics**: Always use the Citus **Master** (port 5432) for DDL operations like `create_distributed_table`.
- **Distribution Key**: The distribution key MUST be `short_code_hash` to ensure linear scale [Source: architecture.md#97].

### Project Structure Notes

- Alignment with unified project structure: All persistence logic must reside in `src/UrlShortener.Api/Infrastructure/Persistence` [Source: architecture.md#137].

### References

- [Source: architecture.md#Decision-1-Sharding-Column]
- [Source: architecture.md#Decision-9-Containerization]
- [Source: epics.md#Story-1.3]

## Dev Agent Record

### Agent Model Used

Antigravity v6.2.2 (Planning Mode)

### Debug Log References

### Completion Notes List

### File List
- src/UrlShortener.Api/Infrastructure/Persistence/UrlShortenerDbContext.cs
- src/UrlShortener.Api/Infrastructure/Persistence/Migrations/
- src/UrlShortener.Api/appsettings.json
