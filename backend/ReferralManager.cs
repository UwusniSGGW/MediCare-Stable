using Npgsql;
using System.Text.RegularExpressions;

namespace MediCare;

// Obsługa skierowań. Numer skierowania nadaje LEKARZ i pacjent podaje go przy rejestracji.
// Format: 3 litery specjalizacji + 6 cyfr, np. kar123456 (Kardiologia), der765432 (Dermatologia).
// Walidacja: format + zgodność prefiksu ze specjalizacją + unikalność w bazie (unique index).
public class ReferralManager
{
    private static readonly Regex NrSkierowaniaRegex = new("^[a-z]{3}[0-9]{6}$", RegexOptions.Compiled);

    private readonly NpgsqlConnection _connection;

    public ReferralManager(NpgsqlConnection connection)
    {
        _connection = connection;
    }

    public Referral RegisterReferral(int patientId, int specialtyId, string nrSkierowania)
    {
        ValidateNumberFormat(nrSkierowania);

        var specialtyName = GetSpecialtyName(specialtyId)
            ?? throw new ArgumentException("Specjalizacja o podanym id nie istnieje.", nameof(specialtyId));

        var prefix = nrSkierowania[..3];
        if (!specialtyName.ToLowerInvariant().StartsWith(prefix))
            throw new ArgumentException(
                $"Prefiks numeru ({prefix}) nie zgadza się ze specjalizacją ({specialtyName}).",
                nameof(nrSkierowania));

        using var cmd = _connection.CreateCommand();

        cmd.CommandText = @"
            INSERT INTO referrals (nr_skierowania, patient_id, specialty_id)
            VALUES (@nrSkierowania, @patientId, @specialtyId)
            RETURNING id, nr_skierowania, patient_id, specialty_id, issue_date, is_used";

        cmd.Parameters.AddWithValue("nrSkierowania", nrSkierowania);
        cmd.Parameters.AddWithValue("patientId", patientId);
        cmd.Parameters.AddWithValue("specialtyId", specialtyId);

        using var reader = cmd.ExecuteReader();

        if (!reader.Read())
            throw new InvalidOperationException("Nie dodano skierowania.");

        return ReadReferral(reader);
    }

    public List<int> GetReferralIds(int patientId, int page, int count)
    {
        var ids = new List<int>();

        using var cmd = _connection.CreateCommand();

        cmd.CommandText = @"
            SELECT id FROM referrals
            WHERE patient_id = @patientId
            ORDER BY id
            LIMIT @count OFFSET @offset";

        cmd.Parameters.AddWithValue("patientId", patientId);
        cmd.Parameters.AddWithValue("count", count);
        cmd.Parameters.AddWithValue("offset", (long)page * count);

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
            ids.Add(reader.GetInt32(0));

        return ids;
    }

    public Referral? GetReferral(int patientId, int referralId)
    {
        using var cmd = _connection.CreateCommand();

        cmd.CommandText = @"
            SELECT id, nr_skierowania, patient_id, specialty_id, issue_date, is_used
            FROM referrals
            WHERE id = @referralId AND patient_id = @patientId";

        cmd.Parameters.AddWithValue("referralId", referralId);
        cmd.Parameters.AddWithValue("patientId", patientId);

        using var reader = cmd.ExecuteReader();

        if (!reader.Read())
            return null;

        return ReadReferral(reader);
    }

    private string? GetSpecialtyName(int specialtyId)
    {
        using var cmd = _connection.CreateCommand();
        cmd.CommandText = "SELECT name FROM specialties WHERE id = @id";
        cmd.Parameters.AddWithValue("id", specialtyId);

        return cmd.ExecuteScalar() as string;
    }

    private static void ValidateNumberFormat(string nrSkierowania)
    {
        if (string.IsNullOrWhiteSpace(nrSkierowania) || !NrSkierowaniaRegex.IsMatch(nrSkierowania))
            throw new ArgumentException(
                "Numer skierowania musi mieć format: 3 litery specjalizacji + 6 cyfr (np. kar123456).",
                nameof(nrSkierowania));
    }

    private static Referral ReadReferral(NpgsqlDataReader reader)
    {
        return new Referral(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetInt32(2),
            reader.GetInt32(3),
            DateOnly.FromDateTime(reader.GetDateTime(4)),
            reader.GetBoolean(5)
        );
    }
}
