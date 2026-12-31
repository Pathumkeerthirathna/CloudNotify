# CloudNotify — System Architecture

## 1. Purpose

This document describes the current logical architecture of CloudNotify and separates implemented components from planned infrastructure.

CloudNotify is an evolving multi-channel notification API built with .NET 10, ASP.NET Core, Entity Framework Core and SQL Server. The project is also used to explore reliable data processing and cloud-native engineering practices.

> **Status note:** This document records the architecture known to be implemented at this stage. Planned components are explicitly labelled and must not be treated as deployed features.

## 2. Architectural style

The solution is organized into projects that separate domain logic, application concerns, API entry points and infrastructure concerns.

- **Domain:** business concepts, aggregates, value objects and domain invariants.
- **Application:** use cases and orchestration of application workflows.
- **API:** HTTP entry point and request/response handling.
- **Infrastructure:** persistence and integrations with external technical services.
- **Tests:** automated verification of domain and application behaviour.

The exact dependency direction and responsibilities should continue to be enforced as the implementation evolves. Domain rules should not depend on SQL Server, HTTP, RabbitMQ or other infrastructure technologies.

## 3. Current logical architecture

```mermaid
flowchart TB
    Client[API Client]
    API[CloudNotify.Api]
    APP[CloudNotify.Application]
    DOMAIN[CloudNotify.Domain]
    INFRA[CloudNotify.Infrastructure]
    DB[(SQL Server)]

    Client --> API
    API --> APP
    APP --> DOMAIN
    APP --> INFRA
    INFRA --> DB
```

This is a logical view of the solution, not a deployment diagram. Update the diagram if the actual project references or request flow differ.

## 4. Domain model

The notification domain currently includes a `Notification` aggregate with concepts including:

- Tenant identifier
- Notification channel
- Recipient
- Subject and message
- Notification status
- Retry count and maximum retries
- Creation and sent timestamps
- Idempotency key

Recipient information is represented by dedicated value objects:

- `EmailAddress`
- `PhoneNumber`
- `PushDeviceToken`

These value objects centralize recipient-specific validation rather than spreading it across API endpoints.

The notification channel currently includes Email, SMS and Push values.

## 5. Persistence and data integrity

Entity Framework Core is used for persistence with SQL Server.

Known persistence decisions include:

- A unique tenant-scoped notification idempotency index using `TenantId` and `IdempotencyKey`.
- An idempotency record persistence model.
- SQL Server `RowVersion` concurrency-token configuration for notifications.
- EF Core migrations to manage database schema changes.

Database constraints are important safeguards: application-level checks alone cannot reliably prevent duplicate records when requests arrive concurrently.

## 6. Request idempotency

Idempotency is treated primarily as an API request-processing concern. A client-provided idempotency key identifies a logical operation so a retry can be recognized rather than processed as a new operation.

The implementation includes idempotency key support, request-hash considerations and database uniqueness enforcement. The request-processing flow and stored response behaviour should be documented here in more detail once the final API contract is settled.

## 7. Planned architecture extensions

The following are learning and implementation roadmap items, not claims of current deployment:

| Component | Intended responsibility | Status |
|---|---|---|
| RabbitMQ | Asynchronous notification work distribution | Planned |
| Redis | Distributed cache where appropriate | Planned |
| Multiple API replicas | Horizontal application scaling | Planned |
| NGINX / Envoy | Reverse proxy and traffic distribution | Planned |
| Kubernetes | Container orchestration | Planned |
| KEDA | Event-driven autoscaling | Planned |
| Dapr | Distributed application building blocks | Planned |
| Azure Container Apps | Managed cloud deployment | Planned |

## 8. Architecture decisions to keep reviewing

As the system grows, document important decisions and trade-offs, including:

- Whether notification delivery is synchronous or asynchronous.
- How messages are claimed, retried and dead-lettered.
- How duplicate delivery is prevented or made safe.
- How tenant isolation is enforced.
- How secrets and provider credentials are stored.
- How health checks, telemetry and failure handling work.
- Which state must be shared between application replicas.

## 9. Keeping this document accurate

Update this document whenever the real solution structure, project dependencies, request flow or implemented infrastructure changes. Keep planned components clearly labelled until they have been implemented and tested.
