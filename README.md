# WeatherReport

REST API that tracks weather observations for a set of districts. Districts are bulk-loaded from an Excel 2003 XML sheet, a background worker polls OpenWeather on a fixed interval, and observations are stored in MySQL and exposed through paginated, time-range-filterable queries.

## Problem

Polling a third-party weather API for hundreds of locations needs bounded concurrency, safe handling of untrusted spreadsheet uploads, and queries that stay fast as the history table grows. This service covers those three pieces with a small layered codebase.

## Architecture

```
WeatherReport (Web API, controllers, problem details)
        |
Application (MediatR handlers, static mappers, XML parsing)
        |
Core (polling worker, weather provider port, options)   Domain (entities, repository contracts)
        |
Infrastructure (EF Core + MySQL, OpenWeather HTTP client)
```

- Repositories expose narrow async interfaces (`IReadRepository`, `IWriteRepository`); handlers depend only on those.
- `WeatherReportService` is a hosted service that resolves its dependencies from a fresh scope per cycle and polls districts with `Parallel.ForEachAsync` bounded by `OpenWeather:MaxConcurrency` (default 4, capped at 32). It is disabled when no API key is configured.
- `DistrictXmlParser` reads uploads with DTD processing prohibited and no external resolver, caps the file at 5 MB, validates ids, title length and coordinate ranges using the invariant culture, and fails the whole upload with a 400 problem response on the first bad row.
- Weather history is indexed on `(DistrictId, RecordedAtUtc)` and `RecordedAtUtc`; list endpoints page in SQL with a maximum page size of 100.

## Quickstart

Requires the .NET 10 SDK and Docker.

```bash
cp .env.example .env            # set OpenWeather__ApiKey and the MySQL password
make docker-up                  # MySQL 8 + API on http://localhost:8080
```

Without Docker, point `ConnectionStrings__DefaultConnectionString` at a MySQL 8 instance, apply migrations with `dotnet ef database update --project Infrastructure --startup-project WeatherReport`, then `make run`.

```bash
make test                       # restore (locked), build Release, run all tests
```

Integration tests start a throwaway MySQL container through Testcontainers, so Docker must be running.

## API

| Method | Route | Notes |
| --- | --- | --- |
| `POST` | `/api/District/upload` | multipart field `XmlData`; returns inserted/updated counts |
| `GET` | `/api/District` | `pageIndex`, `pageSize` |
| `GET` | `/api/WeatherReport` | `pageIndex`, `pageSize`, `districtId`, `from`, `to` (UTC, inclusive) |
| `POST`/`PUT`/`DELETE`/`GET {id}` | `/api/District`, `/api/WeatherReport` | CRUD |

Errors are returned as RFC 7807 problem details: 400 for validation and malformed uploads, 404 for unknown ids.

## Upload format

Excel 2003 XML workbook with a worksheet named `Table1`. Each row has four cells: id, title, latitude, longitude. A non-numeric first row is treated as a header.

## Trade-offs and non-goals

- Uploads are all-or-nothing and saved in one transaction; there is no partial-success report.
- The API has no authentication or rate limiting yet.
- Historic rows are never pruned; retention is out of scope.
- Only OpenWeather is implemented, behind `IWeatherProvider`.
