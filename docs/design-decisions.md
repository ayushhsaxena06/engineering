# Design Decisions

## 1. Characterization tests before any refactor

`src/GildedRose.Tests/GildedRoseTests.cs` was written **first** and run against the untouched
legacy `UpdateQuality` (28 assertions, all green). Only then was the method refactored, re-running
the suite after every change. The tests — not a reading of the old code — are the definition of
"correct".

## 2. Kept `UpdateQuality` and `Items` as instance members

The README permits making them `static`. Doing so would force edits to `Program.Main`
(`new Program { Items = … }` object-initialiser and `app.UpdateQuality()`), widening the diff for
no functional gain. Instance members were kept; the diff is confined to the body of
`UpdateQuality` plus new private helpers.

## 3. `switch` on a category enum, not the Strategy pattern

There are five fixed, closed item categories and the behaviour of each is 1–4 lines. A
`switch` over a `Categorize(name)` enum is the least ceremony that still separates
*classification* from *rules*:

```
UpdateItem(item)
 ├─ Categorize(name) -> Category            // the only place item names appear
 └─ switch(category) -> per-category rule    // SellIn--, then Increase/Decrease by an amount
```

A Strategy/`IUpdater` per category was considered and rejected: it adds a type, a registry and
indirection to support an extension point the kata does not ask for. If items ever gain
data-driven rules, the `switch` is a mechanical lift to a dictionary of strategies.

## 4. Two clamping helpers own the 0–50 invariant

`Increase` / `Decrease` are the only places `Quality` is mutated. Each checks the bound first and
then clamps, so:

- no rule branch can push Quality past 50 or below 0;
- an already-out-of-range value is left alone (faithful to the legacy `if (Quality < 50)` /
  `if (Quality > 0)` guards).

## 5. "Conjured" recognised by substring

`Categorize` matches the three legendary/special items by exact name (as the legacy did) and
falls through to `name.Contains("Conjured")` before defaulting to `Normal`. This makes the rule
apply to any conjured product, not just `"Conjured Mana Cake"`. See
[`assumptions.md`](assumptions.md) #1.

## 6. Ordering: `SellIn--` then check `< 0`

The legacy code adjusted Quality using the *pre-decrement* `SellIn`, then decremented, then
applied a second post-expiry adjustment. The refactor decrements once up front and branches on
the new `SellIn`. The threshold constants were shifted accordingly
(`SellIn < 11 / < 6` on the old value ≡ `SellIn < 10 / < 5` on the new value), which the
Backstage theory rows verify exactly (e.g. `SellIn 11 -> +1`, `SellIn 10 -> +2`).

## 7. Test shape

`[Theory]` + `[InlineData]` per item category (readable rows, one behaviour each) plus one
`[Fact]` golden-master over the real sample inventory after two days. The golden master catches
cross-item regressions the per-category rows might miss.
