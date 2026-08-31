# Use of Generative AI

Per the README's "Use of Generative AI" section.

## Tools used

- **Claude Code** (Anthropic's `claude-sonnet-5` model, agentic CLI) — used end-to-end for this
  submission: analysing the README, planning the phases, writing the code review, writing the
  characterization tests, refactoring `UpdateQuality`, implementing the Conjured rule, and drafting
  these documents.

## Where and why

| Area | How AI was used | Human direction / verification |
|---|---|---|
| `docs/README-analysis.md`, `docs/plan.md`, `docs/tasks/*` | AI read `README.md` and produced the phased plan. | Reviewed for scope and sequencing (tests before refactor). |
| `docs/code-review.md` | AI read `CodeToReview.cs` and drafted the PR-style review. | Each finding was checked against the file by hand — line numbers, the `Next(0, 1)` exclusivity bug, the discarded `Substring`, the `* 356` error, etc. |
| `src/GildedRose.Tests/GildedRoseTests.cs` | AI generated the test cases and expected values. | Expected values were hand-traced through the *legacy* algorithm first; the suite was then run against the unmodified code and went green on the first attempt, confirming the traces. |
| `src/GildedRose.Console/Program.cs` refactor | AI restructured the method into `Categorize` + `switch` + `Increase`/`Decrease`. | Behaviour equivalence proven by re-running the 28 characterization assertions after every step; threshold-shift reasoning (`< 11` → `< 10`) checked against the Backstage boundary tests. |
| Conjured feature | AI added the `Conjured` category and its tests. | Verified `Item` / `Items` / `Program.Main` remained byte-for-byte unchanged (`git diff`). |
| A throwaway demo harness (not committed) | AI wrote a small external project referencing the built assembly to print a before/after inventory table, because `Program.Main` ends in `Console.ReadKey()` and can't run headless. | Output cross-checked against the test expectations. |

## Ownership

All committed code is understood and can be explained and defended in interview:

- the legacy algorithm and each of its quirks (double decrement after sell-by, the guarded
  clamps, the pre-decrement threshold checks);
- why the refactor is behaviour-preserving and how the tests prove it;
- the Conjured rule and its edge cases (post-sell-by 4/day, floor at 0, substring matching).

Nothing was accepted without a passing test or a hand trace behind it.
