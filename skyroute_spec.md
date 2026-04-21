# SkyRoute — Flight Search & Booking Module
**Technical Specification (v1.0)**

> Derived from the *Senior Full-Stack Developer Challenge — SkyRoute Travel Platform*.
> This document is a self-contained spec intended to be used as input for code-generation prompts. Each section is independently referenceable.

---

## 1. Project Overview

Build a production-quality slice of **SkyRoute**, a flight aggregator platform. The slice contains two user flows:

1. **Flight Search** — user searches across multiple airline providers and sees a unified, sorted result list.
2. **Booking** — user selects a flight, fills passenger details, and receives a booking reference.

The system must aggregate flights from **multiple providers** (starting with two mocked ones) and apply **provider-specific pricing rules** before presenting a unified result to the user. Architecture must make it easy to onboard additional providers in the future.

---

## 2. Tech Stack

| Layer    | Technology                                          |
|----------|-----------------------------------------------------|
| Frontend | **Angular** (latest stable), TypeScript             |
| Backend  | **.NET** (ASP.NET Core Web API, latest LTS), C#     |
| Storage  | In-memory is acceptable (no DB requirement stated)  |
| Auth     | Not required                                        |
| Deploy   | Local only (no cloud deployment required)           |

---

## 3. Domain Model

### 3.1 Core Entities

**Airport**
- `code` (string, IATA-style, e.g. `"EZE"`, `"JFK"`) — primary key
- `name` (string)
- `city` (string)
- `country` (string, ISO code or name)

**Flight** (provider-native; before pricing aggregation)
- `flightNumber` (string)
- `provider` (enum: `GlobalAir` | `BudgetWings` | future)
- `origin` (airport code)
- `destination` (airport code)
- `departureTime` (ISO 8601 datetime with timezone)
- `arrivalTime` (ISO 8601 datetime with timezone)
- `durationMinutes` (int, derived)
- `cabinClass` (enum: `Economy` | `Business` | `First`)
- `baseFare` (decimal, per passenger, USD)
- `availableSeats` (int)

**FlightResult** (unified, returned to frontend)
- All Flight fields, plus:
- `pricePerPassenger` (decimal, USD, 2 decimals) — after provider pricing rules
- `totalPrice` (decimal, USD, 2 decimals) — `pricePerPassenger × passengerCount`
- `currency` (string, `"USD"`)

**Booking**
- `bookingReference` (string, generated, e.g. 8-char alphanumeric `"A1B2C3D4"`)
- `flightSnapshot` (FlightResult, captured at booking time)
- `passengerCount` (int)
- `passengers` (array of Passenger)
- `totalPrice` (decimal)
- `createdAt` (ISO 8601 datetime, UTC)

**Passenger**
- `fullName` (string)
- `email` (string)
- `documentNumber` (string)
- `documentType` (enum: `Passport` | `NationalId`) — determined by route

### 3.2 Seed Data Requirements

At least **6 airports across at least 2 countries**, hardcoded on both backend and/or frontend as appropriate. Suggested set:

| Code | City         | Country       |
|------|--------------|---------------|
| EZE  | Buenos Aires | Argentina     |
| AEP  | Buenos Aires | Argentina     |
| COR  | Córdoba      | Argentina     |
| JFK  | New York     | United States |
| LAX  | Los Angeles  | United States |
| MIA  | Miami        | United States |

(Final list is free to adjust, but must satisfy the "≥ 6 airports, ≥ 2 countries" constraint.)

---

## 4. Business Rules

### 4.1 Provider Pricing Rules

| Provider      | Rule                                                                                                      |
|---------------|-----------------------------------------------------------------------------------------------------------|
| GlobalAir     | `final = baseFare × 1.15` (15% fuel surcharge). Round final to 2 decimals.                                |
| BudgetWings   | `final = max(baseFare × 0.90, 29.99)`. 10% discount applied to base fare only. Floor at USD 29.99.        |

- Pricing is calculated **per passenger**, then multiplied by `passengerCount` for totals.
- All rounding is to 2 decimal places, half-up.
- Currency is USD throughout.

### 4.2 Route Classification

- A route is **domestic** if origin country == destination country.
- A route is **international** if origin country != destination country.
- Classification is computed from airport metadata and drives document-type behavior (see §5.3.3).

