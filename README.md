# CloudNotify 🚀
### Cloud-Native Notification Platform

A cloud-native notification platform built with **.NET 10, ASP.NET Core Web API, Domain-Driven Design (DDD), Entity Framework Core, and SQL Server**.

CloudNotify is an engineering project focused on designing reliable, scalable, maintainable, and fault-tolerant notification infrastructure while exploring modern cloud-native and distributed systems architecture.

The project aims to support multiple notification channels, reliable message processing, data integrity, distributed communication, and horizontal scalability.

> **Project Status:** Under Active Development

---

## 🎯 Project Objectives

The primary objectives of CloudNotify are to explore and implement real-world backend engineering and cloud-native concepts:

- Build a maintainable backend using Domain-Driven Design.
- Design a multi-channel notification delivery system.
- Ensure data integrity in concurrent environments.
- Prevent duplicate operations through idempotent request processing.
- Implement reliable failure handling and retry mechanisms.
- Explore asynchronous messaging and distributed processing.
- Introduce caching and performance optimization.
- Design for horizontal scaling and high availability.
- Explore container orchestration and cloud-native deployment.

---

## 🏗️ Architecture Overview

CloudNotify follows a layered architecture inspired by Domain-Driven Design and separation of concerns.

### Solution Structure

```text
CloudNotify/
│
├── CloudNotify.Api/
│   └── API endpoints and application entry point
│
├── CloudNotify.Application/
│   └── Application use cases and business workflows
│
├── CloudNotify.Domain/
│   └── Domain entities, aggregates and value objects
│
├── CloudNotify.Infrastructure/
│   └── Database access and external infrastructure
│
└── CloudNotify.Tests/
    └── Automated tests
```

The architecture separates business rules from infrastructure concerns, making the system easier to maintain, test and extend.

### Architectural Principles

- Domain-Driven Design (DDD)
- Separation of Concerns
- Dependency Injection
- Repository Pattern
- Aggregate-based domain modeling
- Infrastructure abstraction
- Testability and maintainability

---

## 🛠️ Technology Stack

| Technology | Purpose |
|---|---|
| .NET 10 LTS | Backend application platform |
| ASP.NET Core Web API | HTTP API development |
| C# | Primary programming language |
| Entity Framework Core | Object-relational mapping |
| Microsoft SQL Server | Relational database |
| Docker | Containerization and deployment |
| Git | Version control |
| xUnit / .NET testing tools | Automated testing |

### Cloud-Native Technologies – Learning Roadmap

The following technologies are part of the project's planned cloud-native learning and implementation roadmap.

| Technology | Intended purpose |
|---|---|
| RabbitMQ | Asynchronous messaging |
| Redis | Distributed caching |
| Kubernetes | Container orchestration |
| KEDA | Event-driven autoscaling |
| Dapr | Distributed application capabilities |
| Envoy | Proxy and traffic management |
| Azure Container Apps | Managed cloud-native deployment |

---

## 🔔 Notification Domain

CloudNotify is designed around a notification domain that supports different delivery channels.

### Supported Notification Channels

- Email
- SMS
- Push Notifications

### Notification Aggregate

The Notification aggregate encapsulates the notification's business state and relevant properties.

Key properties include:

- Notification ID
- Tenant ID
- Notification Channel
- Recipient
- Subject
- Message
- Notification Status
- Retry Count
- Maximum Retries
- Created At
- Sent At
- Idempotency Key

### Recipient Value Objects

Recipient information is modeled using dedicated value objects:

- `EmailAddress`
- `PhoneNumber`
- `PushDeviceToken`

These value objects encapsulate recipient validation and domain-specific rules.

---

## 🛡️ Data Integrity and Idempotency

Reliable request processing is an important engineering objective of CloudNotify.

### Idempotency

Idempotency helps prevent duplicate operations when clients retry requests because of network failures, timeouts or uncertain responses.

The implementation includes:

- Idempotency key support.
- Tenant-scoped idempotency records.
- Request processing and result tracking.
- Unique database constraints.
- Request hash validation.

A unique database index is configured using:

```text
TenantId + IdempotencyKey
```

This helps prevent duplicate idempotency records for the same tenant and request key.

### Database Concurrency

CloudNotify explores database-level concurrency protection to maintain data consistency when multiple operations attempt to modify the same records.

Current implementation includes:

- SQL Server RowVersion concurrency token configuration.
- Entity Framework Core concurrency handling.
- Database-level unique constraints.
- Explicit data integrity rules.

---

## 🔄 Resilience and Fault Tolerance

CloudNotify is being developed with production-oriented resilience concepts in mind.

The engineering roadmap includes:

