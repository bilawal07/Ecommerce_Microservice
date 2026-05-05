# Ecommerce Microservices (Legacy Bootstrap)

This repository is the initial bootstrap of a legacy-style ecommerce backend built with .NET 8 microservices and an API Gateway.  
The current `main` branch contains the first 3 foundational commits that establish:

- service skeletons
- API Gateway routing
- Docker-based local orchestration and debugging setup

---

## Commit History (Current `main`)

1. `1ac98f7` - **Add microservices for Authentication, Gateway, Order, Payment, and Product**
   - Created the first service projects and basic ASP.NET Web API skeleton.
   - Solved the initial problem of not having service boundaries for core ecommerce domains.

2. `9c4bc5c` - **Add ApiGateway microservice with initial configuration and routing**
   - Introduced API Gateway as an entry point pattern.
   - Solved the problem of direct client-to-service coupling by centralizing routing.

3. `1656ab5` - **Setup basic project settings like ocelot and docker** (latest / most important)
   - Finalized Ocelot routing, Swagger aggregation, Dockerfiles, compose, and solution-level container tooling.
   - Solved the "it runs as separate projects but not as a single local environment" problem.

---

## Architecture Snapshot

- **Gateway:** `ApiGateway` (Ocelot + Swagger aggregation)
- **Microservices:** `Authentication`, `Product`, `Order`, `Payment`
- **Transport style:** HTTP APIs routed through gateway
- **Local runtime:** Docker Compose network (`ecommerce-backend`)
- **Gateway local URL:** `https://localhost:7029/swagger`

---

## Why These Files Exist (and What Problem They Solve)

This section focuses on the files you highlighted, with special emphasis on the latest commit.

### 1) `Ecommerce.sln`

**Why created/modified**
- Registers all microservice projects and the Docker Compose project in one Visual Studio solution.
- Groups microservices under a solution folder and keeps build/debug configurations aligned.

**Problem solved**
- Without this, developers must open/build each project separately.
- Enables one place for startup orchestration and consistent team onboarding.

---

### 2) `.dockerignore`

**Why created**
- Excludes build/system files (`bin`, `obj`, `.git`, `.vs`, etc.) from Docker build context.
- Prevents unnecessary files from being copied into image builds.

**Problem solved**
- Reduces Docker image build time and context size.
- Avoids accidental inclusion of local/dev artifacts and sensitive metadata.

---

### 3) `launchSettings.json` (solution root)

**Why created**
- Defines the Docker Compose launch profile for multi-service debugging in Visual Studio.
- Points browser launch to gateway swagger endpoint and sets service startup actions.

**Problem solved**
- Removes manual "start each service + open URL" workflow.
- Makes team debugging reproducible from a single run profile.

---

### 4) `docker-compose.yml`

**Why created**
- Declares all service containers (`apigateway`, `authentication`, `product`, `order`, `payment`) and shared network.
- Sets build context and Dockerfile mapping for each project.
- Adds dependency order so gateway starts with required downstream services available.

**Problem solved**
- Creates a single command path to bring up the full backend system.
- Fixes service discovery consistency by using compose service names on one network.

---

### 5) `docker-compose.override.yml`

**Why created**
- Adds development-only settings: environment variables, host ports, and mounted HTTPS/user-secrets for gateway.
- Maps each service container port `80` to developer host ports.

**Problem solved**
- Separates base infrastructure from local developer overrides.
- Prevents hardcoding local settings in the base compose file and improves portability.

---

### 6) `docker-compose.dcproj`

**Why created**
- Visual Studio Docker Compose project descriptor (`Microsoft.Docker.Sdk`).
- Links compose files and defines launch browser behavior for gateway swagger.

**Problem solved**
- Enables IDE-native Docker Compose debugging and startup.
- Keeps Docker workflow integrated with Visual Studio solution tooling.

---

### 7) `ApiGateway/ApiGateway.csproj`

**Why modified**
- Added Ocelot and Swagger aggregation dependencies:
  - `Ocelot`
  - `MMLib.SwaggerForOcelot`
  - `Swashbuckle.AspNetCore`
- Added Docker target settings.

**Problem solved**
- Gateway can now route requests to downstream services and expose merged API documentation.
- Project is container-ready for compose-based runtime.

---

### 8) `ApiGateway/ocelot.json`

**Why created/modified**
- Defines upstream/downstream route mapping for:
  - `/api/auth/*`, `/api/employees/*` -> `authentication`
  - `/api/cart/*` -> `order`
  - `/api/invoice/*` -> `payment`
  - `/api/category/*` -> `product`
- Configures Swagger endpoints for downstream service docs.

**Problem solved**
- Implements service routing contract in one declarative file.
- Eliminates hardcoded route logic and provides a single place to evolve gateway mappings.

---

### 9) `ApiGateway/Program.cs`

**Why modified**
- Loads `ocelot.json`.
- Registers Ocelot and SwaggerForOcelot services.
- Enables gateway Swagger UI path and Ocelot middleware pipeline.

**Problem solved**
- Moves gateway from template API app behavior to real reverse-proxy behavior.
- Ensures aggregated API docs are reachable from one endpoint.

---

### 10) `Authentication/Program.cs`
### 11) `Order/Program.cs`
### 12) `Payment/Program.cs`
### 13) `Product/Program.cs`

**Why modified**
- Standardized service startup using controllers + Swagger + environment-based middleware.
- Aligned all services to the same minimal host pattern for consistency.

**Problem solved**
- Creates uniform bootstrapping across services so they can be routed and tested predictably.
- Reduces friction when adding new controllers/features because all services share the same baseline.

---

## API Routing Overview

When running via Docker Compose:

- `https://localhost:7029/api/auth/...` -> `authentication`
- `https://localhost:7029/api/employees/...` -> `authentication`
- `https://localhost:7029/api/cart/...` -> `order`
- `https://localhost:7029/api/invoice/...` -> `payment`
- `https://localhost:7029/api/category/...` -> `product`

Gateway Swagger UI:
- `https://localhost:7029/swagger`

---

## How to Run Locally

### Option A: Visual Studio (recommended for this setup)

1. Open `Ecommerce.sln`.
2. Select **Docker Compose** launch profile.
3. Run/debug.
4. Open `https://localhost:7029/swagger`.

### Option B: CLI

```bash
docker compose up --build
```

Then open:
- `https://localhost:7029/swagger`

To stop:

```bash
docker compose down
```

---

## What the Latest Commit Achieved (Practical Impact)

The latest commit turned the repository from a set of service templates into a runnable local microservice platform by:

- replacing template-level defaults with gateway-first architecture
- wiring route contracts in Ocelot
- enabling aggregated Swagger discovery
- introducing container build/runtime orchestration
- integrating Docker Compose startup into Visual Studio workflow

In short: it solved **local environment reproducibility** and **single-entry API access**, which are the two key blockers for starting feature work in a multi-service legacy backend.

---

## Next Recommended Steps

- Add health checks for all services and gateway route checks.
- Add service-to-service resilience (timeouts/retries/circuit breaker policies).
- Add centralized configuration management (environment-specific Ocelot configs).
- Add authentication/authorization policies at gateway and service levels.
- Add persistence and messaging infrastructure docs as those components are introduced.