### 4.3 Extensibility Requirement

The pricing and provider-integration layer must be **open for extension**:
- Adding a new provider should not require modifying existing provider code.
- Suggested pattern: `IFlightProvider` interface + per-provider pricing strategy (Strategy pattern) + provider registry resolved via DI.

---

## 5. Functional Requirements

### 5.1 Flight Search

#### 5.1.1 Search Form (Frontend)
Fields, all required:
- **Origin** — dropdown of airports.
- **Destination** — dropdown of airports. Must not equal Origin.
- **Departure date** — date picker. Must be today or in the future.
- **Passengers** — integer, 1–9 inclusive.
- **Cabin class** — `Economy` | `Business` | `First`.

Submit button disabled until form is valid. On submit, frontend calls backend (§6.1).

#### 5.1.2 Search Results Display
Columns / fields to show per result:
- Airline provider
- Flight number
- Departure time
- Arrival time
- Duration (formatted, e.g. `2h 45m`)
- Cabin class
- **Price** — display must clearly show both:
  - `TOTAL` for all passengers (primary, larger/bold)
  - `per person` (secondary, smaller)
  - Example copy: `USD 320.00 total / USD 160.00 per person`

#### 5.1.3 Loading & Empty States
- While the search request is in flight: show a loading indicator.
- If the backend returns an empty result list: show a clear empty state ("No flights match your search.").

### 5.2 Sorting (Frontend-only)

Sort options:
- **Price: low → high**
- **Price: high → low**
- **Duration: shortest first**
- **Departure time: earliest first**

Rules:
- Sorting **must be performed on the frontend** against the already-fetched result set.
- Changing the sort **must not** trigger a new API call.
- Default sort: Price low → high (suggested; confirm in UI).

### 5.3 Booking Flow

#### 5.3.1 Selection
Each search result row has a "Select" / "Book" action that navigates to the booking screen, passing the selected flight context.

#### 5.3.2 Booking Screen Sections
1. **Flight summary** — route (`ORIGIN → DESTINATION`), provider, departure & arrival times, duration, cabin class.
2. **Price breakdown** — `pricePerPassenger × passengerCount = totalPrice`, all labeled.
3. **Passenger details form** — one form per passenger (or a single form if simplifying; scope note below).
   - `fullName` (string, required, non-empty)
   - `email` (string, required, RFC-5322-ish valid email)
   - `documentNumber` (string, required, rules per §5.3.3)
4. **Confirm Booking** button — disabled until all fields valid. On click, POST to booking endpoint.

> **Scope note:** The PDF does not specify whether one form per passenger or a single form suffices. Simplest compliant interpretation: **one passenger details form** (representing the lead passenger). If implementing one form per passenger, document the decision in the README.

#### 5.3.3 Document Type Rule (critical)
Based on the **selected route**:
- **International** (origin country ≠ destination country):
  - Label: `Passport Number`
  - Validation: non-empty; alphanumeric; typical length 6–9 characters (configurable; document regex in code).
- **Domestic** (origin country == destination country):
  - Label: `National ID`
  - Validation: non-empty; country-appropriate format. For simplicity, enforce numeric and reasonable length (e.g. 7–10 digits). Document the rule in code comments / README.

Both the **label and the validation rule must switch automatically** based on the route of the selected flight.

#### 5.3.4 Confirmation
On successful booking POST:
- Backend returns a `bookingReference` (e.g. `"SR-7K2P9QX4"`).
- Frontend shows a confirmation screen/message with the reference and a summary.

---

## 6. Backend API

> Base path suggestion: `/api`. Responses are JSON. All datetimes are ISO 8601. All money values are decimal with 2 fractional digits, currency `USD`.

### 6.1 `GET /api/airports`
Returns the hardcoded list of airports.

**Response 200**
```json
[
  { "code": "EZE", "name": "Ministro Pistarini", "city": "Buenos Aires", "country": "Argentina" },
  ...
]
```

### 6.2 `POST /api/flights/search`
Runs the aggregated search across all registered providers, applies pricing, returns unified results.

**Request body**
```json
{
  "origin": "EZE",
  "destination": "JFK",
  "departureDate": "2026-05-10",
  "passengers": 2,
  "cabinClass": "Economy"
}
```

