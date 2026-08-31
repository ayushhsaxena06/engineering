# Trade-offs

| Decision | Gained | Gave up | Why acceptable |
|---|---|---|---|
| `switch`/enum over Strategy pattern | Less code, one file, easy to read end-to-end | A ready-made extension point for plug-in item rules | Kata has 5 closed categories; refactor to strategies later is mechanical if ever needed |
| Kept members instance (not `static`) | Minimal diff — `Program.Main` untouched | The (cosmetic) `static` tidy the README offers | No behavioural or design benefit to `static` here |
| `name.Contains("Conjured")` | New rule covers all conjured products | A stray item literally named "…Conjured…" that wasn't meant to be conjured would be caught | No such item exists; documented as an assumption; trivially tightened to a prefix check |
| Characterization tests target observed behaviour, incl. legacy quirks | Safe refactor; regressions caught immediately | Tests encode "what it does", not "what a spec says" — a latent legacy bug would be frozen in | The kata's base rules are already correct; the one intended behavioural change (Conjured) has its own tests that supersede the legacy ones |
| Helpers clamp toward the bound and skip out-of-range values | Byte-for-byte parity with legacy edge handling | A "cleaner" unconditional `Math.Clamp` that would also normalise bad input | README guarantees valid input; parity keeps the refactor provably equivalent |
| Golden master fixed at 2 days | Cheap, stable cross-item check | Longer horizons (concert rollover, multi-week decay) aren't snapshot-tested | Per-category theories already cover the transitions; a longer snapshot is brittle to hand-verify |
| Did not touch `Console.ReadKey()` in `Main` | Stayed within scope | The console app still can't run in a non-interactive shell (throws on `ReadKey`) | Out of scope; behaviour verified by tests and a throwaway demo harness instead |
