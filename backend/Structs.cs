namespace MediCare;

public record DaneLekarza(int Id, string Imie, string Nazwisko, string Specjalnosc, int IdSzpitala, string Szpital);

public record DanePlacowkiBasic(int Id, string Nazwa, string Adres, int RegionId, string Region);

public record DanePlacowki(int Id, string Nazwa, string Adres, int RegionId, string Region, List<DaneLekarza> Lekarze);
