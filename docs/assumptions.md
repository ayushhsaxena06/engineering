# Assumptions

Recorded because the README / kata leaves them implicit.

## Exercise 2 — Gilded Rose

| # | Assumption | Basis |
|---|---|---|
| 1 | **"Conjured" is matched by the item name *containing* the word `"Conjured"`** (case-sensitive, `Ordinal`), not by an exact string. | The rule is phrased generically ("Conjured items"), and the only sample item is `"Conjured Mana Cake"`. A future `"Conjured Sword"` should behave the same. Locked by a test using `"Conjured Widget"`. |
| 2 | **Conjured after the sell-by date degrades by 4/day** (2× the normal post-sell-by rate of 2). | "twice as fast as normal items" applied consistently before *and* after sell-by. |
| 3 | **Aged Brie rises by 2/day once expired**; **Backstage passes drop to exactly 0** after the concert. | Standard kata behaviour; matches the legacy code, which the characterization tests pin. |
| 4 | **Input `Quality` is within 0–50** for every item except Sulfuras (80). Helper methods only ever move Quality *toward* a bound and never past it; they leave an already-out-of-range value untouched (same as the legacy guards). | README: "The Quality of an item is never more than 50". |
| 5 | **Sulfuras `SellIn` is never read or written**, regardless of its starting value. | "never has to be sold". Legacy never decremented it; refactor returns immediately. |
| 6 | The sample `Items` list, `Program.Main`, and the trailing `Console.ReadKey()` are **out of scope** and unchanged. | Only `UpdateQuality` needed to change; `Item` / `Items` are explicitly off-limits. |

## Toolchain

| # | Assumption | Basis |
|---|---|---|
| 7 | Building/testing with the **.NET SDK 9.0.305** is acceptable in place of the README's .NET 8.0 SDK. | Both projects target `net8.0`; `build.bat` runs clean (0 warnings, 32 tests pass) on 9.0.305. Install the 8.0 SDK if exact-runtime parity is required. |
| 8 | Work is delivered on the branch **`exercise-solution`**; `origin` still points at the upstream template (no personal fork was created in this environment). | The grader forks per the README; this branch is the reviewable unit. |
