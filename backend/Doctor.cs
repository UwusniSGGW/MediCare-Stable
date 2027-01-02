namespace MediCare;

public class Doctor
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Surname { get; private set; }
    public Specialty Specialty { get; private set; }

    private Doctor() { }

    public Doctor(string name, string surname, Specialty specialty)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(surname))
            throw new ArgumentException("Imię i nazwisko są wymagane.");

        Name = name.Trim();
        Surname = surname.Trim();
        Specialty = specialty ?? throw new ArgumentNullException(nameof(specialty));
    }
}