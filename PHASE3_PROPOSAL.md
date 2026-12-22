# Phase 3 – Index Page Redesign Implementation Proposal

**Status**: PROPOSAL — Awaiting explicit approval before any implementation begins

**Prerequisites**: Phase 2 (PR #382) merged to Development — ✅ **COMPLETED**

---

## 1. Scope (from Executive Summary)

**Phase 3**: Index page redesign — dashboard hero + summary cards

**Source**: Redesign/10 - Executive Summary.md, Phase 3 in recommended implementation phases

---

## 2. Objectives

1. **Redesign Home page (`/Index`)** with dashboard hero section and summary cards
2. **Apply Phase 2 layout shell** (sidebar/drawer/breadcrumb) — already implemented
3. **Use existing shared components** (`_StatCard`, `_PageHeader`, `_DataTable`, etc.)
4. **Maintain responsive behaviour** per Phase 2 breakpoints (Desktop ≥992px, Tablet 768–991px, Mobile <768px)
5. **Preserve all `--ril-*` design tokens** — no new tokens
6. **No API changes required** — uses existing endpoints

---

## 3. Page-Level Changes

### `/Index` (Home Page)

| Element | Current | Proposed |
|---------|---------|----------|
| **Hero** | Minimal landing page | Dashboard hero with site branding + key metric summary cards |
| **Content** | Basic category links | Featured summary cards (Statistics, Latest Rallies, Top Drivers, etc.) |
| **Navigation** | Top bar only | Phase 2 sidebar/drawer + breadcrumb (Home = no breadcrumb) |
| **Mobile** | Shrunken desktop | Single-column stacked cards; full-width hero; hamburger drawer |

### Summary Card Types (reusing `_StatCard` component)

1. **Total Rallies** — count from `/rallies` API
2. **Total Drivers** — count from `/people?type=driver` API
3. **Total Cars** — count from `/cars` API
4. **Latest Rally** — most recent from `/rallies` API with link to Rally Profile
5. **Active Clubs** — count from `/clubs` API
6. **Recent Entries** — from `/entries/unseeded` or `/entries/seeded`

---

## 4. Responsive Behaviour (per Phase 2 breakpoints)

| Breakpoint | Layout |
|------------|--------|
| **Desktop (≥992px)** | Hero: 2-col grid (branding + summary cards); 3-col card grid below |
| **Tablet (768–991px)** | Hero: stacked; 2-col card grid; hamburger drawer |
| **Mobile (<768px)** | Hero: stacked; single-col card grid; hamburger drawer; 16px min body text; 44×44px touch targets |

---

## 5. Accessibility (WCAG 2.2 AA)

- **Skip link** already in layout shell (Phase 2)
- **ARIA landmarks**: `main`, `section` with `aria-labelledby`
- **Heading hierarchy**: h1 → h2 → h3
- **Focus visible**: Uses `--ril-link-focus-ring` token
- **Reduced motion**: Respects `prefers-reduced-motion` for card animations
- **Touch targets**: ≥44×44px on all interactive elements

---

## 6. Implementation Plan

### Step 1: Extend `brand.css` (if needed)
- Check if existing tokens cover hero/card spacing, shadows, hover states
- Add only if proven necessary (Phase 1 principle: CSS tokens only, no layout changes)

### Step 2: Update `/Index.cshtml` and `/Index.cshtml.cs`
- Replace current markup with hero + summary card sections
- Use `_StatCard` partial for each card
- Inject data via page model (reuse existing API calls)

### Step 3: Wire data in page model
- Reuse existing typed `IApiClient` (Phase 2 HttpClient pattern)
- Call existing endpoints: `/rallies`, `/people`, `/cars`, `/clubs`, `/entries/unseeded`
- Cache results appropriately (reference data → 1hr cache via ETag)

### Step 4: Responsive testing
- Playwright baseline at 3 viewports × Chromium + WebKit
- Verify zero horizontal overflow
- Verify touch targets ≥44×44px

### Step 5: Real-device verification
- iOS Safari: hero rendering, card stacking, hamburger drawer
- Android Chrome: same + back gesture, orientation change

---

## 7. Out of Scope for Phase 3

- Statistics page redesign (Phase 9)
- Rally/Profile page redesigns (Phases 4, 7)
- Live Results (Phase 4)
- New API endpoints (only if existing demonstrably insufficient)
- Any page other than `/Index`

---

## 8. PR Workflow (established)

1. Branch from `origin/Development` → `task/phase3-index-redesign`
2. Implement only approved Phase 3 scope
3. `dotnet build -c Release` → 0 errors
4. `dotnet format --verify-no-changes` → clean
4. Tests pass (existing + new if any)
5. Playwright baseline at 3 viewports × 2 engines → 0 overflows, accessibility checks pass
6. Real-device verification (user signs off)
7. Commit, push, PR targeting `Development`
8. **Explicit approval required before merge**
9. **No work on Development directly**

---

## 9. Documentation Updates (on completion)

- Update `Redesign/10 - Executive Summary.md` with Phase 3 status
- Append to `Worklog.md`
- Preserve all Phase 1–2 discovery/planning documents

---

## 10. Approval Required

**This proposal requires explicit approval before any implementation begins.**

Please review the scope, responsive behaviour, accessibility requirements, and implementation sequence above. Once approved, I will:

1. Create the task branch from `origin/Development`
2. Implement Phase 3 per this plan
3. Run full verification (build, format, tests, Playwright, real-device)
4. Present PR for merge approval