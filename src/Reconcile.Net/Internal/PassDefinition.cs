namespace Reconcile.Net.Internal;

internal abstract class PassDefinition<TLeft, TRight>
{
    private const int SingleKeyPartCount = 1;
    private const string KeyToken = "Key";
    private const string CompositeKeyTokenFormat = "Key[{0}]";
    private const string CriteriaSeparator = " + ";

    public List<KeyPart<TLeft, TRight>> KeyParts { get; } = new();

    public AmountCriterion<TLeft, TRight>? Amount { get; set; }

    public abstract void Execute(MatchContext<TLeft, TRight> context, int passNumber);

    public abstract string Describe();

    protected CompositeKey LeftKeyOf(TLeft item) => KeyOf(item, static (part, value) => part.Left(value));

    protected CompositeKey RightKeyOf(TRight item) => KeyOf(item, static (part, value) => part.Right(value));

    protected string DescribeCriteria(DateCriterion<TLeft, TRight>? date)
    {
        var tokens = new List<string>();
        if (KeyParts.Count == SingleKeyPartCount)
        {
            tokens.Add(KeyToken);
        }
        else if (KeyParts.Count > SingleKeyPartCount)
        {
            tokens.Add(string.Format(
                System.Globalization.CultureInfo.InvariantCulture, CompositeKeyTokenFormat, KeyParts.Count));
        }

        if (Amount is not null)
        {
            tokens.Add(Amount.Describe());
        }

        if (date is not null)
        {
            tokens.Add(date.Describe());
        }

        return string.Join(CriteriaSeparator, tokens);
    }

    private CompositeKey KeyOf<TItem>(TItem item, Func<KeyPart<TLeft, TRight>, TItem, object?> selectPart)
    {
        var values = new object?[KeyParts.Count];
        for (var i = 0; i < KeyParts.Count; i++)
        {
            values[i] = selectPart(KeyParts[i], item);
        }

        return new CompositeKey(values);
    }
}
