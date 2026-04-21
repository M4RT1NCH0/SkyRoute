# SkyRoute — Claude Code Context

## What this project is

A full-stack flight search and booking platform built as a technical challenge.
Two user flows: **Flight Search** (aggregated across providers) and **Booking** (passenger details → confirmation reference).
Spec lives in `skyroute_spec.md` at the repo root.

---

## Repository layout

```
SkyRoute/
├── SkyRoute.sln
├── skyroute_spec.md              # Original requirements — source of truth for business rules
├── README.md
│
├── SkyRoute.Domain/              # Entities, Enums — no dependencies on other layers
│   ├── Entities/                 # Airport, Flight, FlightResult, Booking, Passenger
│   └── Enums/                   # Provider, CabinClass, DocumentType
│
├── SkyRoute.Application/         # Business logic — depends only on Domain
│   └── Flights/
│       ├── IFlightProvider.cs
│       ├── FlightSearchService.cs
│       ├── Providers/            # GlobalAirProvider, BudgetWingsProvider
│       └── Pricing/              # IPricingStrategy, GlobalAirPricingStrategy, BudgetWingsPricingStrategy
│   └── Bookings/
│       ├── IBookingRepository.cs
│       └── BookingService.cs
│
├── SkyRoute.Infrastructure/      # Implementations — depends on Application + Domain
│   ├── InMemoryBookingRepository.cs
│   └── SeedData/AirportSeed.cs
│
├── SkyRoute.Api/                 # ASP.NET Core Web API — depends on Application + Infrastructure
│   ├── Controllers/              # AirportsController, FlightsController, BookingsController
│   ├── DTOs/                     # Request/response shapes (separate from Domain entities)
│   └── Program.cs
│
├── SkyRoute.Tests/               # xUnit — depends on Application + Infrastructure
│   ├── Pricing/                  # GlobalAirPricingStrategyTests, BudgetWingsPricingStrategyTests
│   └── RouteClassificationTests.cs
│
└── skyroute-frontend/            # Angular 19 SPA
    ├── proxy.conf.json           # /api → http://localhost:5000
    └── src/app/
        ├── core/
        │   ├── models/           # TypeScript interfaces matching API contracts
        │   └── services/         # AirportService, FlightService, BookingService
        ├── features/
        │   ├── search/           # SearchPageComponent (form + results + sort)
        │   └── booking/          # BookingPageComponent, BookingConfirmationComponent
        └── shared/pipes/         # DurationPipe, MoneyPipe
```

---

## How to run

```bash
# Backend — http://localhost:5000
cd SkyRoute.Api
dotnet run --launch-profile http

# Frontend — http://localhost:4200
cd skyroute-frontend
npm install   # only needed first time
npm start

# Tests
dotnet test SkyRoute.Tests
```

---

## Business rules (critical — never change without spec review)

### Pricing

| Provider | Rule |
|---|---|
| GlobalAir | `final = Round(baseFare × 1.15, 2, MidpointRounding.AwayFromZero)` |
| BudgetWings | `final = Max(Round(baseFare × 0.90, 2, MidpointRounding.AwayFromZero), 29.99m)` |

