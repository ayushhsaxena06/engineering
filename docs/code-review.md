# Code Review — `CodeToReview.cs`

**Reviewer notes on PR:** *"Add People / BirthingUnit profile helpers"*
**File:** `CodeToReview.cs` · namespace `Utility.Valocity.ProfileHelper`

---

## Summary

Thanks for getting this up — the intent (a small helper to generate and query `People`) is
clear. I can't approve it yet: **it doesn't compile**, and a few methods don't do what their
names/signatures promise. None of the issues are hard to fix. Biggest three:

1. **Compile error** — `using System.Collegctions.Generic;` (typo) — *blocker*.
2. **`GetPeople` never produces "Betty"** — `random.Next(0, 1)` is always `0` — *major*.
3. **`GetMarried` truncation branch is dead code** and the `"test"` short‑circuit silently
   returns only the first name — *major*.

Detailed findings below, grouped by the review dimensions in the exercise brief.

---

## 1. Correctness / bugs

| # | Severity | Location | Issue | Suggested fix |
|---|---|---|---|---|
| 1 | blocker | line 2 | `System.Collegctions.Generic` — typo, will not compile. | `using System.Collections.Generic;` |
| 2 | major | line 44 | `random.Next(0, 1)` — `maxValue` is **exclusive**, so this always returns `0` and the name is always `"Bob"`. `GetBobs` therefore returns everything and "Betty" is dead. | `random.Next(0, 2)`. Better: `random.Next(2) == 0`. |
| 3 | major | line 43 | `new Random()` is constructed **inside the loop**. On .NET Framework the time‑based seed makes consecutive instances produce identical sequences; it's wasteful everywhere. | Create one `Random` (field or `Random.Shared` on .NET 6+) outside the loop. |
| 4 | major | lines 51, 64 | `* 356` — a year is **365** days. Ages/thresholds are ~2.5 days short per decade. | Use `365`, or compute with `DateTime`/`DateOnly` arithmetic (`AddYears`) instead of `TimeSpan`. |
| 5 | major | lines 71‑74 | The `> 255` branch computes `(p.Name + " " + lastName).Substring(0, 255)` and **throws the result away** — the method still returns the full untruncated string. Also `(p.Name.Length + lastName)` concatenates an `int` to a `string` ("`7Smith`") then measures *that* length — almost certainly not the intended check. | `var full = $"{p.Name} {lastName}"; return full.Length > 255 ? full[..255] : full;` |
| 6 | major | lines 69‑70 | `if (lastName.Contains("test")) return p.Name;` — silently drops the surname for any name containing "test" (e.g. "Bestest"). Looks like leftover test scaffolding. | Remove it, or make the rule explicit and documented. |
| 7 | minor | lines 53‑57 | `catch (Exception e) { throw new Exception("Something failed in user creation"); }` — swallows the original exception (no `InnerException`), loses the stack trace, catches far too broadly, and `e` is unused (warning). The only code inside can't realistically throw. | Delete the try/catch. If you must wrap, `throw new InvalidOperationException("...", e);` and catch a specific type. |
| 8 | minor | line 12 | `: this(name, Under16.Date)` passes a `DateTime` (`.Date`) into the `DateTime` overload — fine — but `Under16` is a `DateTimeOffset` named "Under16" holding a date **15** years ago, not 16. Off‑by‑one and misleading name. | Rename to `DefaultDob` / `FifteenYearsAgo`; pick 15 or 16 deliberately. |
| 9 | nit | line 11 | `DOB` is `DateTimeOffset` but the only constructor that sets it takes `DateTime` — the offset information is never meaningfully used. | Make `DOB` a `DateOnly` (birth dates have no time or zone) or `DateTime`, consistently. |

## 2. Style & naming conventions

- **`People` should be `Person`** — it models one individual; the `List<People>` reads wrong ("a list of peoples").
- **`BirthingUnit`** is an odd, faintly off‑putning name for what is a `PersonRepository` / `PeopleService`.
- **`GetPeople(int i)`** — parameter `i` is a *count*; name it `count`. Loop variable `j` is then free to be `i` or better `_`.
- **`GetBobs`** hard‑codes the magic string `"Bob"` (and `"Betty"`), in three places. Extract constants or an enum.
- Comments: `// Creates a dandon Name` (→ "random"), `// Dont think this should ever happen`, `// Adds new people to the list` (redundant). Fix typos or delete.
- Formatting is inconsistent: single‑space indentation in `People` (lines 9‑15) vs four‑space elsewhere; `}}` on line 16 hides the class close brace. Run a formatter / `dotnet format`.
- `GetPeople` **mutates and returns the shared `_people` field**. A caller that calls it twice gets a growing list and a reference it can mutate. Return a new list / `IReadOnlyList<Person>`.

