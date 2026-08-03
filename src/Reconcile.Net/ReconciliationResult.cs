using Reconcile.Net.Internal;

namespace Reconcile.Net;

/// <summary>The immutable outcome of one reconciliation run.</summary>
/// <typeparam name="TLeft">The record type of the left stream.</typeparam>
/// <typeparam name="TRight">The record type of the right stream.</typeparam>
public sealed class ReconciliationResult<TLeft, TRight>
{
    internal ReconciliationResult(
        IReadOnlyList<MatchedPair<TLeft, TRight>> matched,
        IReadOnlyList<MatchedGroup<TLeft, TRight>> matchedGroups,
        IReadOnlyList<TLeft> unmatchedLeft,
        IReadOnlyList<TRight> unmatchedRight,
        ReconciliationSummary summary)
    {
        Matched = matched;
        MatchedGroups = matchedGroups;
        UnmatchedLeft = unmatchedLeft;
        UnmatchedRight = unmatchedRight;
        Summary = summary;
    }

    /// <summary>One-to-one matches, ordered by pass and then by original left order.</summary>
    public IReadOnlyList<MatchedPair<TLeft, TRight>> Matched { get; }

    /// <summary>One-to-many group matches, ordered by pass and then by original right order.</summary>
    public IReadOnlyList<MatchedGroup<TLeft, TRight>> MatchedGroups { get; }

    /// <summary>Left records no pass matched, in their original stream order.</summary>
    public IReadOnlyList<TLeft> UnmatchedLeft { get; }

    /// <summary>Right records no pass matched, in their original stream order.</summary>
    public IReadOnlyList<TRight> UnmatchedRight { get; }

    /// <summary>Aggregate counts and amount totals for this run.</summary>
    public ReconciliationSummary Summary { get; }

    /// <summary>Groups the unmatched left records into the default age bands: 0-7, 8-30, 31-90, and 90+ days.</summary>
    /// <param name="dateSelector">Selects the date a record was posted or should have settled.</param>
    /// <param name="asOf">The date ages are measured against. Ages are whole calendar days; future dates count as zero.</param>
    /// <returns>An aging report over <see cref="UnmatchedLeft"/>.</returns>
    /// <exception cref="ArgumentNullException">When <paramref name="dateSelector"/> is null.</exception>
    public AgingReport<TLeft> AgeUnmatchedLeft(Func<TLeft, DateTime> dateSelector, DateTime asOf)
        => AgingCalculator.Build(
            UnmatchedLeft, dateSelector, asOf, AgingCalculator.DefaultBucketUpperBoundsInDays);

    /// <summary>Groups the unmatched left records into custom age bands.</summary>
    /// <param name="dateSelector">Selects the date a record was posted or should have settled.</param>
    /// <param name="asOf">The date ages are measured against. Ages are whole calendar days; future dates count as zero.</param>
    /// <param name="bucketUpperBoundsInDays">Inclusive upper bounds of the closed bands, in days, strictly ascending and positive. A final open-ended band is always appended.</param>
    /// <returns>An aging report over <see cref="UnmatchedLeft"/>.</returns>
    /// <exception cref="ArgumentNullException">When <paramref name="dateSelector"/> or <paramref name="bucketUpperBoundsInDays"/> is null.</exception>
    /// <exception cref="ArgumentException">When <paramref name="bucketUpperBoundsInDays"/> is empty, not ascending, or not positive.</exception>
    public AgingReport<TLeft> AgeUnmatchedLeft(
        Func<TLeft, DateTime> dateSelector,
        DateTime asOf,
        IReadOnlyList<int> bucketUpperBoundsInDays)
        => AgingCalculator.Build(UnmatchedLeft, dateSelector, asOf, bucketUpperBoundsInDays);

    /// <summary>Groups the unmatched right records into the default age bands: 0-7, 8-30, 31-90, and 90+ days.</summary>
    /// <param name="dateSelector">Selects the date a record was posted or should have settled.</param>
    /// <param name="asOf">The date ages are measured against. Ages are whole calendar days; future dates count as zero.</param>
    /// <returns>An aging report over <see cref="UnmatchedRight"/>.</returns>
    /// <exception cref="ArgumentNullException">When <paramref name="dateSelector"/> is null.</exception>
    public AgingReport<TRight> AgeUnmatchedRight(Func<TRight, DateTime> dateSelector, DateTime asOf)
        => AgingCalculator.Build(
            UnmatchedRight, dateSelector, asOf, AgingCalculator.DefaultBucketUpperBoundsInDays);

    /// <summary>Groups the unmatched right records into custom age bands.</summary>
    /// <param name="dateSelector">Selects the date a record was posted or should have settled.</param>
    /// <param name="asOf">The date ages are measured against. Ages are whole calendar days; future dates count as zero.</param>
    /// <param name="bucketUpperBoundsInDays">Inclusive upper bounds of the closed bands, in days, strictly ascending and positive. A final open-ended band is always appended.</param>
    /// <returns>An aging report over <see cref="UnmatchedRight"/>.</returns>
    /// <exception cref="ArgumentNullException">When <paramref name="dateSelector"/> or <paramref name="bucketUpperBoundsInDays"/> is null.</exception>
    /// <exception cref="ArgumentException">When <paramref name="bucketUpperBoundsInDays"/> is empty, not ascending, or not positive.</exception>
    public AgingReport<TRight> AgeUnmatchedRight(
        Func<TRight, DateTime> dateSelector,
        DateTime asOf,
        IReadOnlyList<int> bucketUpperBoundsInDays)
        => AgingCalculator.Build(UnmatchedRight, dateSelector, asOf, bucketUpperBoundsInDays);
}
