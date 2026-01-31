# NetNotes

Monorepo for the NetNotes app: two clients (React + Blazor) and a .NET API.

## UI
![NetNotes UI](./screenshot.png)

## Structure
- `packages/client/`: Vite + React + TypeScript web client
- `packages/client-blazor/`: Blazor WebAssembly client
- `packages/api/`: .NET Web API
- `infra/`: Dockerfiles and infra config

## Tech stack
- .NET 10 Web API
- Blazor WebAssembly
- React + Vite + TypeScript
- PostgreSQL (via Docker)
- Docker Compose for local orchestration

## Quick start (Docker)
1) Copy `.env.example` to `.env`
2) Start the stack:
   - `docker compose up --build`
3) Optional clients:
   - React client: `docker compose --profile client up --build client`
   - Blazor client: `docker compose --profile client up --build client-blazor`

Endpoints (default):
- API Swagger: `http://localhost:8080/swagger`
- React client (docker): `http://localhost:5173`
- Blazor client (docker): `http://localhost:5180`

## Local dev (without Docker)
API:
- `cd packages/api`
- `dotnet restore`
- `dotnet run`

React client:
- `cd packages/client`
- `npm install`
- `npm run dev`

Blazor client:
- `cd packages/client-blazor/NetNotes.Blazor`
- `dotnet restore`
- `dotnet run`

## Environment
All defaults are in `.env.example`. Common values:
- `API_PORT` (default 8080)
- `CLIENT_PORT` (default 5173)
- `BLAZOR_PORT` (default 5180)

## Notes
- The API reads the database connection string from `ConnectionStrings__DefaultConnection`.
- Docker builds use the `infra/` Dockerfiles and the package locations above.
