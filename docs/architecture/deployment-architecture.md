# CloudNotify — Deployment Architecture

## 1. Purpose

This document describes how CloudNotify is intended to run and how its deployment can evolve from a single application instance to a resilient cloud-native deployment.

> **Current status:** The deployment topology below is a roadmap. Do not interpret planned components as already deployed.

## 2. Current development environment

CloudNotify is developed as a .NET 10 solution with an ASP.NET Core API and SQL Server persistence. Docker is part of the project's containerization learning path.

The exact current runtime topology depends on the developer's local configuration. Record the actual Docker Compose services and ports here once they are finalized.

## 3. Target deployment evolution

### Stage A — Initial application deployment

```mermaid
flowchart TB
    Client[API Client]
    API[CloudNotify API]
    DB[(SQL Server)]
    Client --> API
    API --> DB
```

### Stage B — Multiple API instances behind a reverse proxy

```mermaid
flowchart TB
    Client[API Client]
    Proxy[NGINX or Envoy Reverse Proxy]
    API1[CloudNotify API Replica 1]
    API2[CloudNotify API Replica 2]
    API3[CloudNotify API Replica 3]
    DB[(SQL Server)]

    Client --> Proxy
    Proxy --> API1
    Proxy --> API2
    Proxy --> API3
    API1 --> DB
    API2 --> DB
    API3 --> DB
```

This stage is intended to demonstrate request distribution and horizontal application scaling. The API must be designed so that any replica can handle a request; instance-local state must not be relied upon where requests can reach different replicas.

### Stage C — Asynchronous notification processing

```mermaid
flowchart TB
    Client[API Client]
    API[CloudNotify API]
    DB[(SQL Server)]
    MQ[(RabbitMQ)]
    W1[Notification Worker 1]
    W2[Notification Worker 2]
    Provider[External Notification Providers]

    Client --> API
    API --> DB
    API --> MQ
    MQ --> W1
    MQ --> W2
    W1 --> Provider
    W2 --> Provider
```

This is a proposed direction. Message publication, database consistency, duplicate processing, retry policy and dead-letter handling must be designed and tested before describing this as implemented.

### Stage D — Cloud-native orchestration

Kubernetes or Azure Container Apps may be evaluated for managed deployment, replica management, health-based replacement and scaling. KEDA may be evaluated for scaling workers based on queue depth.

Do not claim automatic failover or high availability solely because multiple replicas exist. The database, message broker, network path, secrets, monitoring and external providers also need appropriate availability designs.

## 4. Deployment technologies

| Technology | Intended use | Status |
|---|---|---|
| Docker | Package the API and supporting services into containers | Learning / implementation roadmap |
| NGINX | Reverse proxy and HTTP load balancing | Planned |
| Envoy | Proxy and traffic-management capabilities | Planned |
| RabbitMQ | Distribute asynchronous notification jobs | Planned |
| Redis | Shared cache or other justified distributed state | Planned |
| Kubernetes | Container orchestration and replica management | Planned |
| KEDA | Event-driven autoscaling | Planned |
| Dapr | Distributed application building blocks | Planned |
| Azure Container Apps | Managed container application hosting | Planned |

## 5. Availability and resilience considerations

A production deployment should consider:

- Readiness and liveness health checks.
- Graceful shutdown and request draining.
- Multiple application replicas across failure domains where supported.
- Database backup, restore and failover strategy.
- Message broker durability and availability.
- Safe retry behaviour and idempotent message processing.
- Centralized logs, metrics and distributed tracing.
- Secret management and least-privilege identity.
- Capacity limits, rate limits and dependency timeouts.

## 6. Performance and scaling validation

Before selecting replica counts or autoscaling thresholds, measure:

- Requests per second and concurrent requests.
- p50, p95 and p99 request latency.
- CPU and memory consumption.
- Database connection pool usage.
- SQL query latency and lock waits.
- Queue depth and message processing latency.
- Error rate and dependency availability.

Record test environment, workload, tool, results and date. Avoid publishing performance claims without repeatable measurements.

## 7. Operational configuration

Use environment variables or a secure configuration provider for environment-specific settings. Never commit production connection strings, passwords, signing keys, provider credentials or other secrets.

Document required configuration keys using safe placeholders, not real secret values.

## 8. Update policy

When a deployment stage is implemented, tested and reproducible, update its status and add the actual deployment diagram, configuration instructions and evidence. Remove or revise diagrams that no longer represent the deployed system.
