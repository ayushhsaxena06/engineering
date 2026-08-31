# Submission — Valocity Engineering Test

Branch: **`exercise-solution`**

## Exercise 1 — Code Review

Full review of `CodeToReview.cs` in **[`docs/code-review.md`](docs/code-review.md)**.

PR-style: a summary + top-3 issues, then findings grouped by the brief's five dimensions
(correctness, style, design, performance, maintainability) with a severity and a suggested fix
for each, plus an illustrative rewrite. The file itself is **unchanged** — the deliverable is the
review.

Headline findings: a compile-breaking `using` typo; `Random.Next(0, 1)` that can only ever return
`0` (so "Betty" is dead code); a `> 255` truncation branch whose result is discarded; `* 356`
instead of `365`; a catch-and-rethrow that destroys the stack trace.

## Exercise 2 — Gilded Rose Kata

Refactored `UpdateQuality()` in `src/GildedRose.Console/Program.cs` and added the **Conjured**
rule. `Item`, the `Items` property, and `Program.Main` are untouched (`git diff` confirms).

**Approach — tests first:**

1. **Characterization tests** (`src/GildedRose.Tests/GildedRoseTests.cs`) written and run against
   the *original* code to pin its behaviour.
2. **Refactor** to `Categorize(name)` → `switch(category)` → `Increase`/`Decrease(item, amount)`,
   re-running the suite after each step. No behavioural change.
3. **Conjured** category added (`name.Contains("Conjured")`): −2 Quality/day, −4/day once expired,
   never below 0. Tests updated to the new expectation.

**Result:** `build.bat` green — 0 warnings, **32 tests passing**.

| Item (2-day sample run) | Day 0 | Day 1 | Day 2 |
|---|---|---|---|
| +5 Dexterity Vest | 10 / 20 | 9 / 19 | 8 / 18 |
| Aged Brie | 2 / 0 | 1 / 1 | 0 / 2 |
| Elixir of the Mongoose | 5 / 7 | 4 / 6 | 3 / 5 |
| Sulfuras, Hand of Ragnaros | 0 / 80 | 0 / 80 | 0 / 80 |
| Backstage passes | 15 / 20 | 14 / 21 | 13 / 22 |
| Conjured Mana Cake | 3 / 6 | 2 / **4** | 1 / **2** |

## Supporting documents

| Doc | Contents |
|---|---|
| [`docs/README-analysis.md`](docs/README-analysis.md) | What the repo is; rules; constraints; ambiguities |
| [`docs/plan.md`](docs/plan.md) + [`docs/tasks/`](docs/tasks/) | Phase breakdown (0 setup → 5 docs) with acceptance criteria |
| [`docs/code-review.md`](docs/code-review.md) | Exercise 1 deliverable |
| [`docs/assumptions.md`](docs/assumptions.md) | Every implicit decision, with its basis |
| [`docs/design-decisions.md`](docs/design-decisions.md) | Why `switch` over Strategy; clamping; test shape; ordering |
| [`docs/trade-offs.md`](docs/trade-offs.md) | What each decision cost |
| [`docs/ai-usage.md`](docs/ai-usage.md) | Where generative AI was used and how it was verified |

## Build & test

```
build.bat            # restore, clean, build (Release), test — one shot
# or
dotnet test GildedRose.sln -c Release
```

Built and tested with .NET SDK 9.0.305 against the `net8.0` target (README asks for the 8.0 SDK;
see `docs/assumptions.md` #7).
