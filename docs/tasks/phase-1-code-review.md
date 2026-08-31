# Phase 1 — Exercise 1: Code Review

**Goal:** a PR-style review of `CodeToReview.cs`. **Do not modify the file** — output is prose
(`docs/code-review.md`, optionally with a patch suggestion block).

## Tasks

### 1.1 Read & inventory
- Read `CodeToReview.cs` (repo root, namespace `Utility.Valocity.ProfileHelper`).
- Note it is not in any `.csproj` and does not compile as-is.

### 1.2 Categorise findings
Group every finding under the five README dimensions, each with **severity** (blocker / major /
minor / nit) and a **concrete suggested fix**:

1. **Correctness / bugs** — compile errors, logic errors, off-by-one, exception handling.
2. **Style & naming** — identifiers, magic strings, formatting, XML-doc accuracy.
3. **Design & best practices** — types, immutability, single responsibility, testability.
4. **Performance** — allocation in loops, RNG construction, LINQ evaluation.
5. **Maintainability & readability** — dead code, comments, method length, clarity.

### 1.3 Known areas to inspect (confirm each against the file yourself)
- `using` directives — spelling.
- `GetPeople` — RNG construction location; `Random.Next` bounds; parameter naming vs XML doc;
  return type vs XML doc; catch-and-rethrow that loses the original exception.
- Age arithmetic — days-per-year constant.
- `GetMarried` — the `> 255` branch and whether its result is used; the `"test"` short-circuit;
  string concatenation approach.
- `People` — class name/plurality, ctor parameter type vs `DOB` property type, `Under16` naming,
  mutability of `Name` / `DOB`.

### 1.4 Write the review
- `docs/code-review.md`: short summary (overall assessment + top 3 issues), then findings by
  category, then a "suggested rewrite" appendix (illustrative only).
- Tone: constructive, specific, assume good intent. Praise anything done well.

## Acceptance criteria
- [ ] `CodeToReview.cs` unchanged (`git diff` empty for it).
- [ ] Every README dimension has at least one addressed point (or an explicit "no issues found").
- [ ] Each finding has severity + rationale + suggested fix.
- [ ] Review is skimmable in < 5 min and reads as constructive.

## Effort: ~1.5–2 h
