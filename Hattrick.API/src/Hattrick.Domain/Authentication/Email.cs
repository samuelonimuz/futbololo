namespace Hattrick.Domain.Authentication;

public class Email
{
    public string Value { get; private set; }
    public Email()
    {
        Value = string.Empty;
    }
    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
        {
            throw new ArgumentException("Email is not valid.", nameof(value));
        }

        Value = value;
    }

    public override string ToString()
    {
        return Value;
    }
}