using Npgsql;

namespace MediCare;

// Operacje odczytu dla placówek i lekarzy (publiczne — bez auth-key).
// Wyjścia zgodne z DanePlacowkiStruct / DaneLekarzaStruct z IO.md v2.0.
public class HospitalManager
{
    private readonly NpgsqlConnection _connection;

    public HospitalManager(NpgsqlConnection connection)
    {
        _connection = connection;
    }

    public List<DanePlacowkiBasic> GetHospitals()
    {
        var list = new List<DanePlacowkiBasic>();

        using var cmd = _connection.CreateCommand();
        cmd.CommandText = @"
            SELECT h.id, h.name, h.address, h.region_id, r.name
            FROM hospitals h
            JOIN regions r ON r.id = h.region_id
            ORDER BY h.id";

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(new DanePlacowkiBasic(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt32(3),
                reader.GetString(4)));

        return list;
    }

    public DanePlacowki? GetHospital(int id)
    {
        int hospitalId, regionId;
        string name, address, regionName;

        using (var cmd = _connection.CreateCommand())
        {
            cmd.CommandText = @"
                SELECT h.id, h.name, h.address, h.region_id, r.name
                FROM hospitals h
                JOIN regions r ON r.id = h.region_id
                WHERE h.id = @id";
            cmd.Parameters.AddWithValue("id", id);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return null;

            hospitalId = reader.GetInt32(0);
            name = reader.GetString(1);
            address = reader.GetString(2);
            regionId = reader.GetInt32(3);
            regionName = reader.GetString(4);
        } // reader zamknięty — dopiero teraz druga komenda na tym samym połączeniu (fix z testów)

        return BuildHospital(hospitalId, name, address, regionId, regionName);
    }

    public DaneLekarza? GetDoctor(int id)
    {
        using var cmd = _connection.CreateCommand();
        cmd.CommandText = @"
            SELECT d.id, d.name, d.surname, s.name, h.id, h.name
            FROM doctors d
            JOIN specialties s ON s.id = d.specialty_id
            JOIN hospitals h ON h.id = d.hospital_id
            WHERE d.id = @id";
        cmd.Parameters.AddWithValue("id", id);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
            return null;

        return new DaneLekarza(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetString(3),
            reader.GetInt32(4),
            reader.GetString(5));
    }

    private DanePlacowki BuildHospital(int hospitalId, string name, string address, int regionId, string regionName)
    {
        var doctors = new List<DaneLekarza>();

        using var cmd = _connection.CreateCommand();
        cmd.CommandText = @"
            SELECT d.id, d.name, d.surname, s.name, h.id, h.name
            FROM doctors d
            JOIN specialties s ON s.id = d.specialty_id
            JOIN hospitals h ON h.id = d.hospital_id
            WHERE d.hospital_id = @id
            ORDER BY d.surname";
        cmd.Parameters.AddWithValue("id", hospitalId);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            doctors.Add(new DaneLekarza(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetInt32(4),
                reader.GetString(5)));

        return new DanePlacowki(hospitalId, name, address, regionId, regionName, doctors);
    }
}
