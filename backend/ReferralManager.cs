using Npgsql;

namespace MediCare;

public class ReferralManager
{
    private readonly NpgsqlConnection _connection;

    public ReferralManager(NpgsqlConnection connection)
    {
        _connection = connection;
    }

    public Referral RegisterReferral(int patientId, int specialtyId)
    {
        using var cmd = _connection.CreateCommand();

        cmd.CommandText = @"
            INSERT INTO referrals (patient_id, specialty_id)
            VALUES (@patientId, @specialtyId)
            RETURNING id, patient_id, specialty_id, issue_date, is_used";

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
            SELECT id, patient_id, specialty_id, issue_date, is_used
            FROM referrals
            WHERE id = @referralId AND patient_id = @patientId";

        cmd.Parameters.AddWithValue("patientId", patientId);
        cmd.Parameters.AddWithValue("referralId", referralId);

        using var reader = cmd.ExecuteReader();

        if (!reader.Read())
            return null;

        return ReadReferral(reader);
    }

    private static Referral ReadReferral(NpgsqlDataReader reader)
    {
        return new Referral(
            reader.GetInt32(0),
            reader.GetInt32(1),
            reader.GetInt32(2),
            DateOnly.FromDateTime(reader.GetDateTime(3)),
            reader.GetBoolean(4)
        );
    }
}