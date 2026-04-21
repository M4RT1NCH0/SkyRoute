# SkyRoute — Flight Search & Booking Platform

A production-quality flight aggregator built with **Angular** (frontend) and **ASP.NET Core** (backend).

---

## Prerequisites

| Tool | Version |
|------|---------|
| .NET SDK | 10.0+ |
| Node.js | 20+ |
| npm | 10+ |

---

## Running Locally

### 1. Start the Backend

```bash
cd SkyRoute.Api
dotnet run --launch-profile http
```

API will be available at `http://localhost:5000`.

### 2. Start the Frontend

```bash
cd skyroute-frontend
npm install
npm start
```

App will open at `http://localhost:4200`. The dev server proxies `/api/*` requests to `http://localhost:5000` via `proxy.conf.json`.

### 3. Run Tests

```bash
dotnet test SkyRoute.Tests
```

---

## Project Structure

```
SkyRoute/
├── SkyRoute.Api/           # ASP.NET Core Web API (controllers, DTOs, Program.cs)
├── SkyRoute.Application/   # Business logic (providers, pricing strategies, services)
│   └── Flights/
│       ├── IFlightProvider.cs
│       ├── FlightSearchService.cs
│       ├── Providers/       # GlobalAirProvider, BudgetWingsProvider
│       └── Pricing/         # IPricingStrategy, GlobalAirPricingStrategy, BudgetWingsPricingStrategy
├── SkyRoute.Domain/        # Entities + Enums (Airport, Flight, FlightResult, Booking, Passenger)
├── SkyRoute.Infrastructure/ # InMemoryBookingRepository, AirportSeed
├── SkyRoute.Tests/         # xUnit tests for pricing and route classification
└── skyroute-frontend/      # Angular SPA
    └── src/app/
        ├── core/           # Models + Services (airport, flight, booking)
        ├── features/
        │   ├── search/     # SearchPageComponent (form + results + sorting)
        │   └── booking/    # BookingPageComponent + BookingConfirmationComponent
        └── shared/pipes/   # DurationPipe, MoneyPipe
```

---

## Architecture Decisions

### Strategy Pattern for Pricing

Each provider has its own `IPricingStrategy` implementation:
- `GlobalAirPricingStrategy`: `baseFare × 1.15`, rounded half-up to 2 decimals.
- `BudgetWingsPricingStrategy`: `max(baseFare × 0.90, 29.99)`, floored at USD 29.99.

**Adding a third provider** requires only two new files (`ThirdAirProvider.cs` + `ThirdAirPricingStrategy.cs`) and two `AddTransient` calls in `Program.cs`. No existing code changes.

### Provider Fan-out with `Task.WhenAll`

`FlightSearchService` receives all registered `IFlightProvider` instances via DI's `IEnumerable<IFlightProvider>`, fans out to all in parallel, and merges results. The provider registry is open for extension without touching the search service.

### In-Memory Storage

Bookings are stored in `InMemoryBookingRepository` (a `ConcurrentDictionary`). Data is lost on restart; production would replace this with a real database. The `IBookingRepository` interface makes the swap straightforward.

### Frontend Sorting

Sorting is 100% client-side — `computed()` signal derives a sorted view of the fetched result array. Changing the sort key never triggers a new API call.

### Document Type Switching

When entering the booking page, the component reads `isInternational` from the service state (set by the search page after receiving the API response). The `documentNumber` control's validators are swapped at runtime:
- **International**: `Passport` — alphanumeric, 6–9 characters (`/^[A-Z0-9]{6,9}$/i`)
- **Domestic**: `NationalId` — numeric, 7–10 digits (`/^\d{7,10}$/`)

The backend independently re-validates both document type and format (defense-in-depth).

### One Passenger Form (Lead Passenger)

The spec allows a single passenger form for the lead passenger. This was chosen for simplicity. In a production system one would render one form group per passenger and collect all passengers before posting.

### Pricing Re-computation on Booking

The booking controller trusts `pricePerPassenger` from the request and re-multiplies by `passengerCount` server-side. A more secure approach would re-derive from provider rules using the flight's base fare; this requires storing base fares in the search result and sending them with the booking request. The trade-off was simplicity vs. price manipulation resistance — documented here for a production hardening pass.

### Project Layout (Layered vs. Single Project)

A full Clean Architecture layout (Api / Application / Domain / Infrastructure) was chosen over a single project to demonstrate layer boundaries and make pricing strategies independently unit-testable without referencing HTTP or data concerns. For a 3–4h challenge a single project would also be acceptable.

---

## Trade-offs & Known Limitations

- **No persistence**: bookings survive only while the process is running.
- **Deterministic mock data**: provider data is seeded from a hash of the route — same search always returns the same flights. Real providers would return live data.
- **BudgetWings does not offer First class**: intentional, to exercise the empty-state path.
- **Single passenger form**: only the lead passenger's details are collected (see decision above).
- **No real email validation on the backend**: the `[EmailAddress]` data annotation covers most cases but is not RFC-5322 complete.
- **No pagination**: all results are returned in one response; large datasets would need cursor-based pagination.

## What Would Come Next With More Time

- Persistent database (PostgreSQL via EF Core) with migration scripts.
- One form per passenger in the booking flow.
- Return/multi-city search.
- Auth (JWT) + user booking history.
- E2E tests with Playwright.
- Docker Compose for one-command startup.
