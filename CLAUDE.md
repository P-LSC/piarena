# CLAUDE.md

This file provides persistent context to Claude Code for this project.
Read it fully before starting any task.

---

## Project Overview

**PiArena** — a real-time multiplayer Tron Light Cycles game, self-hosted on a Raspberry Pi.
Up to 6 players race around an arena leaving light trails behind them; you die if you hit
any trail (including your own). Last rider alive wins. The project is intentionally simple
in gameplay but production-grade in infrastructure: the goal is to learn Kubernetes (k3s),
Terraform, Ansible, and CI/CD while building something genuinely fun to run.

**Learning goals (in priority order):**
1. Kubernetes / k3s on Raspberry Pi
2. Terraform (infrastructure-as-code)
3. Ansible (configuration management / provisioning)
4. C# and ASP.NET Core (game server)
5. CI/CD via GitHub Actions

---

## Tech Stack

| Layer | Technology |
|---|---|
| Game server | C# 12, ASP.NET Core 8, SignalR (WebSockets) |
| Frontend | HTML5 Canvas + vanilla JS (keep it simple) |
| Container runtime | Docker (ARM64 images for Pi) |
| Orchestration | k3s (lightweight Kubernetes for Raspberry Pi) |
| Infrastructure-as-code | Terraform |
| Configuration management | Ansible |
| CI/CD | GitHub Actions |
| Observability | Prometheus + Grafana |
| Host | Raspberry Pi (ARM64, fresh Raspberry Pi OS) |

---

## Repository Structure

```
piarena/
├── src/
│   ├── PiArena.Server/          # ASP.NET Core game server
│   │   ├── Hubs/                # SignalR hubs (real-time game logic)
│   │   ├── Game/                # Game loop, state, entities
│   │   │   ├── Loop/            # Server tick loop
│   │   │   ├── Entities/        # Bike, Trail, Arena
│   │   │   └── Config/          # Grid size presets, game settings
│   │   └── Metrics/             # Prometheus instrumentation
│   └── PiArena.Tests/           # xUnit test project
├── frontend/                    # Static HTML/CSS/JS client
│   └── index.html               # Canvas renderer + SignalR client
├── config/
│   └── gamesettings.json        # Grid sizes, tick rate, max players
├── k8s/                         # Kubernetes manifests
│   ├── base/                    # Deployments, services, configmaps
│   └── monitoring/              # Prometheus + Grafana manifests
├── terraform/                   # Terraform configs (k3s setup, namespaces)
├── ansible/                     # Ansible playbooks
│   ├── playbooks/
│   └── inventory/
├── .github/
│   └── workflows/               # CI/CD pipelines
└── CLAUDE.md
```

---

## Common Commands

### C# / .NET

Run all dotnet commands from the `src/` directory unless told otherwise.

```bash
# Build
dotnet build

# Run the game server locally
dotnet run --project PiArena.Server

# Run all tests
dotnet test

# Run a single test class
dotnet test --filter "ClassName=GameLoopTests"

# Format code
dotnet format

# Check formatting without changing files
dotnet format --verify-no-changes

# Add a NuGet package
dotnet add PiArena.Server package <PackageName>
```

### Docker (ARM64 for Raspberry Pi)

```bash
# Build for ARM64 (required for Pi)
docker buildx build --platform linux/arm64 -t piarena-server:latest ./src

# Run locally for testing
docker run -p 5000:8080 piarena-server:latest

# Push to GitHub Container Registry
docker push ghcr.io/<your-username>/piarena-server:latest
```

### Kubernetes / k3s

```bash
# Apply all base manifests
kubectl apply -f k8s/base/

# Check pod status
kubectl get pods -n piarena

# View server logs
kubectl logs -n piarena deployment/piarena-server -f

# Restart deployment after new image
kubectl rollout restart deployment/piarena-server -n piarena

# Check rollout status
kubectl rollout status deployment/piarena-server -n piarena

# Apply monitoring stack
kubectl apply -f k8s/monitoring/
```

### Ansible

