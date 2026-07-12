# Specimen Check-In &mdash; Full Stack Assignment

A vertical slice of the IPI Pro *Specimen Check-In* screen: a multi-tenant
ASP.NET Core 8 + EF Core backend and a React front-end that lets a lab
technician open a manifest, receive or flag each bottle, and close the
manifest once reconciled.

> **Repos** &mdash; the backend lives in `SpecimenCheckIn/` and the front-end
> in a sibling repo `SpecimenCheckInUI/`. Both are checked in with git
> history.

---

## 1. Stack

| Layer      | Choice                                                                 |
| ---------- | ---------------------------------------------------------------------- |
| Backend    | ASP.NET Core 8 Web API, C# 12                                          |
| Data       | EF Core 9 (code-first) on **SQLite** &mdash; ships fast, no infra to spin up |
| Structure  | 4 projects: `SpecimenCheckIn.API`, `.Business`, `.Repository`, `.Data` |
| Tests      | xUnit (`SpecimenCheckIn.Tests`, 12 tests covering reconciliation + tenant isolation) |
| Front-end  | React 19 + axios (matched the existing React scaffold; see note below) |

> **Note on the front-end framework.** The assignment prefers Vue. The
> starter repo I was given was already React, so I completed the slice in
> React to make progress within the time budget. All the logic (state,
> API wiring, error/empty/loading states) would port to Vue 3 + Pinia 1:1.

---

## 2. Running it locally

### Prerequisites
- .NET SDK 8 or 9
- Node.js 18+
- (Backend only, one-time) `dotnet tool install --global dotnet-ef`

### Backend

```powershell
cd SpecimenCheckIn
dotnet restore
dotnet run --project SpecimenCheckIn --urls http://localhost:5212
```

On first launch the app runs `Database.Migrate()` against SQLite
(`specimencheckin.db` is created next to the API) and seeds two labs,
three manifests, and a handful of specimens (including one already in
`Flagged` state so the discrepancy path is visible).

Swagger is available at <http://localhost:5212/swagger>. Every call
requires an `X-Lab-Id` header (`1` = Lab A, `2` = Lab B).

### Front-end

```powershell
cd SpecimenCheckInUI
npm install
npm start                 # runs on http://localhost:3000
```

The API base URL defaults to `http://localhost:5212/api` and can be
overridden with `REACT_APP_API_URL`. The lab is selectable from the
header dropdown; the choice is persisted in `localStorage`.

### Tests

```powershell
cd SpecimenCheckIn
dotnet test
```

12 tests pass &mdash; roughly half cover the reconciliation state machine
(receive is idempotent, flag raises exactly one open discrepancy, close
requires no `Pending`, close with any `Flagged` yields
`ClosedWithDiscrepancy`, receive-after-flag resolves the discrepancy) and
the other half hammer tenant isolation on every read/write.

---

## 3. API surface

Every endpoint reads `X-Lab-Id` from the request; without it the request
is rejected with `401`. Errors come back as `application/problem+json`
with `title`, `status`, and `detail`.

| Method | Path                                                    | Purpose                                                                    |
| ------ | ------------------------------------------------------- | -------------------------------------------------------------------------- |
| GET    | `/api/manifests`                                        | List manifests for the current lab (with expected/received/pending/flagged counts) |
| GET    | `/api/manifests/{id}`                                   | Manifest detail + specimens (`404` if not owned by this tenant)            |
| POST   | `/api/manifests/{id}/specimens/{sid}/receive`           | Mark received &mdash; idempotent; resolves any open discrepancy on the specimen |
| POST   | `/api/manifests/{id}/specimens/{sid}/flag`              | Flag missing &mdash; raises at most one open `Discrepancy` per specimen    |
| POST   | `/api/manifests/{id}/close`                             | Close: `409` if `Pending` remains, otherwise `Closed` or `ClosedWithDiscrepancy` |

---

## 4. Section 6 write-up

### Azure topology

```
    Browser (Vue/React SPA)
          │  HTTPS
          ▼
  Azure Front Door  ──►  Azure App Service (Linux, .NET 8, autoscale)
                              │
                              │  Managed Identity
                              ├──►  Azure SQL (private endpoint, TDE, geo-backup)
                              ├──►  Azure Key Vault (connection strings, secrets)
                              ├──►  Azure Blob Storage (specimen photos / manifest PDFs)
                              ├──►  Azure Service Bus queue ──► Azure Function
                              │                                   (audit log fan-out,
                              │                                    downstream LIS sync)
                              └──►  Application Insights (logs, metrics, traces)
```

