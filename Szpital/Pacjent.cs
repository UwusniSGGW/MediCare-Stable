namespace Szpital;
public class Pacjent
{

    public Guid Id { get; private set; }
    public string Imie { get; private set; }
    public string Nazwisko { get; private set; }
    public Pesel Pesel { get; private set; }
    public Email Email { get; private set; }
    public string Telefon { get; private set; }
    
    public Pacjent(string imie, string nazwisko, Pesel pesel, Email email, string telefon)
    {
        if (string.IsNullOrWhiteSpace(imie) || string.IsNullOrWhiteSpace(nazwisko))
            throw new ArgumentException("Imię i nazwisko są wymagane.");

        Id = Guid.NewGuid();
        Imie = imie.Trim();
        Nazwisko = nazwisko.Trim();
        Pesel = pesel ?? throw new ArgumentNullException(nameof(pesel));
        ZaktualizujKontakt(email, telefon);
    }

    public void ZaktualizujKontakt(Email nowyEmail, string nowyTelefon)
    {
        Email = nowyEmail ?? throw new ArgumentNullException(nameof(nowyEmail));
        
        if (string.IsNullOrWhiteSpace(nowyTelefon))
            throw new ArgumentException("Numer telefonu jest wymagany.");
            
        Telefon = nowyTelefon.Trim();
    }

    public bool CzyPelnoletni(DateOnly asOfDate) => Pesel.CalculateAge(asOfDate) >= 18;
    
}