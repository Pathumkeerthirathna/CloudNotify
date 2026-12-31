# CloudNotify — Database Architecture

## 1. Purpose

This document records the known database design and data-integrity decisions for CloudNotify.

CloudNotify uses Entity Framework Core with Microsoft SQL Server. EF Core migrations are used to evolve the database schema.

> **Accuracy note:** This document records known entities and constraints. It is not a complete ER diagram or a substitute for inspecting the current EF Core model and migrations. Add exact table and column names after confirming them in the code.

## 2. Persistence technology

| Technology | Responsibility |
|---|---|
| Entity Framework Core | Object-relational mapping and database operations |
| Microsoft SQL Server | Relational data storage |
| EF Core Migrations | Versioned schema changes |

## 3. Notification data

The `Notification` aggregate includes the following domain information:

| Property / concept | Purpose |
|---|---|
| ID | Identifies the notification |
| TenantId | Associates the notification with a tenant |
| Channel | Email, SMS or Push |
| Recipient | Validated destination represented by a value object |
| Subject | Notification subject where applicable |
| Message | Notification content |
| Status | Current notification state |
| RetryCount | Number of delivery attempts recorded |
| MaxRetries | Maximum permitted attempts |
| CreatedAt | Creation timestamp |
| SentAt | Successful-send timestamp, when applicable |
| IdempotencyKey | Identifies a logically repeated request |

The exact SQL representation of value objects and enums should be verified against the current EF Core configurations.

## 4. Idempotency and uniqueness

A tenant-scoped unique index is configured for notification idempotency using:

```text
TenantId + IdempotencyKey
```

The purpose is to prevent duplicate notification records for the same tenant and idempotency key at the database level.

The project also includes an idempotency record persistence model. Document its exact columns, status transitions, request-hash rules and response-storage behaviour after verifying the current entity and configuration.

### Why a database constraint matters

Two requests can arrive concurrently and both pass an application-level “does this exist?” check. A unique database constraint provides the final protection against inserting duplicate key combinations.

The application should handle the specific uniqueness violation deliberately. It should not retry every database exception as though it were transient.

## 5. Optimistic concurrency

The notification EF Core configuration uses SQL Server `RowVersion` as a concurrency token.

A row-version token allows EF Core to detect when a row has changed since it was read. If another operation updates the row first, the later update can fail with a concurrency exception rather than silently overwriting the newer value.

The application must define how that conflict is handled—for example, reload and reconcile, return a conflict response, or apply a carefully designed retry where safe.

## 6. Conceptual relationship view

The following is a conceptual view of the known persistence responsibilities, not a confirmed physical ER diagram:

```mermaid
flowchart TB
    Tenant[Tenant]
    Notification[Notification]
    Idempotency[Idempotency Record]

    Tenant -->|tenant-scoped| Notification
    Tenant -->|tenant-scoped| Idempotency
```

Confirm actual foreign keys, table names and cardinalities against the current EF Core model before treating this as the physical database schema.

## 7. Database performance considerations

Potential optimization areas include:

- Indexes aligned with real query filters and sort orders.
- Reviewing execution plans for frequently used queries.
- Avoiding unnecessary tracking for read-only queries.
- Selecting only required columns.
- Pagination for large result sets.
- Appropriate transaction boundaries.
- Monitoring connection pool usage.
- Measuring lock waits and deadlocks.
- Avoiding premature or excessive indexing.

Indexes should be justified by query patterns and measured workload because they also add write and storage costs.

## 8. Backup and high availability roadmap

Database availability is separate from API replica availability. Future evaluation may include:

- Automated backups and tested restore procedures.
- Recovery Point Objective (RPO) and Recovery Time Objective (RTO).
- SQL Server high-availability options such as Always On Availability Groups, where supported by the chosen SQL Server edition and hosting environment.
- Read replicas or other read-scaling approaches where appropriate.

Do not describe replication, clustering or automatic database failover as implemented until configured and tested.

## 9. Schema change workflow

When changing the EF Core model:

1. Update the relevant entity or configuration.
2. Create a descriptive migration.
3. Review the generated migration and SQL implications.
4. Apply it to a development database.
5. Run automated tests.
6. Document any important compatibility or deployment considerations.

Example commands (run with the correct project and startup-project options for the solution):

```bash
dotnet ef migrations add DescribeSchemaChange
dotnet ef database update
dotnet ef migrations list
```

## 10. Keeping this document accurate

Before adding a detailed ER diagram, inspect the current `DbContext`, entity configurations and migrations. Update this document whenever indexes, relationships, concurrency tokens or persistence behaviour change.
