# TelbizTraining

A small microservice playground: two gRPC services (`User`, `Blog`) behind an HTTP `ApiGateway`,
with a Vue 3 frontend and Couchbase for storage. Domain entities live in a shared class library
that both services consume.

## Solution layout

| Project | Type | Purpose |
| --- | --- | --- |
| `Shared` | Class library (.NET 10) | Domain entities shared by the services |
| `ApiGateway` | ASP.NET Core Web API (.NET 10) | Public HTTP surface; will fan out to the gRPC services |
| `User` | ASP.NET Core gRPC (.NET 10) | Owns user accounts |
| `Blog` | ASP.NET Core gRPC (.NET 10) | Owns blog posts |
| `frontend` | Vue 3 + Vite + TypeScript | Client app |
| `docker-compose.yml` | — | Couchbase 7.6 (Web UI on `http://localhost:8091`, admin `admin` / `password123`) |

```
Vue frontend  ──HTTP──>  ApiGateway  ──gRPC──>  User service   ──┐
                                     ──gRPC──>  Blog service   ──┴──>  Couchbase

                         Shared.Entities  ◄── referenced by the services
```

## Status

Entities only. **CRUD operations are not implemented yet** — no repositories, no gRPC contracts
beyond the scaffolded `Greeter` sample, no gateway endpoints.

Wiring still outstanding:

- `Shared/Shared.csproj` is not listed in `TelbizTraining.slnx`.
- No project has a `ProjectReference` to `Shared`, so the entities aren't reachable from
  `User`, `Blog`, or `ApiGateway` yet.

## Entities

Both live in `Shared/Entities`, namespace `Shared.Entities`. They are plain POCOs — no serializer
attributes, no persistence dependencies — so the storage layer picks its own JSON conventions when
repositories are added. Each carries a `Type` discriminator, since Couchbase keeps mixed document
types in one bucket and N1QL queries filter on it. Document keys follow `{type}::{id}`.

### `User` — `Shared/Entities/User.cs`

Document key `user::{Id}`, built by the `User.KeyFor(id)` helper. Type constant: `User.DocumentType`.

| Property | Type | Notes |
| --- | --- | --- |
| `Id` | `string` | GUID string, generated on construction |
| `Type` | `string` | Always `"user"` |
| `Username` | `string` | Unique login handle |
| `Email` | `string` | Unique |
| `PasswordHash` | `string` | Hash only — plain text is never stored or returned |
| `DisplayName` | `string` | Shown on posts and profiles |
| `Bio` | `string?` | Optional |
| `AvatarUrl` | `string?` | Optional |
| `Role` | `UserRole` | `Reader` (default), `Author`, `Admin` |
| `IsActive` | `bool` | Defaults to `true`; deactivation instead of hard delete |
| `CreatedAt` | `DateTimeOffset` | UTC, set on construction |
| `UpdatedAt` | `DateTimeOffset` | UTC, refreshed on every write |

### `BlogPost` — `Shared/Entities/BlogPost.cs`

Document key `blog::{Id}`. Unlike `User`, this entity exposes no `DocumentType` constant and no
`KeyFor` helper — callers build the key themselves.

| Property | Type | Notes |
| --- | --- | --- |
| `Id` | `string` | GUID string, generated on construction |
| `Type` | `string` | Always `"blog"` |
| `AuthorId` | `string` | References a `User.Id` — a cross-service reference, not a foreign key |
| `Title` | `string` | |
| `Slug` | `string` | URL-friendly, unique across posts |
| `Summary` | `string?` | Teaser for listings |
| `Content` | `string` | Full body (markdown) |
| `Tags` | `List<string>` | Empty by default |
| `Status` | `PostStatus` | `Draft` (default), `Published`, `Archived` |
| `PublishedAt` | `decimal?` | Numeric timestamp; set the first time the post is published |
| `CreatedAt` | `decimal` | Numeric timestamp; defaults to `0`, so writers must set it |
| `UpdatedAt` | `decimal` | Numeric timestamp; defaults to `0`, so writers must set it |

The class is named `BlogPost` rather than `Blog` to avoid colliding with the `Blog` service namespace.

**Timestamps differ between the two entities:** `User` uses `DateTimeOffset` defaulted to
`DateTimeOffset.UtcNow`, while `BlogPost` uses bare `decimal` with no default. Anything reading both
has to convert.

### Relationship

A user authors many posts. The link is `BlogPost.AuthorId → User.Id`. There is no navigation
property; the gateway resolves it by calling both services, which do not share a database.

## Running

```bash
docker compose up -d          # Couchbase
dotnet build TelbizTraining.slnx
dotnet run --project ApiGateway
dotnet run --project User
dotnet run --project Blog

cd frontend && npm install && npm run dev
```

## Next steps

1. Add `Shared` to the solution and reference it from `User`, `Blog`, and `ApiGateway`.
2. Replace the scaffolded `greet.proto` in each service with real `user.proto` / `blog.proto` contracts.
3. Add Couchbase repositories and wire up create / read / update / delete.
4. Expose gateway endpoints and call them from the frontend.
