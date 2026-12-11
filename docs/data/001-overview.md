# Data ingestion overview

This page describes how data reaches the service. It covers the `SAPData` ingestion pipeline, the `FCSCP.Infrastructure.EES` project, and two request journeys from controller to data store: KS4 (served live from EES) and KS2 (served from Postgres, built from `datamap.csv`).

## Two data paths

| Path | Source | Ingestion | Read path at request time |
|------|--------|-----------|---------------------------|
| KS4 | Explore Education Statistics (EES) API | Live API call, cached in-process | `FCSCP.Infrastructure.EES` → EES API |
| KS2 | Files loaded into Postgres | Offline pipeline (`SAPData`) driven by `datamap.csv` | `SAPPub.Infrastructure` → Postgres materialised views |

Other datasets (GIAS establishment data, destinations, search) are loaded by `SAPData` into Postgres. See [002-sources.md](./002-sources.md) for the full source list.

## The SAPData pipeline

`SAPData` is a console pipeline that turns source files into Postgres objects. Entry point: [Program.cs](/C:/Working/sap-public/SAPData/Program.cs).

1. **Load the data map.** [datamap.csv](/C:/Working/sap-public/SAPData/DataMap/datamap.csv) is read into `DataMapRow` ([DataMapRow.cs](/C:/Working/sap-public/SAPData/Models/DataMapRow.cs)). Each row names a source (`Source`, `Type`, `Subtype`, `Year`), a `FileName`, a `Field`, a `DataType`, and up to 16 filters. Filters select a breakdown, such as `Total`.
2. **Generate raw tables.** `02_create_raw_tables.sql` is written for each source file, followed by `03_copy_into_raw.sql` to load the CSVs. Source files are named `manual_{FileName}`.
3. **Generate views.** [GenerateViews.cs](/C:/Working/sap-public/SAPData/GenerateViews.cs) emits `04_{view}.sql` files that create `CREATE MATERIALIZED VIEW` objects such as `v_establishment`, `v_establishment_performance`, `v_la_performance` and `v_england_performance`. Each view is built from the datamap, with the filters and the `excluded_urns.json` list applied.
4. **Generate indexes.** `05_indexes.sql` adds indexes on the views.

Postgres is the only write target. The pipeline uses `raw_sources.json` to resolve dataset keys (for example `GIAS / All establishment / Metadata / Current`).

To change what the service shows for a KS2 or KS4 measure, change `datamap.csv` and regenerate the SQL. The update steps are in [004-updates.md](./004-updates.md).

## The FCSCP.Infrastructure.EES project

`FCSCP.Infrastructure.EES` is the adapter between the service and the EES API. It is registered in [DependenciesExtensions.cs](/C:/Working/sap-public/SAPPub.Web/Middleware/DependenciesExtensions.cs).

| Component | Role |
|-----------|------|
| [EESAPIService.cs](/C:/Working/sap-public/FCSCP.Infrastructure.EES/Services/EESAPIService.cs) | Builds EES query models (`GetData`, `GetDataSlim`, `GetMetadataModel`). |
| [EESClientRepository.cs](/C:/Working/sap-public/FCSCP.Infrastructure.EES/Repositories/EES/EESClientRepository.cs) | Typed `HttpClient`. Posts to `{BaseAPIUrl}/statistics/v1/data-sets/{id}/query`. Uses a 10s timeout, retries 5xx, 408, 429 and 504 with 250ms, 500ms and 1s delays, and pages until `TotalPages`. Logs and returns a partial or empty result on failure rather than throwing. |
| [KS4PerformanceRepository.cs](/C:/Working/sap-public/FCSCP.Infrastructure.EES/Repositories/KS4PerformanceRepository.cs) | Implements `IEstablishmentPerformanceRepository`, `ILAPerformanceRepository` and `IEnglandPerformanceRepository`. Results are cached with `HybridCache`. |
| [EESConstants.cs](/C:/Working/sap-public/FCSCP.Infrastructure.EES/Configuration/EESConstants.cs) | Base URL `https://api.education.gov.uk`, filter codes (SCH, LA, NAT), and the `AY` year identifier. |
| [EESMapping.cs](/C:/Working/sap-public/FCSCP.Infrastructure.EES/Configuration/EESMapping.cs) | Maps each EES publication to a service type (KS2 and KS4 performance, information, SEN, subject entries). |
| [FileHelper.cs](/C:/Working/sap-public/FCSCP.Infrastructure.EES/Helpers/FileHelper.cs) | Reads static CSVs from `Data/`, such as the KS4 banding and school information files. |

The KS4 subject entries repository (`KS4EstablishmentSubjectEntriesRepository`) also reads from EES. KS4 destinations do not. They use the Postgres generic repository.

## Journey 1: KS4 via EES

