namespace Hattrick.Domain.Authentication.Users;

public class Email
{
    public string Value { get; private set; }
    public Email()
    {
        Value = string.Empty;
    }
    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Email cannot be empty or whitespace.", nameof(value));
        }

        if (!IsValidEmail(value))
        {
            throw new ArgumentException("Email is not valid.", nameof(value));
        }
        
        Value = value.Trim().ToLowerInvariant();
    }

    private static bool IsValidEmail(string email)
    {
        if (email.Length > 254) // RFC 5321 limit
            return false;

        var emailRegex = @"^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$";
        
        return System.Text.RegularExpressions.Regex.IsMatch(email, emailRegex, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    }

    public override string ToString()
    {
        return Value;
    }
}