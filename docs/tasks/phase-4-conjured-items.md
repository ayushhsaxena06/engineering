# Phase 4 — Add "Conjured" Items

**Goal:** implement the one new feature — Conjured items degrade **twice as fast** as Normal.
Test-first, on top of the Phase 3 structure.

## Behaviour spec
| Situation | Normal | Conjured |
|---|---|---|
| Before sell-by | Quality −1/day | Quality −2/day |
| After sell-by | Quality −2/day | Quality −4/day |
| Quality floor | 0 | 0 |
| SellIn | −1/day | −1/day |

Cap/floor rules unchanged; Conjured never interacts with Aged Brie / Backstage / Sulfuras logic.

## Tasks

### 4.1 Failing tests first
- Add `[Theory]` rows for Conjured: before sell-by, on sell-by, after sell-by, floor at 0,
  Quality never negative.
- Use `"Conjured Mana Cake"` **and** a bare `"Conjured Widget"` to lock the matching rule.
- Update the Phase 2 test that asserted Conjured == Normal (it should now fail → flip it).

### 4.2 Implement
- Add a `Conjured` branch to the classifier from Phase 3 (name **contains** `"Conjured"` —
  case-sensitive per README; document the choice).
- Reuse the Normal degradation path with a ×2 multiplier rather than duplicating logic.

### 4.3 Verify
- `dotnet test` — all green, including the full Phase 2 matrix.
- `dotnet run --project src/GildedRose.Console` — sanity check output.

## Acceptance criteria
- [ ] New Conjured tests exist and pass; the old "Conjured == Normal" assertion is removed/flipped.
- [ ] All other characterization tests still green (no regression).
- [ ] `Item` / `Items` diff empty.
- [ ] Matching rule ("contains 'Conjured'") documented in `docs/design-decisions.md`.
- [ ] `build.bat` green.

## Effort: ~1–1.5 h
