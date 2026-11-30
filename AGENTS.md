# App-FrontEnd — Development Instructions

**Repository:** `App-FrontEnd`  
**Role:** Public website (SSR Razor Pages) consuming App-API  
**BDH Context:** See root `AGENTS.md` and BDH documents

---

## Application Overview

| Aspect | Detail |
|--------|--------|
| **Framework** | ASP.NET Core 10 Razor Pages (SSR) |
| **Auth** | Entra/CIAM via Microsoft.Identity.Web (cookie + OIDC) |
| **Downstream API** | Delegated token acquisition for App-API (`Api.Read,Api.Write`) |
| **Storage** | **Zero direct access** — all data via App-API HTTP |
| **Caching** | Redis distributed token cache (optional — only if `REDIS_CONNECTION_STRING` set) |
| **Deploy** | Azure Web App Linux (`dev-rallyingislife` / `rallyingislife`) |

---

## Critical Architecture Constraints

1. **Never add direct Table Storage access** — App-FrontEnd consumes App-API only.
2. **App-API base URL configuration standardized** — Single canonical `ApiBaseUrl` key with fail-fast validation. ✅ **R-07 COMPLETED**
3. **Security headers middleware defined but not registered** — Must verify edge headers first (Q11). See ROADMAP R-05/R-06.
4. **Error handling inconsistent** — Some pages throw 500, others swallow exceptions silently. See ROADMAP R-14.
5. **Per-request `HttpClient` creation** — No centralized client with timeout/retry. See ROADMAP R-15.
6. **External URLs rendered without validation** — `LogoUrl`, `Website`, `FlagUrl` used as `href`/`src` without scheme/host allowlist. See ROADMAP R-16.

---

## Project Structure

```
App-FrontEnd/
├── Pages/                # 55 Razor Pages (.cshtml + .cshtml.cs)
├── Pages/Shared/         # _Layout.cshtml, _Layout.cshtml.css, _ViewImports, _ViewStart
├── Models/               # CarItem, ClubItem, UnitItem (shared view models)
├── Middleware/           # SecurityHeadersMiddleware.cs (defined, NOT registered)
├── wwwroot/              # Static assets (css, js, fonts, images, lib)
├── Program.cs            # Entry point, auth, middleware, routes
├── RallyingIsLife.csproj # Project file (net10.0)
└── appsettings*.json     # Logging only (no secrets)
```

### Key Pages & Data Dependencies

| Page | App-API Endpoints Called |
|------|--------------------------|
| `Index` | `/stats` (client-side JS) |
| `Rallies` | `/rallies?page=&size=20` |
| `RallyProfile` | `/profiles/rally?id=`, `/profiles/rally/stages?id=`, `/leaderboard?id=`, `/leaderboard/retirements?id=` |
| `EntryListSeeded` / `EntryListUnseeded` | `/entries/seeded|unseeded?id=` |
| `Leaderboard` | `/leaderboard?id=`, `/leaderboard/entrant?id=&entrantId=` |
| `Retirements` | `/leaderboard/retirements?id=&classId=` |
| `StageClassification` | `/stageclassification?...` |
| `StageProfile` | `/profiles/stage?id=&stageSeq=` |
| `CrewDetail` | `/leaderboard/entrant?id=&entrantId=` |
| `Drivers` / `CoDrivers` | `/people?type=driver|co-driver&q=` |
| `PersonProfile` | `/profiles/person?id=` |
| `Cars` | `/cars/count`, `/cars?...` |
| `CarProfile` | `/profiles/car?id=`, `/leaderboard?id=` (per rally) |
| `Clubs` | `/clubs?page=&pageSize=20` |
| `ClubProfile` | `/profiles/club?id=` |
| `RescueUnits` / `RescueProfile` | `/rescue?page=`, `/profiles/rescue?id=` |
| `RecoveryUnits` / `RecoveryProfile` | `/recovery?page=`, `/profiles/recovery?id=` |
| `CanHelp` | `/helpneeded/cars` |
| `UserProfile` | `GET/PATCH /api/userprofile` (Bearer token) |

---

## Authentication & Authorization