| Technique | Purpose |
|---|---|
| Retry | Recover from temporary failures |
| Timeout | Prevent indefinite waiting |
| Circuit Breaker | Prevent repeated calls to unhealthy dependencies |
| Idempotency | Prevent duplicate operations |
| Deadlock Handling | Handle database deadlocks safely |
| Fallback | Provide alternative behavior when dependencies fail |

These techniques will be implemented and evaluated as the application evolves.

---

## 📈 Scalability and Performance Engineering

A major objective is to understand how backend applications behave under increasing workloads.

Planned engineering improvements include:

### Load Balancing
Distribute incoming API requests across multiple application instances.

### Horizontal Scaling
Run multiple instances of CloudNotify to handle increased traffic.

### Distributed Caching
Use Redis to reduce repeated database access for suitable workloads.

### Asynchronous Processing
Explore RabbitMQ and distributed workers for notification delivery.

### Performance Optimization
Investigate:

- Database indexing.
- Query optimization.
- Connection pooling.
- Efficient asynchronous operations.
- Application profiling.
- Load testing and benchmarking.

### High Availability
Explore redundant application instances, health checks, failure detection and infrastructure-level failover.

---

## ☁️ Cloud-Native Deployment Roadmap

CloudNotify will progressively explore containerization and cloud-native deployment.

The intended infrastructure learning path includes:

1. Docker containerization.
2. Multiple API instances.
3. NGINX load balancing.
4. Redis distributed caching.
5. RabbitMQ-based asynchronous processing.
6. Kubernetes orchestration.
7. KEDA-based autoscaling.
8. Azure Container Apps deployment.
9. Monitoring and observability.
10. High availability and fault tolerance.

---

## 🧪 Testing

Automated tests are part of the development process.

Current testing focuses on:

- Domain validation.
- Value object validation.
- Idempotency behavior.
- Database configuration.
- Data integrity rules.

Additional integration, concurrency, resilience and performance tests will be introduced as the corresponding features are implemented.

---

## 🚀 Getting Started

### Prerequisites

- .NET 10 SDK
- Microsoft SQL Server
- Visual Studio 2026 or Visual Studio Code
- Git

### Clone the Repository

```bash
git clone https://github.com/Pathumkeerthirathna/CloudNotify.git

cd CloudNotify
```

### Restore Dependencies

```bash
dotnet restore
```

### Build the Solution

```bash
dotnet build
```

### Configure the Database

Configure the SQL Server connection string through application configuration or environment variables.

Never commit production credentials, passwords or secrets to source control.

### Apply Entity Framework Core Migrations

After configuring the database connection, apply the existing migrations using the EF Core CLI:

```bash
dotnet ef database update
```

Run the command with the appropriate DbContext and startup project configuration if required by your solution structure.

### Run Tests

```bash
dotnet test
```

---

## 📂 Engineering Documentation

Additional technical documentation will progressively cover:

- System architecture.
- Database schema and relationships.
- Domain modeling decisions.
- Idempotency implementation.
- Concurrency control.
- Resilience strategies.
- Distributed messaging.
- Deployment architecture.
- Performance benchmarks.

---

## 📌 Project Development Status

CloudNotify is actively evolving. The following table distinguishes current implementation from future work.

| Feature | Status |
|---|---|
| .NET 10 solution structure | Implemented |
| DDD domain modeling | Implemented |
| Notification aggregate | Implemented |
| Recipient value objects | Implemented |
| EF Core and SQL Server integration | Implemented |
| Idempotency key support | Implemented |
| Idempotency database constraints | Implemented |
| Notification RowVersion configuration | Implemented |
| Automated unit tests | In progress |
| RabbitMQ integration | Planned |
| Redis distributed caching | Planned |
| Load balancing | Planned |
| Kubernetes deployment | Planned |
| KEDA autoscaling | Planned |
| Azure Container Apps deployment | Planned |
| High availability architecture | Planned |
| Performance benchmarking | Planned |

---

## 🎓 Learning Outcomes

This project serves as a practical engineering laboratory for exploring:

- Modern .NET backend development.
- Domain-Driven Design.
- Production data integrity.
- Database concurrency.
- Distributed systems.
- Resilience engineering.
- Message-driven architecture.
- Cloud-native application development.
- Scalability and high availability.
- Performance engineering.

---

## 👨‍💻 Author

**Pathum Keerthirathna**

Software Engineer | .NET Backend Development | Cloud-Native Engineering

GitHub: https://github.com/Pathumkeerthirathna

---

*CloudNotify is an evolving engineering project built to explore modern backend development, distributed systems and cloud-native architecture through practical implementation.*
