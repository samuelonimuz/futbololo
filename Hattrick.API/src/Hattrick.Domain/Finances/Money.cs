namespace Hattrick.Domain.Finances;

public record Money(decimal Amount, string Currency = "EUR")
{
    public static Money Zero(string currency = "EUR") => new(0m, currency);

    public static Money operator +(Money a, Money b)
    {
        if (a.Currency != b.Currency) throw new InvalidOperationException("Currency mismatch.");
        return new Money(a.Amount + b.Amount, a.Currency);
    }

    public static Money operator -(Money a, Money b)
    {
        if (a.Currency != b.Currency) throw new InvalidOperationException("Currency mismatch.");
        return new Money(a.Amount - b.Amount, a.Currency);
    }

    public bool IsNegative => Amount < 0m;
}