### Microsoft.Identity.Web Configuration (`Program.cs:11-100`)
- **Scheme:** Cookie + OIDC (`OpenIdConnectDefaults.AuthenticationScheme`)
- **Authority:** Entra ID or CIAM (configurable via `CiamTenantName`)
- **Token Cache:** Distributed (Redis if `REDIS_CONNECTION_STRING` set; else in-memory)
- **Downstream API:** Delegated token acquisition for App-API
- **Scopes:** `Api.Read,Api.Write` (from `DownstreamApiScopes` / `ApiScopes` env vars)

### Cookie Configuration (`Program.cs:102-118`)
- Domain: `CookieDomain` env var (e.g., `.loverallying.uk`)
- SameSite: Lax
- Secure: Always
- HttpOnly: true

### OIDC Correlation/Nonce Cookies (`Program.cs:122-142`)
- SameSite: None (cross-site POST to `/signin-oidc`)
- Secure: Always
- Path: `/`

### User Profile Page (`UserProfile.cshtml.cs`)
- `[Authorize]` attribute
- Uses `ITokenAcquisition` to get token for App-API
- `HttpClient` with Bearer token for `GET/PATCH /api/userprofile`

---

## App-API Base URL Configuration (Resolved)

### Previous Inconsistent Patterns (Fixed)
| Pattern | Files | Risk |
|---------|-------|------|
| `Environment.GetEnvironmentVariable("apiRallyingIsLifeBaseURL")` + dev fallback | `Drivers.cshtml.cs:11-13`, `Cars.cshtml.cs:30`, `Rallies.cshtml.cs:7`, `RecoveryProfile.cshtml.cs:5` | Prod may call dev API |
| `IConfiguration["apiRallyingIsLifeBaseURL"]` (empty default) | `ClubProfile.cshtml.cs:14-16`, `UserProfile.cshtml.cs:54` | Missing config → empty base URL |
| `Program.cs` binds `ApiBaseUrl` but pages don't use it | `Program.cs:27-28` | Configuration exists but unused |

### Implemented Fix (R-07 — ✅ COMPLETED)
1. **Single canonical key:** `ApiBaseUrl` (bound via `IConfiguration`)
2. **Fail-fast validation at startup:** Throw if missing/invalid/non-HTTPS
3. **Environment-specific allowlists:**
   - Production: `rallyingislife-api.azurewebsites.net`, `api.loverallying.uk`
   - Development: `dev-rallyingislife-api.azurewebsites.net`
   - Cross-environment protection: Production rejects `dev-*` hosts; Development rejects Production host
4. **All dev fallbacks removed** from page models
5. **All page models** now inject `IConfiguration` and use `_configuration["ApiBaseUrl"]!`
6. **Trailing slash normalized** at validation time
7. **Validated URL registered as singleton** for DI

### Future Work (R-15)
- Use `IHttpClientFactory` typed client with base address from config
- Add timeout/retry policies

---

## Security Headers

### Current State
- `Middleware/SecurityHeadersMiddleware.cs` — **defined but NOT registered**
- Defines: CSP, X-Content-Type-Options, X-Frame-Options, Referrer-Policy, Permissions-Policy, Cross-Origin-*
- `Program.cs` has **no** `UseMiddleware<SecurityHeadersMiddleware>()`

### Required (ROADMAP R-05/R-06)
1. **Verify edge headers first (Q11):** Check Cloudflare/App Service/Front Door for CSP, HSTS, X-Frame-Options
2. **If missing at edge:** Register middleware, bind options, verify CSP with:
   - Entra sign-in origins
   - App-API origin
   - Blob Storage logo origins (`AzureStoragePublicBaseUrl`)

### HSTS
- Enabled outside Development: `Program.cs:166-169` — `app.UseHsts()`

---

## Error Handling (Known Gaps)

| Pattern | Files | Issue |
|---------|-------|-------|
| No try-catch → 500 on API failure | `Clubs.cshtml.cs:10-15` | Poor UX; operational blindness |
| Catch-all → empty list | `Leaderboard.cshtml.cs:48-56`, `StageClassification.cshtml.cs:80-92` | Silent failures; no distinction between empty data and API down |
| Raw upstream errors in UI | `UserProfile.cshtml.cs:80-91,199-223` | Info disclosure to signed-in user |