## 3. Design & best practices

- **XML docs are wrong**, which is worse than none:
  - `_people` is documented `/// MaxItemsToRetrieve`.
  - `GetPeople` documents `<param name="j">` (the param is `i`) and `<returns>List<object></returns>` (it's `List<People>`).
- **`People` is effectively immutable but not sealed** and exposes `private set` — consider a `record` or a primary constructor; validate `name` is non‑null/non‑empty and `dob` is not in the future.
- **No dependency injection / seam for `Random`** — makes `GetPeople` non‑deterministic and hard to unit test. Inject an `IRandom` or a `Func<int,int,int>`, or pass a seed.
- **`GetBobs` is `private` and unused** — dead code, or it should be `public`/tested. The `olderThan30` ternary duplicates the `x.Name == "Bob"` predicate; factor it.
- `GetMarried` mixes two responsibilities (name formatting + length policy) and hard‑codes `255` — extract the limit to a named constant and document why 255.
- Nullability: the project targets modern C#; `Name` could be non‑nullable, and public methods should guard against `null` `People p` / `string lastName` in `GetMarried`.

## 4. Performance

- Item 3 above (`new Random()` per iteration) is the main one.
- `GetBobs` builds the `DateTime.Now.Subtract(...)` bound inside the `Where` predicate → recomputed per element. Hoist it to a local.
- `DateTime.Now` (local, item 4) should be `DateTime.UtcNow` for age math — `.Now` also does a timezone lookup each call.
- Minor: `_people.Where(...)` returns a lazy `IEnumerable`; fine, but callers may enumerate twice. Consider materialising or documenting.

## 5. Maintainability & readability

- The file won't build, so nothing here is currently covered by tests. After the fixes, add unit tests for `GetMarried` (short name, exactly‑255, over‑255, `null`) and `GetBobs` (with an injected RNG/seed).
- Method bodies are short, which is good; the nesting in `GetMarried` and the loop try/catch add noise that removal fixes.
- Consider splitting the file: `Person.cs` + `PeopleService.cs`.

---

## Suggested rewrite (illustrative — not committed)

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

namespace Utility.Valocity.ProfileHelper;

public sealed record Person(string Name, DateOnly Dob)
{
    private static readonly DateOnly DefaultDob =
        DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));

    public Person(string name) : this(name, DefaultDob) { }
}

public sealed class PeopleService
{
    private const int MaxMarriedNameLength = 255;
    private static readonly string[] FirstNames = { "Bob", "Betty" };

    private readonly List<Person> _people = new();
    private readonly Random _random;

    public PeopleService(Random? random = null) => _random = random ?? Random.Shared;

    public IReadOnlyList<Person> Generate(int count)
    {
        for (var n = 0; n < count; n++)
        {
            var name = FirstNames[_random.Next(FirstNames.Length)];
            var age = _random.Next(18, 85);
            _people.Add(new Person(name, DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-age))));
        }
        return _people.AsReadOnly();
    }

    public IEnumerable<Person> GetByName(string name, int? maxAge = null)
    {
        var cutoff = maxAge is { } m
            ? DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-m))
            : (DateOnly?)null;

        return _people.Where(p =>
            p.Name == name && (cutoff is null || p.Dob >= cutoff));
    }

    public string MarriedName(Person person, string lastName)
    {
        ArgumentNullException.ThrowIfNull(person);
        ArgumentException.ThrowIfNullOrEmpty(lastName);

        var full = $"{person.Name} {lastName}";
        return full.Length > MaxMarriedNameLength ? full[..MaxMarriedNameLength] : full;
    }
}
```

## Verdict

**Request changes.** Fix the compile error (#1) and the correctness bugs (#2, #4, #5, #6) before
merge; the naming/design items can follow in a small cleanup PR. Happy to pair on the `Random`
seam if useful.