**Response 200**
```json
{
  "isInternational": true,
  "currency": "USD",
  "results": [
    {
      "provider": "GlobalAir",
      "flightNumber": "GA101",
      "origin": "EZE",
      "destination": "JFK",
      "departureTime": "2026-05-10T22:15:00-03:00",
      "arrivalTime": "2026-05-11T08:40:00-04:00",
      "durationMinutes": 625,
      "cabinClass": "Economy",
      "pricePerPassenger": 862.50,
      "totalPrice": 1725.00,
      "currency": "USD"
    }
  ]
}
```

**Validation / errors**
- `400` if origin == destination, passengers out of 1–9, past date, missing field, or invalid cabin class.
- `200` with empty `results` array if no flights are available (not a 404).

### 6.3 `POST /api/bookings`
Creates a booking.

**Request body**
```json
{
  "flight": {
    "provider": "GlobalAir",
    "flightNumber": "GA101",
    "origin": "EZE",
    "destination": "JFK",
    "departureTime": "2026-05-10T22:15:00-03:00",
    "arrivalTime": "2026-05-11T08:40:00-04:00",
    "cabinClass": "Economy",
    "pricePerPassenger": 862.50
  },
  "passengerCount": 2,
  "passengers": [
    { "fullName": "Ada Lovelace", "email": "ada@example.com", "documentNumber": "AB1234567", "documentType": "Passport" }
  ]
}
```

**Response 201**
```json
{
  "bookingReference": "SR-7K2P9QX4",
  "totalPrice": 1725.00,
  "currency": "USD",
  "createdAt": "2026-04-21T17:30:00Z"
}
```

