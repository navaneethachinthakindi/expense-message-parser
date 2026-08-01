# Expense Message Parser

A small full-stack exercise: a .NET 8 Web API that extracts tagged fields from free-text
emails (embedded XML "islands" and standalone marked-up fields), validates them, and
calculates sales tax on the extracted `<total>`; plus a React UI that submits text to the
API and displays the result.

## Scenario recap

Incoming emails may contain data marked up as:

- Embedded XML **islands**, e.g. `<expense><cost_centre>DEV632</cost_centre><total>35,000</total><payment_method>personal card</payment_method></expense>`
- Standalone marked-up fields scattered through prose, e.g. `<vendor>...</vendor>`, `<description>...</description>`, `<date>...</date>`

Failure handling:

| Condition | Behaviour |
|---|---|
| An opening tag has no matching closing tag (or a closing tag doesn't match what's open) | Entire message rejected |
| `<total>` is missing | Entire message rejected |
| `<cost_centre>` is missing | Not rejected — `costCentre` defaults to `"UNKNOWN"` |

## Architecture

```
src/
  ExpenseMessageParser.Domain/       tokenizer, validation rules, tax strategy, core model — no framework dependencies
  ExpenseMessageParser.Application/  MessageParsingService orchestration, configuration options
  ExpenseMessageParser.Api/          ASP.NET Core Web API host — controller, DI wiring, DTOs
tests/
  ExpenseMessageParser.Tests/        xUnit unit tests covering Domain, Application and the Api controller
client/
  expense-message-parser-ui/         Webpack + React + TypeScript frontend, with a Playwright e2e test
```

Dependencies point inward: `Api -> Application -> Domain`.

### Design pattern

**Chain of Responsibility** drives the failure-condition checks: each rule (`IValidationRule`,
e.g. `MissingTotalRule`) evaluates one independent condition against the extracted fields and
can reject the message. New failure conditions are added as a new class and a one-line DI
registration — `MessageParsingService` never changes. This matches the shape of the spec
directly: a small, likely-to-grow list of pass/fail checks over the same extracted data.

**Strategy** covers the one genuinely variable piece of business logic: `ITaxCalculator`
(implemented by `PercentageTaxCalculator`) isolates the tax-inclusive → tax/ex-tax
calculation and its rate behind an interface, swappable and configurable independently of
everything else.

The tag scanner (`TagTokenizer`) is a **stack-based scanner**, not a regex or an XML parser:
the input is free text with embedded tag "islands", not one well-formed document. A stack
lets nested tags (e.g. `<cost_centre>` inside `<expense>`) each yield their own token, and a
non-empty stack at end-of-scan is exactly how "opening tag with no closing tag" is detected.

### SOLID

- **SRP** — the tokenizer only tokenizes; each rule checks one condition; `PercentageTaxCalculator`
  only computes tax; `MessageParsingService` only orchestrates; `MessagesController` only
  translates HTTP ⇄ service calls.
- **OCP** — new tag types, validation rules, or tax strategies are added as new classes plus a
  DI registration line in `Program.cs`, without touching `MessageParsingService`.
- **LSP** — any `IValidationRule` / `ITaxCalculator` implementation is substitutable through its
  interface.
- **ISP** — small, single-purpose interfaces (`ITagTokenizer`, `IValidationRule`, `ITaxCalculator`)
  instead of one large service contract.
- **DIP** — `MessageParsingService` and `MessagesController` depend only on abstractions,
  composed in `Program.cs`'s DI container.

### Logging