- Calculated **per passenger**, then multiplied by `passengerCount` for totals.
- Always `MidpointRounding.AwayFromZero` (half-up). Never `ToEven` (banker's rounding).

### Route classification

- **Domestic**: `origin.Country == destination.Country`
- **International**: `origin.Country != destination.Country`
- Drives document type on both backend (re-validated) and frontend (label + validator switch).

### Document validation

| Route | Label | Backend regex | Frontend regex |
|---|---|---|---|
| International | Passport Number | `^[A-Z0-9]{6,9}$` (ignore case) | `/^[A-Z0-9]{6,9}$/i` |
| Domestic | National ID | `^\d{7,10}$` | `/^\d{7,10}$/` |

Backend always re-validates — never trust frontend document type or format.

### Sorting (frontend-only)

Four options: price asc, price desc, duration asc, departure asc.
Sort is a pure `computed()` over the fetched array. **Never trigger a new API call on sort change.**

---

## Coding standards

### C# / .NET

- Target framework: **net10.0** across all projects.
- Use **primary constructors** for DI (`public class MyService(IFoo foo)`).
- **Records** for immutable value objects if added; `init`-only properties on entities.
- DTOs live in `SkyRoute.Api/DTOs/` — never expose domain entities directly from controllers.
- Return `ValidationProblem()` (RFC 7807 `ProblemDetails`) for all 400 errors.
- Async all the way: `Task<T>` + `CancellationToken ct` on every I/O method.
- No `var` when the type isn't obvious from the right-hand side.
- Collection expressions (`[.. items]`) over `new List<T>()` where idiomatic.

### Adding a new provider (the right way)

1. Create `SkyRoute.Application/Flights/Providers/NewAirProvider.cs` implementing `IFlightProvider`.
2. Create `SkyRoute.Application/Flights/Pricing/NewAirPricingStrategy.cs` implementing `IPricingStrategy`.
3. Add the provider-to-strategy mapping case in `FlightSearchService.GetProviderForStrategy`.
4. Register both in `Program.cs` with `AddTransient`.
5. **Do not modify** any existing provider or strategy class.

### Angular / TypeScript

- Angular **19**, standalone components only — no `NgModule`.
- **Signals** (`signal()`, `computed()`) for reactive state; `BehaviorSubject` only for streams that need `.next()` externally.
- **Reactive Forms** (`FormBuilder`) for all forms — no template-driven forms.
- HTTP calls live exclusively in `core/services/` — components never call `HttpClient` directly.
- Lazy-loaded routes via `loadComponent` — keep the initial bundle small.
- SCSS component styles are scoped; global tokens (colors, card, btn, etc.) go in `src/styles.scss`.
- No `any` types — use the interfaces in `core/models/`.
- Pipes must be `standalone: true` and declared in `shared/pipes/`.

### Shared style rules (both languages)

- No comments explaining *what* the code does — only *why* (non-obvious constraints, workarounds).
- No trailing summaries or boilerplate docstrings.
- Small, single-responsibility files.
- No feature flags, no backwards-compat shims — just change the code.

---

## Testing

- Test framework: **xUnit** (backend only; Angular tests not scaffolded).
- Unit tests for all pricing strategy edge cases — especially BudgetWings floor and GlobalAir rounding.
- Test file mirrors source: `SkyRoute.Tests/Pricing/` for pricing, etc.
- Use `[Theory]` + `[InlineData]` for table-driven cases.
- Do **not** mock `AirportSeed` — import it directly for route classification tests.
- Run `dotnet test` before marking any backend task complete.

---

## API contracts (do not break without versioning)

### `GET /api/airports` → `200 Airport[]`
### `POST /api/flights/search` → `200 FlightSearchResponse`

Request: `{ origin, destination, departureDate (yyyy-MM-dd), passengers (1-9), cabinClass }`
Response: `{ isInternational, currency, results: FlightResult[] }`

### `POST /api/bookings` → `201 CreateBookingResponse`

Request: `{ flight: BookingFlightDto, passengerCount, passengers: PassengerDto[] }`
Response: `{ bookingReference, totalPrice, currency, createdAt }`

Booking reference format: `SR-` followed by 8 uppercase alphanumeric chars (e.g. `SR-7K2P9QX4`).

### `GET /api/bookings/{reference}` → `200 Booking | 404`

---

## Validation summary

| Field | Rule |
|---|---|
| origin / destination | Known airport code; must differ |
| departureDate | Today or future (compare UTC dates) |
| passengers | Integer 1–9 |
| cabinClass | `Economy` \| `Business` \| `First` |
| fullName | Non-empty, trimmed length ≥ 2 |
| email | Valid email (RFC-5322 approximation) |
| documentNumber | Route-dependent (see Business rules above) |

Backend re-validates **all** fields — never skip backend validation because the frontend already checked.

---

## Infrastructure notes

- **Storage**: `InMemoryBookingRepository` backed by `ConcurrentDictionary`. Data lost on restart. To swap to a real DB, implement `IBookingRepository` and replace the `AddSingleton` registration in `Program.cs`.
- **CORS**: `http://localhost:4200` is the only allowed origin. Add origins in `Program.cs` if needed.
- **Proxy**: Angular dev server proxies `/api/*` → `http://localhost:5000` via `proxy.conf.json`. No change needed when running locally.
- **Seed data**: `AirportSeed.cs` is the single source of airport truth — both backend validation and frontend dropdowns ultimately derive from it (frontend loads airports via `GET /api/airports`).

---

## Known limitations (do not silently work around without flagging)

- Pricing re-computation on booking trusts `pricePerPassenger` from the request body rather than re-deriving from provider rules. A price manipulation attack is theoretically possible. Fix: send `baseFare` in the booking request and re-apply the pricing strategy server-side.
- Only the lead passenger's details are collected (one passenger form). Full multi-passenger support would require a form array.
- BudgetWings intentionally returns no First class flights — useful for testing the empty-state UI path.
- Mock provider data is deterministic (seeded from a hash of the route) — same search always returns the same flights.