```bash
# Run full provisioning playbook (sets up Pi from scratch)
ansible-playbook ansible/playbooks/provision.yml -i ansible/inventory/hosts.yml

# Run a specific role only
ansible-playbook ansible/playbooks/provision.yml -i ansible/inventory/hosts.yml --tags k3s

# Check connectivity
ansible all -i ansible/inventory/hosts.yml -m ping
```

### Terraform

```bash
# Init (first time only)
terraform -chdir=terraform init

# Preview changes
terraform -chdir=terraform plan

# Apply changes
terraform -chdir=terraform apply

# Destroy everything (careful!)
terraform -chdir=terraform destroy
```

---

## Workflows

### Adding a New Feature

1. **Plan first** — describe the change, list files affected, confirm with me before coding
2. Write the implementation in small increments
3. Write or update unit tests alongside the code (never after)
4. Run `dotnet test` — all tests must pass before moving on
5. Run `dotnet format --verify-no-changes` — fix any formatting issues
6. Update the relevant Kubernetes manifest if the change affects deployment config
7. Confirm the feature works locally before touching CI/CD

### Deploying to the Raspberry Pi

1. Push code to `main` branch on GitHub
2. GitHub Actions builds ARM64 Docker image and pushes to GHCR
3. GitHub Actions runs `kubectl rollout restart` via SSH to the Pi
4. Verify: `kubectl rollout status deployment/piarena-server -n piarena`
5. Check Grafana dashboard for any anomalies post-deploy

### Adding a New Kubernetes Resource

