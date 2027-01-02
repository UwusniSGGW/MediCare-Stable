namespace MediCare;

public class Hospital
{
    private readonly List<Doctor> _doctors = new();

    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Address { get; private set; }
    public int RegionId { get; private set; }
    public IReadOnlyList<Doctor> Doctors => _doctors.AsReadOnly();

    private Hospital() { }

    public Hospital(string name, string address, int regionId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Sprawdź nazwę");
        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Sprawdź adres");
        if (regionId < 1)
            throw new ArgumentException("Sprawdź id regionu");

        Name = name.Trim();
        Address = address.Trim();
        RegionId = regionId;
    }

    public bool HasSpecialty(string specialtyName) =>
        _doctors.Any(d => d.Specialty.Name == specialtyName);

    public IReadOnlyList<Doctor> GetDoctorsBySpecialty(string specialtyName) =>
        _doctors.Where(d => d.Specialty.Name == specialtyName).ToList();
}