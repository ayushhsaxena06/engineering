# Phase 0 — Environment & Baseline

**Goal:** a reproducible green build before any exercise work. No source changes.

## Tasks

### 0.1 Fork & remotes
- Fork `valocity-engineering-test/engineering-test` to your GitHub account.
- `git remote rename origin upstream` then add your fork as `origin`, OR re-point `origin`.
- Verify: `git remote -v` shows your fork as the push target.

### 0.2 Toolchain
- Install the **.NET 8.0 SDK** (README requirement). If staying on 9.0.x, record it as an
  assumption — confirmed to build/test the `net8.0` target cleanly.
- `git` here is only at the VS 2022 path
  (`...\Common7\IDE\CommonExtensions\Microsoft\TeamFoundation\Team Explorer\Git\cmd\git.exe`);
  add to `PATH` or use the full path.

### 0.3 Baseline build
- Run `build.bat` from PowerShell at repo root.
- Expected: restore → clean → build (0 warnings) → test (1 passed) → "Build completed successfully!".
- Compare console output to `images/build_output.png`.

### 0.4 Working conventions
- Branches: `exercise-1-code-review`, `exercise-2-gilded-rose` (or split 2 further).
- Commit style: short imperative subject, body explains *why*. One logical change per commit.
- Create `docs/` for all written deliverables (this folder).

## Acceptance criteria
- [ ] Fork exists; `origin` points to it.
- [ ] `build.bat` exits 0 with output matching the screenshot.
- [ ] `dotnet --info` records the SDK version actually used.
- [ ] Branch + commit conventions written down (in `docs/plan.md` or a CONTRIBUTING note).

## Effort: ~30 min