1. Create the manifest file in `k8s/base/` or `k8s/monitoring/`
2. Explain what the resource does and why it's needed
3. Apply with `kubectl apply -f <file>` and verify
4. Commit the manifest — all cluster state must be in Git (no manual `kubectl` edits that aren't saved)

### Provisioning the Raspberry Pi (first time)

1. Run the Ansible playbook: `ansible-playbook ansible/playbooks/provision.yml`
2. This installs Docker, k3s, and any system dependencies
3. Verify k3s is running: `kubectl get nodes`
4. Apply base k8s manifests: `kubectl apply -f k8s/base/`

---

## Coding Standards

### General

- Small, focused commits — one logical change per commit
- Commit message format: `type(scope): short description`
  - Types: `feat`, `fix`, `test`, `chore`, `docs`, `infra`
  - Example: `feat(game): add player respawn logic`
- Always write tests before or alongside new code, never skip them
- Prefer clarity over cleverness — this is a learning project

### C# Conventions

- 4-space indentation
- `PascalCase` for classes, methods, properties, public fields
- `_camelCase` for private fields (with underscore prefix)
- `camelCase` for local variables and parameters
- Use `var` only when the type is obvious from the right-hand side
- Prefer primary constructors where possible (C# 12)
- Use `record` types for immutable game state/DTOs
- XML doc comments (`///`) on all public classes, methods, and properties
- One class per file; filename matches class name
- No magic numbers — use named constants or `const`

### Test Conventions (xUnit)

- Test class name: `<ClassName>Tests` (e.g., `GameLoopTests`)
- Test method name: `<MethodName>_<Condition>_<ExpectedOutcome>`
  - Example: `MovePlayer_OutOfBounds_WrapsToOtherSide`
- Arrange / Act / Assert sections, separated by blank lines with comments
- No logic in tests — one assertion concept per test

### Kubernetes / Infra Conventions

- All resources go in the `piarena` namespace
- Label everything with `app: piarena` and `component: <name>`
- Never apply changes manually to the cluster without saving them to Git first
- Resource requests and limits must be set on every container (Pi has limited RAM)

---

## Observability

Prometheus + Grafana are the monitoring stack. Since I have strong observability experience,
lean into this — instrument everything meaningful.

### Metrics to expose (via `/metrics` endpoint)

- `piarena_active_matches` — gauge, matches currently in progress
- `piarena_lobby_players` — gauge, players currently waiting in lobby
- `piarena_connected_players` — gauge, total WebSocket connections
- `piarena_match_duration_seconds` — histogram, how long matches last
- `piarena_player_actions_total` — counter, direction changes labelled by direction
- `piarena_tick_duration_seconds` — histogram, how long each server tick takes to process (critical for Pi performance)
- `piarena_collisions_total` — counter, trail vs trail and trail vs wall collisions

### Rules

- Use `prometheus-net` NuGet package for .NET instrumentation
- Metrics endpoint must be excluded from authentication
- Grafana dashboards are defined as JSON in `k8s/monitoring/grafana/dashboards/`
  (not created manually in the UI — store everything as code)

---

## Game Design

### Core Rules
- Up to **6 players** per match on a shared grid arena
- Each player controls a light cycle that moves continuously in one of 4 directions (UP, DOWN, LEFT, RIGHT)
- Every cell a bike passes through becomes a permanent **trail** (wall)
- A player dies instantly on collision with any trail or the arena boundary
- Last player alive wins the round
- After a match ends, all players return to the **lobby screen** where they can ready-up for a new match

### Grid Sizes
Grid sizes are defined in `config/gamesettings.json` — never hardcoded. Players choose at lobby creation:

| Option | Grid dimensions | Notes |
|---|---|---|
| Small | 40 × 40 | Fast, chaotic — fills up quickly with 4+ players |
| Medium | 80 × 80 | Default, balanced for 2–6 players |
| Large | 120 × 120 | Long games, more strategy |

### Game Flow
```
Player opens browser
       ↓
   Lobby screen  ←──────────────────┐
       ↓                            │
 Choose name + grid size            │
       ↓                            │
  Wait for players (1–6)            │
       ↓                            │
   Countdown (3s)                   │
       ↓                            │
   Match in progress                │
       ↓                            │
  One player remains                │
       ↓                            │
  Results screen (5s)               │
       ↓                            │
   Back to lobby  ───────────────────┘
```

### Server Tick
- Game state advances on a fixed server-side tick (default: **100ms**, configurable in `gamesettings.json`)
- On each tick: move all bikes, detect collisions, broadcast new state to all clients
- Clients render the received state — no client-side prediction in v1 (keep it simple)

### Configuration File (`config/gamesettings.json`)
```json
{
  "tickRateMs": 100,
  "maxPlayersPerMatch": 6,
  "gridSizes": {
    "small":  { "width": 40,  "height": 40  },
    "medium": { "width": 80,  "height": 80  },
    "large":  { "width": 120, "height": 120 }
  },
  "lobbyCountdownSeconds": 3,
  "resultsScreenSeconds": 5
}
```

This file is mounted into the container via a **Kubernetes ConfigMap** — never baked into the Docker image. Changing game settings = update the ConfigMap and restart the pod, no rebuild needed.

---

## Domain Terminology

| Term | Meaning |
|---|---|
| **Arena** | The grid-based playing field for a match |
| **Bike** | A player's light cycle — has position, direction, and trail |
| **Trail** | The permanent wall of cells left behind a moving bike |
| **Session** | A single match instance with its players, arena, and state |
| **Lobby** | The waiting room where players gather before a match starts |
| **Tick** | One iteration of the server-side game loop (default 100ms) |
| **Hub** | The SignalR class that manages WebSocket connections |
| **Player** | A connected client participating in a session |
| **Spectator** | A connected client watching but not playing |
| **GridSize** | One of three preset arena dimensions: Small, Medium, Large |
| **k3s** | Lightweight Kubernetes distribution designed for edge/IoT — what runs on the Pi |

---

## Constraints & Gotchas

- **ARM64 only** — all Docker images must be built for `linux/arm64`. Never push `amd64`
  images and expect them to run on the Pi.
- **Pi RAM is limited** — set conservative Kubernetes resource requests. Don't run heavy
  workloads (e.g., don't run a database on the Pi unless explicitly planned).
- **No persistent database yet** — game state is in-memory only in v1.
- **SignalR groups** — use SignalR Groups to scope messages to a specific game session.
  Never broadcast to all connections unless it's a lobby-level message.
- **k3s vs full k8s** — k3s is Kubernetes-compatible but has a smaller footprint. Some
  advanced features may differ. Prefer simple manifests; avoid Helm for now.
