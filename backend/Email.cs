namespace MediCare;


public record Email
{
    public string Value { get; }

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
            throw new ArgumentException("Niepoprawny adres e-mail.");

        Value = value.Trim().ToLowerInvariant();
    }

    public override string ToString() => Value;
}