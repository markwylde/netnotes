# Notes App Plan

## Project Setup
- [x] Create monorepo structure (`packages/client/`, `packages/client-blazor/`, `packages/api/`, `infra/`)
- [x] Add root `.gitignore` and `.editorconfig`
- [x] Add root `README.md` with quick start

## Infrastructure
- [x] Add `docker-compose.yml` for API + Postgres
- [x] Add `Dockerfile` for API (multi-stage)
- [x] Add `Dockerfile` for client (optional dev/prod)
- [x] Add environment config templates (`.env.example`)

## Backend (.NET)
- [x] Create .NET Web API project (latest LTS)
- [x] Configure EF Core with Postgres
- [x] Add migrations and database init strategy
- [x] Define data models: User, Folder, Note, Tag, NoteTag
- [x] Implement auth (JWT bearer)
- [x] Implement API endpoints (Controllers):
  - [x] Auth: register/login
  - [x] Folders: CRUD + nesting
  - [x] Notes: CRUD + assign to folders + tags
  - [x] Tags: CRUD + list
- [x] Add OpenAPI/Swagger + auth support
- [x] Add validation and error handling
- [x] Add CORS and config options

## Frontend (Vite React + TS)
- [x] Create Vite app
- [x] Set up API client + auth token handling
- [x] Implement auth screens (register/login)
- [x] Implement folder tree UI
- [x] Implement notes list + editor (markdown)
- [x] Implement tags management

## Testing & QA
- [ ] Add basic API tests (auth + notes)
- [ ] Add lint/format scripts
- [ ] Smoke test docker-compose
