namespace Hattrick.Domain.Finances;

public record Money(decimal Amount, string Currency = "EUR")
{
    public static Money Zero(string currency = "EUR") => new(0m, currency);
    // Addition, Subtraction, Multiplication, and Division operators, syntax sugar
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

    public static Money operator *(Money m, decimal factor)
        => new Money(m.Amount * factor, m.Currency);

    public static Money operator *(decimal factor, Money m)
        => new Money(m.Amount * factor, m.Currency);

    public static Money operator /(Money m, decimal divisor)
        => new Money(m.Amount / divisor, m.Currency);

    public bool IsNegative => Amount < 0m;
}