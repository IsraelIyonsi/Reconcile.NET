namespace Reconcile.Net;

/// <summary>Aggregate counts and amount totals for one reconciliation run.</summary>
/// <param name="MatchedPairCount">The number of one-to-one matched pairs.</param>
/// <param name="MatchedGroupCount">The number of matched groups.</param>
/// <param name="MatchedLeftCount">The number of left records matched by any pass, including group members.</param>
/// <param name="MatchedRightCount">The number of right records matched by any pass.</param>
/// <param name="UnmatchedLeftCount">The number of left records no pass matched.</param>
/// <param name="UnmatchedRightCount">The number of right records no pass matched.</param>
/// <param name="TotalMatchedAmountLeft">The sum of left amounts over matches made by passes that declared an amount criterion. Passes without an amount criterion cannot contribute because they never read an amount.</param>
/// <param name="TotalMatchedAmountRight">The sum of right amounts over matches made by passes that declared an amount criterion.</param>
/// <param name="TotalAmountVariance">The signed net of left minus right over matches made by passes that declared an amount criterion.</param>
public sealed record ReconciliationSummary(
    int MatchedPairCount,
    int MatchedGroupCount,
    int MatchedLeftCount,
    int MatchedRightCount,
    int UnmatchedLeftCount,
    int UnmatchedRightCount,
    decimal TotalMatchedAmountLeft,
    decimal TotalMatchedAmountRight,
    decimal TotalAmountVariance);
