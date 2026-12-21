namespace Szpital;

public class Patient
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Surname { get; private set; }
    public Pesel Pesel { get; private set; }
    public Email Email { get; private set; }
    public string Phone { get; private set; }

    public Patient(string name, string surname, Pesel pesel, Email email, string phone)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(surname))
            throw new ArgumentException("Imię i nazwisko są wymagane.");

        Name = name.Trim();
        Surname = surname.Trim();
        Pesel = pesel ?? throw new ArgumentNullException(nameof(pesel));
        UpdateContact(email, phone);
    }

    public void UpdateContact(Email newEmail, string newPhone)
    {
        Email = newEmail ?? throw new ArgumentNullException(nameof(newEmail));

        if (string.IsNullOrWhiteSpace(newPhone))
            throw new ArgumentException("Numer telefonu jest wymagany.");

        Phone = newPhone.Trim();
    }

    public bool IsAdult(DateOnly asOfDate) => Pesel.CalculateAge(asOfDate) >= 18;
}