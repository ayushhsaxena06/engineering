# Phase 3 — Refactor `UpdateQuality()`

**Goal:** replace the nested conditional logic in `src/GildedRose.Console/Program.cs` with a
clear structure — **no behaviour change**. Phase 2 tests stay green after every commit.

## Constraints
- **Do not touch** the `Item` class or the `Items` property (may make `UpdateQuality` / `Items`
  `static` if desired — document why).
- No change to `Program.Main` or the sample `Items` list.
- Behaviour identical to baseline — Phase 2 suite is the oracle.

## Suggested refactor path (each step = one green commit)
1. **Extract per-item loop body** into `private static void UpdateItem(Item item)`.
2. **Introduce guard clauses** — flatten the arrow code; handle Sulfuras first and return.
3. **Name the concepts** — `IncreaseQuality`, `DecreaseQuality` (clamp 0–50 inside), `Expired`.
4. **Split by category** — `switch` on a classifier (`AgedBrie` / `BackstagePass` / `Sulfuras`
   / `Normal`) dispatching to small methods, **or** a strategy/rule type per category.
   - If adding types, keep them in `Program.cs` or a new file in `GildedRose.Console` — not in
     `Item`.
5. **Remove duplication** — the post-sell-by block collapses into "apply the daily delta again
   when expired" for most categories.

## Decision to record
- Strategy pattern vs `switch` expression: for 4 fixed categories a `switch` is simpler; choose
  and justify in `docs/design-decisions.md`.
- Quality clamping: centralise so no path can exceed 50 / drop below 0 (Sulfuras exempt).

## Acceptance criteria
- [ ] Phase 2 tests unchanged and all green.
- [ ] `UpdateQuality` cyclomatic complexity materially reduced; no nesting > 2.
- [ ] `Item` / `Items` diff empty; only `Program.cs` (+ any new non-`Item` file) changed.
- [ ] `build.bat` green; `dotnet run --project src/GildedRose.Console` still prints `OMGHAI!`.

## Effort: ~3–4 h