A request for a KS4 school page calls the EES API at request time. Nothing for KS4 performance is stored in Postgres.

```mermaid
sequenceDiagram
    participant C as KS4Controller
    participant S as AttainmentAndProgressService
    participant R as KS4PerformanceRepository
    participant A as EESAPIService
    participant H as EESClientRepository
    participant E as EES API
    C->>S: AcademicPerformanceAttainmentAndProgress(urn)
    S->>R: establishment / LA / England performance
    R->>R: HybridCache lookup (CacheKeys, URN)
    R->>A: GetData / GetDataSlim
    A->>H: query model
    H->>E: POST /statistics/v1/data-sets/{id}/query
    E-->>H: paged results
    H-->>A: EESResponseModel
    A-->>R: mapped KS4 entities
    R-->>S: performance data
    S-->>C: view model
```

1. [KS4Controller.cs](/C:/Working/sap-public/SAPPub.Web/Areas/Profiles/Controllers/KS4Controller.cs) (`AcademicPerformanceAttainmentAndProgress`) calls [AttainmentAndProgressService.cs](/C:/Working/sap-public/SAPPub.Core/Services/KS4/Performance/AttainmentAndProgressService.cs).
2. The service asks the establishment, LA and England performance services for data. Each is backed by the same `KS4PerformanceRepository` in `FCSCP.Infrastructure.EES`. The DI registrations in [DependenciesExtensions.cs](/C:/Working/sap-public/SAPPub.Web/Middleware/DependenciesExtensions.cs) bind all three interfaces to it.
3. `KS4PerformanceRepository` checks `HybridCache` for the URN. On a miss, it calls `EESAPIService`.
4. `EESAPIService` builds the query model and `EESClientRepository` posts it to EES. Paging and retries are handled in the client.
5. The response is mapped to KS4 entities. If the response has no `Id`, the repository throws.

Banding and school-information lookups come from the static CSVs in `FCSCP.Infrastructure.EES/Data/`.

## Journey 2: KS2 via Postgres and datamap.csv

KS2 reads pre-built Postgres views. Those views were generated from [datamap.csv](/C:/Working/sap-public/SAPData/DataMap/datamap.csv) by `SAPData`.

```mermaid
sequenceDiagram
    participant C as KS2Controller
    participant S as KS2PupilProgressService
    participant R as KS2PerformanceRepository
    participant G as DapperRepository<T>
    participant D as Postgres (v_* views)
    C->>S: AcademicPerformancePupilProgress(urn)
    S->>R: establishment / LA / England performance
    R->>G: GetReadSingle / GetReadMultiple
    G->>D: select ... from public.v_* where ...
    D-->>G: rows
    G-->>R: KS2EstablishmentPerformance, KS2LAPerformance, KS2EnglandPerformance
    R-->>S: performance data
    S-->>C: view model
```

1. [KS2Controller.cs](/C:/Working/sap-public/SAPPub.Web/Areas/Profiles/Controllers/KS2Controller.cs) (`AcademicPerformancePupilProgress`) is gated by the `EnablePrimary` feature flag. It calls [KS2PupilProgressService.cs](/C:/Working/sap-public/SAPPub.Core/Services/Performance/KS2PupilProgressService.cs).
2. The service calls `KS2PerformanceRepository` ([Ks2PerformanceRepository.cs](/C:/Working/sap-public/SAPPub.Infrastructure/Repositories/Performance/Ks2PerformanceRepository.cs)) for establishment, LA and England data.
3. That repository uses the generic `IGenericRepository<T>`, implemented by [DapperRepository.cs](/C:/Working/sap-public/SAPPub.Infrastructure/Repositories/Generic/DapperRepository.cs) over the Npgsql `NpgsqlDataSource` registered in `Program.cs`.
4. [DapperHelpers.cs](/C:/Working/sap-public/SAPPub.Infrastructure/Repositories/Helpers/DapperHelpers.cs) generates the SQL from the entity type. `GetReadSingle` and `GetReadMultiple` select from the matching `v_*` view, for example `v_establishment_performance` or `v_england_performance`.

When `UseLocalDataSource` is enabled, `JSONRepository<T>` reads `Data/Files/*.json` in place of Postgres.

## Summary

| Stage | KS4 | KS2 |
|-------|-----|-----|
| Controller | `KS4Controller` | `KS2Controller` |
| Service | `AttainmentAndProgressService` | `KS2PupilProgressService` |
| Repository | `KS4PerformanceRepository` (EES, cached) | `KS2PerformanceRepository` (Postgres) |
| Data access | `EESAPIService` → `EESClientRepository` | `DapperRepository<T>` → Npgsql |
| Store | EES API, `HybridCache` | Postgres `v_*` materialised views built from `datamap.csv` |