[Serilog](https://serilog.net/) (`Serilog.AspNetCore` + `Serilog.Sinks.File`) is wired up in
`Program.cs` via `UseSerilog(...)`, reading everything from the `"Serilog"` section of
`appsettings.json`/`appsettings.Development.json`. It replaces ASP.NET Core's default
providers entirely, so every `ILogger<T>` call in the app — no code changes needed elsewhere —
flows through it. Two layers, both structured (message templates with named placeholders, not
string interpolation):

- **Business outcome** — `MessageParsingService` logs via `ILogger<MessageParsingService>`:
  a `Debug` line noting the input length, a `Warning` with the error code/reason whenever a
  message is rejected, and an `Information` line with the extracted totals on success. The
  Domain project stays framework-agnostic and does no logging of its own — this is a
  deliberate Application-layer boundary, consistent with the rest of the architecture.
- **HTTP requests** — `Program.cs` calls `UseSerilogRequestLogging()` for one structured line
  per call (method, path, status code, elapsed time).
- In both layers, **request/message bodies are never logged** — the raw text is the source
  email and may contain personal or financial details, so only structured, non-sensitive
  fields (error codes, cost centre, totals, HTTP metadata) are recorded.

**Where logs go:** every configured sink gets everything — the console (stdout of whatever
process runs the app) *and* rolling files at `logs/expense-message-parser-YYYYMMDD.log`
(relative to the API's working directory), one file per day, with the 14 most recent kept.
`appsettings.Development.json` only overrides the minimum level to `Debug`; it doesn't repeat
the sinks, since ASP.NET Core's config layering merges by key and leaves the base file's
`WriteTo` array untouched. `logs/` is git-ignored.

Log levels are configured in `appsettings.json` (`Warning`+ for ASP.NET Core's own framework
noise, `Information` for the app and the HTTP logging middleware) and loosened to `Debug` in
`appsettings.Development.json`.

## Assumptions / interpretations

The PDF explicitly leaves naming, style and structure open to interpretation. Choices made here:

- Tag matching is case-insensitive, tags carry no attributes, and values are trimmed of
  surrounding whitespace/newlines.
- Every well-formed open/close pair is tokenized, including nested ones. Only the known leaf
  fields (`cost_centre`, `total`, `payment_method`) are mapped onto typed response properties;
  any other **leaf** tag found (e.g. `vendor`, `description`, `date`) is surfaced in an
  `additionalFields` dictionary rather than dropped, to show extraction isn't hard-coded to a
  fixed schema. Wrapper/container tags whose value itself contains nested markup (e.g. the
  outer `<expense>` island) are not included in `additionalFields`, since their raw value isn't
  a meaningful flat field.
- A closing tag that doesn't match the tag currently open (mismatched/out-of-order) is treated
  as a structural error and rejected under the same "unclosed tag" failure condition.
- `<total>` is parsed after stripping thousands separators (`,`). A non-numeric or negative
  `<total>` is treated the same as a missing one (rejected under `MISSING_TOTAL`) — the PDF
  doesn't cover this case explicitly.
- The tax rate is configurable (`TaxSettings:Rate` in `appsettings.json`), defaulting to
  **0.15 (15%, NZ GST)**. The PDF doesn't specify a jurisdiction or rate, so this is called out
  explicitly as an assumption — change it in configuration for a different rate.
- `TotalExcludingTax = Total / (1 + Rate)`, `SalesTax = Total - TotalExcludingTax` (the
  extracted `<total>` is tax-inclusive, per the spec).

## API

`POST /api/messages/parse`

Request:

```json
{ "text": "...raw email or text block..." }
```

Success — `200 OK`:

```json
{
  "costCentre": "DEV632",
  "total": 35000.00,
  "salesTax": 4565.22,
  "totalExcludingTax": 30434.78,
  "paymentMethod": "personal card",
  "additionalFields": {}
}
```

Rejected message — `422 Unprocessable Entity`:

```json
{ "errorCode": "MISSING_TOTAL", "message": "The message does not contain a <total> field." }
```

`errorCode` is one of `MISSING_TOTAL` or `UNCLOSED_TAG`. An empty/missing `text` field returns
`400 Bad Request` instead, since that's a malformed request rather than a rejected message.

## Running it

Requires the .NET 8 SDK and Node.js (18+) — this repository was authored without either
installed locally, so nothing here has been built or run yet; install both before following
the steps below.

### Backend

```bash
dotnet build
dotnet test
dotnet run --project src/ExpenseMessageParser.Api
```

The API listens on `http://localhost:5080` (see `src/ExpenseMessageParser.Api/Properties/launchSettings.json`)
with Swagger UI at `/swagger` in the Development environment.

### Frontend

```bash
cd client/expense-message-parser-ui
npm install
npm run dev
```

Open `http://localhost:5173`. The dev server is pre-configured (`.env.development`) to call
the API at `http://localhost:5080` — make sure the backend is running first.

### End-to-end test (optional, per the brief)

With the backend already running on `http://localhost:5080`:

```bash
cd client/expense-message-parser-ui
npx playwright install --with-deps chromium   # first time only
npm run test:e2e
```

`playwright.config.ts` starts the frontend dev server automatically; it does not start the
backend, since the e2e test exercises the real API integration end-to-end.