**Validation / errors**
- `400` if passenger count doesn't match `passengers.length` rule you settle on, missing fields, or document type mismatches route.
- Backend **re-validates** document type against the route (defense-in-depth; don't trust the frontend).
- Backend **re-computes** pricing from `flight.pricePerPassenger` × `passengerCount` — or, better, re-derives from provider rules if the full base flight is sent. Document trade-off in README.

### 6.4 (Optional) `GET /api/bookings/{reference}`
Retrieve a booking by reference. Not required by the PDF; implement only if time allows.

---

## 7. Frontend Architecture (Angular)

### 7.1 Suggested Structure
```
src/app/
  core/
    models/           // TypeScript interfaces matching API contracts
    services/
      airport.service.ts
      flight.service.ts
      booking.service.ts
  features/
    search/
      search-form/           // reactive form
      search-results/        // list/table + sort control
      search-page.component.ts
    booking/
      booking-page.component.ts
      passenger-form/
      booking-confirmation/
  shared/
    pipes/duration.pipe.ts   // minutes → "2h 45m"
    pipes/money.pipe.ts      // consistent USD formatting
```

### 7.2 State
- Search results held in a service or route-scoped component state so the booking page can read the selected flight without a second fetch.
- Use Angular Reactive Forms for both search and passenger forms.
- Route-level guards not required.

### 7.3 Sorting Implementation
- Pure client-side sort over the in-memory result array.
- Sort control is a `<select>` or segmented buttons bound to a signal / BehaviorSubject; results re-render via `computed` or pipe.

### 7.4 Document-Type Switching
- When entering the booking page, compute `isInternational` from the selected flight's origin/destination countries (either passed from search response or re-derived client-side using the airports list).
- Drive the label and validator of the `documentNumber` control accordingly.

---

## 8. Backend Architecture (.NET)

### 8.1 Suggested Structure
```
SkyRoute.Api/                      // ASP.NET Core Web API
  Controllers/
    AirportsController.cs
    FlightsController.cs
    BookingsController.cs
  DTOs/                            // request/response shapes
SkyRoute.Application/
  Flights/
    FlightSearchService.cs         // orchestrates providers, applies pricing
    IFlightProvider.cs
    Providers/
      GlobalAirProvider.cs
      BudgetWingsProvider.cs
    Pricing/
      IPricingStrategy.cs
      GlobalAirPricingStrategy.cs
      BudgetWingsPricingStrategy.cs
  Bookings/
    BookingService.cs
SkyRoute.Domain/
  Entities/                        // Flight, Airport, Booking, Passenger
  ValueObjects/                    // Money, Route
SkyRoute.Infrastructure/
  InMemoryBookingRepository.cs
  SeedData/AirportSeed.cs
```

Layer count is a suggestion — a single project is fine for a 3–4h exercise. Document the trade-off.

### 8.2 Key Design Patterns
- **Strategy pattern** for pricing (one class per provider rule).
- **Provider registry** — `IEnumerable<IFlightProvider>` injected into the search service; fan-out to all providers in parallel (`Task.WhenAll`).
- **DTOs** separate from domain entities at the controller boundary.
- **Validation** via DataAnnotations and/or FluentValidation.

### 8.3 CORS
Enable CORS for the Angular dev server origin (`http://localhost:4200` by default).

### 8.4 Mocked Providers
Each provider returns a deterministic-ish set of 2–5 flights for any (origin, destination, date, cabinClass) tuple. Generate plausible flight numbers, times, durations, base fares, and seat availability. Return empty results for some routes to exercise the empty state.

---

## 9. Validation Rules Summary

| Field              | Rule                                                                 |
|--------------------|----------------------------------------------------------------------|
| origin             | Must be a known airport code.                                        |
| destination        | Must be a known airport code; must differ from origin.               |
| departureDate      | Today or future.                                                     |
| passengers         | Integer, 1 ≤ n ≤ 9.                                                  |
| cabinClass         | One of `Economy`, `Business`, `First`.                               |
| fullName           | Non-empty; trimmed length ≥ 2.                                       |
| email              | Valid email format.                                                  |
| documentNumber     | Route-dependent (see §5.3.3).                                        |

Backend re-validates everything received from the frontend.

---

## 10. Non-Functional Requirements

- **Code quality:** readable, idiomatic Angular/C#, clear naming, small focused components/services.
- **Architecture:** extensible provider integration; pricing rules isolated and unit-testable.
- **Error handling:** backend returns RFC 7807 (`ProblemDetails`) for errors; frontend surfaces friendly messages.
- **Testing:** at least a handful of unit tests around pricing strategies (GlobalAir rounding, BudgetWings floor at $29.99) and route classification. Full coverage is not expected in 3–4h.
- **Logging:** basic request logging is enough.
- **Performance:** no perf targets; avoid obvious N+1 patterns.

---

## 11. Deliverables

1. Working frontend + backend runnable locally (`dotnet run` and `ng serve` or equivalent).
2. Source code in a public/shared Git repository.
3. **README** covering:
   - Prerequisites (Node/.NET versions).
   - How to run frontend and backend.
   - Architecture decisions (why Strategy pattern, project layout, etc.).
   - Trade-offs and known limitations.
   - Anything unfinished + what you would have done with more time.
4. (Implicit) Be prepared for a 45–60 min live walkthrough.

---

## 12. Out-of-Scope / Assumptions

- No real airline API integration — providers are fully mocked.
- No authentication, authorization, or user accounts.
- No persistent database required — in-memory storage is acceptable.
- No cloud deployment.
- No internationalization beyond USD / English.
- Single-currency: USD.
- No payment processing — "Confirm Booking" is the end of the flow.
- Multi-leg, return, or multi-city searches are out of scope — one-way only.
- One passenger form (lead passenger) is acceptable unless you choose otherwise; document the choice.

---

## 13. Acceptance Checklist

Before submitting, verify:

- [ ] Search form validates all fields per §9.
- [ ] Results show both total and per-person prices, clearly distinguished.
- [ ] GlobalAir price = baseFare × 1.15, rounded to 2 decimals.
- [ ] BudgetWings price = max(baseFare × 0.90, 29.99), rounded to 2 decimals.
- [ ] Sorting works for all 4 options, frontend-only, no extra API call.
- [ ] Loading indicator visible during search.
- [ ] Empty state visible when no results.
- [ ] Booking screen shows flight summary + price breakdown.
- [ ] Document field label and validation switch correctly between Passport (international) and National ID (domestic).
- [ ] Confirm Booking returns a booking reference from backend.
- [ ] Adding a hypothetical third provider requires no changes to GlobalAir/BudgetWings code.
- [ ] README includes run instructions, architecture notes, trade-offs.
- [ ] Git repo is accessible to reviewers.
