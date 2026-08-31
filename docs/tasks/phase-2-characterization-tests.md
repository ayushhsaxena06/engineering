# Phase 2 — Characterization Tests (Exercise 2 safety net)

**Goal:** pin the **current** behaviour of `UpdateQuality()` with xUnit tests before touching it.
Tests are new files under `src/GildedRose.Tests/` — `Program.cs` is **not** changed in this phase.

## Tasks

### 2.1 Make behaviour observable
- `UpdateQuality` and `Items` are `public` on `Program`; a test can `new Program { Items = ... }`,
  call `UpdateQuality()`, and assert on `Items`. Confirm no access change is needed.
- If a change *is* needed, the README permits making `UpdateQuality` / `Items` `static` — but
  defer any such edit to Phase 3 and note it here.

### 2.2 Test matrix (assert Quality & SellIn after N days)
| Category | Cases |
|---|---|
| Normal ("+5 Dexterity Vest", "Elixir of the Mongoose") | before sell-by; on sell-by day; after sell-by (−2); Quality floor at 0 |
| Aged Brie | increases; after sell-by; cap at 50 |
| Sulfuras | SellIn & Quality never change (incl. SellIn 0, Quality 80) |
| Backstage passes | +1 (>10); +2 (≤10); +3 (≤5); →0 after concert; cap 50 near concert |
| "Conjured Mana Cake" | **current** behaviour only — today it is treated as Normal. Record that. |

### 2.3 Style
- One `[Theory]` per category with `[InlineData]` rows, or golden-master: run the sample `Items`
  list for ~20 days and snapshot the output string.
- Prefer a small helper: `static Item AfterDays(Item start, int days)`.

### 2.4 Baseline
- `dotnet test` — all green against **unmodified** `Program.cs`.
- Commit as "characterization tests for current UpdateQuality behaviour".

## Acceptance criteria
- [ ] `git diff` shows only new test files (and, if unavoidable, a documented visibility tweak).
- [ ] Tests cover every row of the matrix and all pass.
- [ ] Conjured is asserted at its *current* (Normal) behaviour, with a comment that Phase 4 changes it.
- [ ] `build.bat` green.

## Effort: ~2–3 h
