namespace MediCare;

public record Pesel
{
    private const int PeselLength = 11;
    private static readonly int[] Weights = [1, 3, 7, 9, 1, 3, 7, 9, 1, 3];

    public string Value { get; }
    public DateOnly BirthDate { get; }

    public Pesel(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length != PeselLength || !value.All(char.IsDigit))
            throw new ArgumentException("PESEL musi składać się z dokładnie 11 cyfr.", nameof(value));

        if (!HasValidChecksum(value))
            throw new ArgumentException("Niepoprawna suma kontrolna numeru PESEL.", nameof(value));

        if (!TryExtractBirthDate(value, out var birthDate))
            throw new ArgumentException("Niepoprawna data urodzenia w numerze PESEL.", nameof(value));

        if (birthDate > DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("Data urodzenia nie może być z przyszłości.", nameof(value));

        Value = value;
        BirthDate = birthDate;
    }

    private static bool HasValidChecksum(string value)
    {
        int controlSum = 0;
        for (int i = 0; i < PeselLength - 1; i++)
        {
            int digit = value[i] - '0';
            controlSum += digit * Weights[i];
        }

        int expectedControlDigit = (10 - (controlSum % 10)) % 10;
        int actualControlDigit = value[PeselLength - 1] - '0';

        return expectedControlDigit == actualControlDigit;
    }

    private static bool TryExtractBirthDate(string value, out DateOnly birthDate)
    {
        birthDate = default;

        int yearPart = int.Parse(value.AsSpan(0, 2));
        int encodedMonth = int.Parse(value.AsSpan(2, 2));
        int day = int.Parse(value.AsSpan(4, 2));

        (int century, int month) = encodedMonth switch
        {
            >= 81 and <= 92 => (1800, encodedMonth - 80),
            >= 01 and <= 12 => (1900, encodedMonth),
            >= 21 and <= 32 => (2000, encodedMonth - 20),
            >= 41 and <= 52 => (2100, encodedMonth - 40),
            >= 61 and <= 72 => (2200, encodedMonth - 60),
            _ => (-1, -1)
        };

        if (century == -1)
            return false;

        int fullYear = century + yearPart;

        // Weryfikuje istnienie dnia w kalendarzu (w tym lata przestępne) bez rzucania wyjątków
        return DateOnly.TryParseExact(
            $"{fullYear:D4}-{month:D2}-{day:D2}",
            "yyyy-MM-dd",
            out birthDate);
    }
    
    public int CalculateAge(DateOnly asOfDate)
    {
        if (asOfDate < BirthDate)
            throw new ArgumentException("Data odniesienia nie może być wcześniejsza niż data urodzenia.", nameof(asOfDate));

        int age = asOfDate.Year - BirthDate.Year;

        if (BirthDate.AddYears(age) > asOfDate)
            age--;

        return age;
    }
    
}