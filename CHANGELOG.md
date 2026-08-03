# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.1.0] - 2026-08-03

### Added

- Fluent, generic reconciliation pipeline: `Reconciliation.Between(left, right).MatchOn(...).ThenMatchOn(...).ThenMatchGroups(...).Run()` over any caller-defined record types.
- Exact key matching with composite keys (repeat `MatchOn` or `Key`); keyed passes are dictionary-based, O(n + m) per pass, with a timed 100k x 100k linearity test in the suite.
- Amount criteria: absolute tolerance and percentage-of-right tolerance, inclusive boundaries, zero (exact) default.
- Date window criteria with direction control: `Either`, `LeftMayBeLater`, `RightMayBeLater`; inclusive boundary.
- One-to-many group passes for gross-vs-net settlement: one right record against the sum of remaining left records sharing an explicit group key, with amount tolerance and fee variance reporting.
- Immutable results: matched pairs (pass number, pass description, signed amount and date variances), matched groups (left total, right amount, variance), unmatched lists in original stream order, and a summary of counts plus amount-bearing totals (`AmountBearingMatchedLeftTotal`, `AmountBearingMatchedRightTotal`, `AmountBearingVarianceTotal`).
- `ReconciliationResult.SumAmounts(leftAmount, rightAmount)` returning `AmountTotals`: true totals over every match made by every pass plus everything unmatched, with matched plus unmatched always equal to the input totals on each side.
- Aging of unmatched items on either side into 0-7, 8-30, 31-90, and 91+ day buckets, with custom bucket bounds.
- Documented determinism guarantees: passes run in declaration order over remaining records only, every record matches at most once, ties resolve first-by-original-order, identical input yields identical output, and null never equals null (a record whose key selector returns null never key-matches; it surfaces in the unmatched lists).
- Fail-loud validation at build time: null selectors throw `ArgumentNullException`, negative tolerances and windows throw `ArgumentOutOfRangeException`, passes without criteria throw `InvalidOperationException`.
- `decimal` in every money path; zero runtime dependencies; SourceLink (GitHub), deterministic CI builds, and `.snupkg` symbol packages.
