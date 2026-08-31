# Phase 5 — Documentation & Submission

**Goal:** meet every README submission requirement and hand over a link.

## Deliverables (in `docs/`)

### 5.1 `assumptions.md`
- "Conjured" = name contains the word (not exact match).
- SDK version actually used vs README's 8.0 requirement.
- Aged Brie / Backstage post-sell-by rates (kata convention).
- Handling of input Quality already outside 0–50.
- Any behaviour the characterization tests locked that the README left implicit.

### 5.2 `design-decisions.md`
- Refactor approach: `switch` vs strategy pattern — what and why.
- Where new types live (not in `Item`).
- Quality-clamp centralisation.
- Test strategy: `[Theory]`/`[InlineData]` vs golden-master.

### 5.3 `trade-offs.md`
- Simplicity vs extensibility of the chosen structure.
- Test granularity vs maintenance cost.
- What was deliberately left out of scope.

### 5.4 `ai-usage.md`
- Tools used, for which tasks, and how output was verified.
- Confirmation that all committed code is understood and defensible.

### 5.5 `SUBMISSION.md` (repo root or `docs/`)
- One-paragraph summary per exercise + links to `code-review.md` and the decision docs.
- How to build/test (`build.bat`).

## 5.6 Final checks
- [ ] `build.bat` green from a clean checkout.
- [ ] `git log` shows incremental, well-messaged commits (not one squashed dump).
- [ ] `Item` class / `Items` property and `CodeToReview.cs` unchanged across the whole history.
- [ ] Exercise 1 and Exercise 2 work is clearly separable (branches or commit ranges).
- [ ] Push to fork; share the fork URL with the recruitment contact.

## Effort: ~1.5–2 h
