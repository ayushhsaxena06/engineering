# Delivery Plan — Phases & Tasks

Derived from [`README-analysis.md`](README-analysis.md). Planning only — **no code changed**.

## Phase overview

| Phase | Name | Covers | Depends on | Output |
|---|---|---|---|---|
| 0 | [Environment & baseline](tasks/phase-0-environment-baseline.md) | Setup | — | Green `build.bat`, fork, conventions |
| 1 | [Exercise 1: Code review](tasks/phase-1-code-review.md) | Exercise 1 | 0 | `docs/code-review.md` |
| 2 | [Characterization tests](tasks/phase-2-characterization-tests.md) | Exercise 2 safety net | 0 | Passing xUnit suite pinning current behaviour |
| 3 | [Refactor UpdateQuality](tasks/phase-3-refactor-updatequality.md) | Exercise 2 refactor | 2 | Clean `UpdateQuality`, tests still green |
| 4 | [Add Conjured items](tasks/phase-4-conjured-items.md) | Exercise 2 feature | 3 | Conjured rule + tests |
| 5 | [Documentation & submission](tasks/phase-5-documentation-submission.md) | Both | 1, 4 | Assumptions / AI-usage / submission notes, pushed fork |

## Dependency graph

```
0 ─┬─> 1 ───────────────┐
   └─> 2 ──> 3 ──> 4 ──> 5
```

Phase 1 is independent of 2–4 and can run on a parallel branch.

## Sequencing notes

- **Do Phase 2 before Phase 3.** The kata is a refactor under test; changing `UpdateQuality`
  without characterization tests is the main way to fail this exercise.
- Keep Exercise 1 and Exercise 2 on **separate branches / commits** so reviewers can read each.
- Commit at every green step (README: "commit regularly … clear messages").
- Each task file lists its own **acceptance criteria**; a phase is done only when all are met
  and `build.bat` is green.

## Global constraints (all phases)

- Never modify the `Item` class or the `Items` property (Exercise 2).
- Never modify `CodeToReview.cs` (Exercise 1 — deliverable is prose).
- Do not touch `build.bat`, `GildedRose.sln`, `Program.Main`, `.nuget/`, or `NuGet.config`.
- Every behavioural claim must be backed by a test or an explicit documented assumption.