- **SPA** ships from Azure Static Web Apps (or App Service if we want the
  same slot).
- **API** on App Service so we can slot-swap and keep VNet integration.
- **Azure SQL** with private endpoint, per-tenant row-level `LabId`
  filter, geo-redundant backups, TDE on by default.
- **Key Vault** referenced from App Service settings; no secrets in
  `appsettings.json` &mdash; the SQLite string here is dev-only.
- **Service Bus + Function** for the audit-log stretch goal and any
  downstream LIS push, so the write path stays cheap and idempotent.
- **App Insights** collects request telemetry with the `LabId` as a
  custom dimension.

### Tenant isolation

- The `TenantMiddleware` **requires** a valid `X-Lab-Id` header on every
  `/api/**` request and rejects with `401` otherwise. It stashes the id
  in `HttpContext.Items["LabId"]`.
- Controllers read that id and forward it to `IManifestService`.
- **Every** service query filters by `LabId` at the aggregate root
  (`Manifests.Where(m => m.LabId == labId)`), and child entities
  (`Specimens`, `Discrepancies`) are only ever loaded via their manifest
  so they inherit the filter. A cross-tenant lookup produces a
  `NotFoundException`, not an empty result &mdash; identical to the "not
  found in this tenant" case.
- To keep this true as the code grows I would:
  1. Add a **`ITenantContext`** service and an **EF Core global query
     filter** on every `ITenant`-marked entity, so a raw
     `DbSet<Manifest>` cannot leak another lab's rows.
  2. Add architecture tests (e.g. NetArchTest) that fail the build if
     any service method takes an `int labId` but doesn't pass it to a
     query, and if any controller reads `HttpContext.Items["LabId"]`
     without validation.
  3. Keep the isolation test suite (see `ManifestServiceTests`) growing
     alongside features &mdash; a test per endpoint that asserts Lab B
     cannot see or mutate Lab A rows.
  4. In production add row-level security on Azure SQL keyed off the
     session context, so a bug in code still cannot bypass isolation at
     the DB level.

### HIPAA-aware handling

- **In transit** &mdash; TLS 1.2+ end-to-end (Front Door → App Service →
  Azure SQL private endpoint). CORS is locked to the SPA origin.
- **At rest** &mdash; TDE on Azure SQL, encryption on Blob, Key Vault for
  secrets/keys, per-environment keys with rotation.
- **In logs** &mdash; no PHI in structured logs: the API only logs
  `manifestId`, `specimenId`, `labId`, and exception type/message; the
  `Patient` field is never logged. The `ExceptionMiddleware` here
  already logs only the raw exception, and the outgoing
  `problem+json` body deliberately excludes stack traces.
- **Access** &mdash; managed identities for App Service ↔ SQL / Blob,
  minimum-privilege DB users, audit trail via App Insights + SQL
  auditing to Log Analytics with 6-year retention.
- **Authz** &mdash; the real system would replace the stubbed `X-Lab-Id`
  header with a signed JWT claim issued by the customer's IdP, so the
  tenant cannot be forged from the client.

---

## 5. With more time I would

- Enforce tenant isolation via an **EF Core global query filter** driven
  by an injected `ITenantContext`, and delete the manual
  `Where(x => x.LabId == labId)` calls.
- Implement the **off-manifest** stretch goal (POST endpoint that
  creates the specimen and raises an `OffManifest` discrepancy in one
  transaction).
- Wire the **audit log**: every state transition writes an append-only
  `SpecimenEvent` row (`Received`, `Flagged`, `Closed`, actor, timestamp)
  and fans out to Service Bus.
- Port the front-end to **Vue 3** to match the stack in the assignment,
  reusing the existing state shape and services layer.
- Add a **front-end component test** for `ManifestTable` and a Playwright
  happy-path (open manifest → receive all → close).
- Replace the stubbed `X-Lab-Id` with a **JWT lab claim** and swap the
  middleware for authentication + policy-based authorization.
- Add **structured problem+details** with a `ValidationProblemFilter`
  and a global model-state hook, plus request-scoped correlation ids in
  the response headers.

Co-authored-by: Copilot App <223556219+Copilot@users.noreply.github.com>
Open the API in Visual Studio and Make the SpecimenCheckIn.API as startup project then execute it from Visual Studio.