### Required (ROADMAP R-14)
- Catch `HttpRequestException` / non-success status codes
- Log with correlation ID (request path, status, latency — no PII)
- Render friendly "service unavailable" partial
- Preserve empty-state distinction (genuinely empty vs. error)
- Sanitize user-facing messages; log full detail server-side

---

## External URL Validation (Known Gap)

### Current Usage (Unvalidated)
| Field | Pages | Risk |
|-------|-------|------|
| `LogoUrl` | `ClubProfile.cshtml:9-10`, `RallyProfile.cshtml:38`, `CarProfile.cshtml` | `javascript:` links possible |
| `Website` | `ClubProfile.cshtml:9-10`, `RallyProfile.cshtml:38` | `javascript:` links possible |
| `FlagUrl` | `StageProfile.cshtml:75-110` | `javascript:` links possible |

### Required (ROADMAP R-16)
- Validate all external URLs before rendering
- Allowlist: `https://` only; approved hosts (blob storage, known domains)
- Reject `javascript:`, `data:`, `vbscript:`, relative URLs in `href`/`src`

---

## Known Issues (from Technical Baseline)

| Issue | Classification | Reference |
|-------|----------------|-----------|
| ~~Inconsistent API base URL config~~ | ~~**Verified Vulnerability**~~ | ~~§4.7, R-07~~ ✅ **RESOLVED** |
| Security headers middleware inactive | **Verified Fact** + **Open Question** | §4.4, R-05/R-06 |
| API failures → 500s or silent empty data | **Verified Fact** | §4.8, R-14 |
| UserProfile exposes raw upstream errors | **Verified Fact** | §4.8 |
| Per-request `HttpClient` creation | **Engineering Improvement** | R-15 |
| No input validation (page bounds, search, IDs) | **Engineering Improvement** | R-16 |
| External URLs without scheme/host validation | **Potential Vulnerability** | §4.8, R-16 |
| No automated tests | **Engineering Improvement** | A-07, R-21 |
| No SEO (sitemap, canonical, structured data) | **Engineering Improvement** | R-25 |
| Accessibility gaps | **Engineering Improvement** | R-26 |
| `dotnet format --verify` not run | — | — |

---

## Development Commands

```bash
# Restore
dotnet restore RallyingIsLife.slnx

# Build
dotnet build RallyingIsLife.slnx -c Release

# Publish
dotnet publish RallyingIsLife.csproj -c Release -o ./publish

# Format (once .editorconfig exists)
dotnet format RallyingIsLife.slnx --verify-no-changes

# Run locally
dotnet run --project RallyingIsLife.csproj

# Flags (npm — not in CI)
npm install
npm run build:flags
```

---

## Deployment

| Environment | Branch | App Service | Slot |
|-------------|--------|-------------|------|
| Development | `Development` | `dev-rallyingislife` | Production |
| Production | `main` | `rallyingislife` | Production |

Workflows: `.github/workflows/development_dev-rallyingislife.yml` / `main_rallyingislife.yml`

---

## Required Environment Variables

| Variable | Purpose |
|----------|---------|
| `TenantID` / `AzureAd__TenantId` / `Auth__TenantId` | Entra/CIAM tenant |
| `ClientID` / `AzureAd__ClientId` | Client ID |
| `ClientSecret` / `AzureAd__ClientSecret` | Client secret |
| `CiamTenantName` | CIAM tenant subdomain (optional) |
| `ApiBaseUrl` | **Canonical App-API base URL** (to be standardized — R-07) |
| `ApiClientId` | Downstream API client ID |
| `DownstreamApiScopes` / `ApiScopes` | Delegated scopes (default `Api.Read,Api.Write`) |
| `REDIS_CONNECTION_STRING` | Optional Redis for distributed token cache |
| `CookieDomain` | Cookie domain (e.g., `.loverallying.uk`) |
| `feRallyingIsLifeBaseURL` | CORS origin for App-API |

---

## Links

- Root `AGENTS.md` — Common workflow and standards
- BDH: [[ARCHITECTURE.md]] — Data flows, auth, storage model
- BDH: [[TECHNICAL_BASELINE.md]] — Classified findings (esp. §4.4, §4.7, §4.8)
- BDH: [[ROADMAP.md]] — R-05, R-06, R-07, R-14, R-15, R-16, R-21, R-25, R-26