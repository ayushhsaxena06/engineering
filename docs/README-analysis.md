# README Analysis

Source: `README.md` @ `3af3ee8`. No code read or changed for this document.

## 1. Purpose of the repository

A **recruitment assessment**, not a product. It contains two independent exercises for
intern / software-engineer candidates. What is graded (per the "Use of Generative AI" and
"What We're Looking For" sections): engineering judgement, problem-solving approach, and
technical communication — **not** volume of features delivered.

## 2. Submission mechanics (apply to both exercises)

| Requirement | Detail |
|---|---|
| Fork first | Fork to your own GitHub account **before** starting. `origin` in the current clone is upstream — cannot push. |
| Commit regularly | Small commits, clear descriptive messages showing progress. |
| Supporting docs | Assumptions, design decisions, trade-offs. |
| Document AI usage | Where and why AI assistance was used; must be able to defend all code. |
| Share | Send the fork link when done. |

## 3. Exercise 1 — Code Review

- **Target:** `CodeToReview.cs` (repo root; not part of any project, never compiled).
- **Task:** review it as if it were a colleague's pull request.
- **Dimensions to cover:** correctness / bugs, style & naming conventions, design patterns &
  best practices, performance, maintainability & readability.
- **Format:** whatever you'd normally use — inline comments, summary comment, or a separate doc.
- **Assessed on:** attention to detail, C# best-practice knowledge, constructive communication,
  problem-solving.
- **Output is prose, not code.** Do not modify `CodeToReview.cs`.

## 4. Exercise 2 — Gilded Rose Refactoring Kata

- **Target:** `UpdateQuality()` in `src/GildedRose.Console/Program.cs` (~functionality starts
  ~line 40; file is 106 lines incl. the `Item` class).
- **New feature:** `"Conjured"` items degrade in Quality **twice as fast** as normal items.

### Domain rules (from README)

| Item class | SellIn behaviour | Quality behaviour |
|---|---|---|
| Normal | −1/day | −1/day; −2/day after sell-by; floor 0 |
| Aged Brie | −1/day | +1/day (faster after sell-by, by kata convention); cap 50 |
| Sulfuras (legendary) | never changes | fixed at 80, never changes |
| Backstage passes | −1/day | +1/day; +2 when SellIn ≤ 10; +3 when SellIn ≤ 5; →0 after concert (SellIn < 0); cap 50 |
| **Conjured** (new) | −1/day | −2/day; −4/day after sell-by; floor 0 |

Global: Quality is **0–50** for every item **except** Sulfuras (80).

### Constraints

- **Do NOT alter** the `Item` class or the `Items` property.
- You **may** make `UpdateQuality` and `Items` `static`.
- All existing behaviour must still be correct after the change.

### Getting started (README)

1. Run `build.bat` from PowerShell.
2. Output should resemble `images/build_output.png` → ready to refactor.

## 5. Ambiguities / assumptions to record in the submission

- **"Conjured" matching:** README quotes `"Conjured"` but the sample item is
  `"Conjured Mana Cake"` → assume **name contains / starts with** "Conjured", not exact match.
- **Aged Brie / Backstage after sell-by:** README doesn't state Brie's post-sell-by rate;
  standard kata = +2/day. Backstage explicitly drops to 0.
- **.NET SDK:** README requires the **8.0 SDK**; only 9.0.305 is installed locally. It builds
  and tests the `net8.0` target cleanly — note this, or install 8.0.
- **Quality already > 50** on input (e.g. via `Items` initialiser): kata convention is not to
  force it down, only to never *increase* above 50. Decide and document.

## 6. Non-goals

- No change to `Program.Main`, the sample `Items` list, `build.bat`, the `.sln`, or `.nuget/`.
- Exercise 1 and Exercise 2 are independent — can be done in either order / parallel branches.
