using System;
using System.Data.Common;
using System.Threading;

namespace MediCare;

public sealed class ReservationManager
{
    private static readonly Lock _threadLock = new();
    private readonly Func<DbConnection> _createConnection;

    public ReservationManager(Func<DbConnection> createConnection)
    {
        _createConnection = createConnection
            ?? throw new ArgumentNullException(nameof(createConnection));
    }

    // Id pacjenta musi pochodzić ze zweryfikowanej sesji.
    public (bool Success, string? Error) Reserve(
        int appointmentId, int referralId, int patientId)
    {
        if (appointmentId <= 0 || referralId <= 0 || patientId <= 0)
            return (false, "InvalidData");

        lock (_threadLock)
        {
            try
            {
                using var connection = _createConnection();
                connection.Open();

                using var transaction = connection.BeginTransaction();

                // Blokujemy termin w bazie do końca transakcji.
                int specialtyId;
                using (var command = CreateCommand(connection, transaction, """
                    SELECT a.specialty_id, a.referral_id, s.name
                    FROM appointments a
                    JOIN statuses s ON s.id = a.status_id
                    WHERE a.id = @appointmentId
                    FOR UPDATE OF a
                    """, ("@appointmentId", appointmentId)))
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return (false, "AppointmentNotFound");

                    if (!reader.IsDBNull(1) || reader.GetString(2) != "available")
                        return (false, "SlotUnavailable");

                    specialtyId = reader.GetInt32(0);
                }

                // Sprawdzamy spójność skierowania i rezerwacji.
                using (var command = CreateCommand(connection, transaction, """
                    SELECT specialty_id, is_used
                    FROM referrals
                    WHERE id = @referralId AND patient_id = @patientId
                    FOR UPDATE
                    """, ("@referralId", referralId), ("@patientId", patientId)))
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return (false, "ReferralNotFound");

                    if (reader.GetBoolean(1))
                        return (false, "ReferralAlreadyUsed");

                    if (reader.GetInt32(0) != specialtyId)
                        return (false, "SpecialtyMismatch");
                }

                using (var command = CreateCommand(connection, transaction, """
                    UPDATE appointments
                    SET referral_id = @referralId,
                        status_id = (SELECT id FROM statuses WHERE name = 'booked')
                    WHERE id = @appointmentId
                      AND start_date > LOCALTIMESTAMP
                    """, ("@referralId", referralId), ("@appointmentId", appointmentId)))
                {
                    if (command.ExecuteNonQuery() != 1)
                        return (false, "SlotUnavailable");
                }

                using (var command = CreateCommand(connection, transaction, """
                    UPDATE referrals
                    SET is_used = TRUE
                    WHERE id = @referralId AND is_used = FALSE
                    """, ("@referralId", referralId)))
                {
                    if (command.ExecuteNonQuery() != 1)
                        return (false, "ReferralAlreadyUsed");
                }

                // Zapisujemy obie zmiany razem.
                transaction.Commit();
                return (true, null);
            }
            catch (DbException)
            {
                return (false, "DatabaseError");
            }
        }
    }

    private static DbCommand CreateCommand(
        DbConnection connection,
        DbTransaction transaction,
        string sql,
        params (string Name, int Value)[] parameters)
    {
        var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;

        foreach (var (name, value) in parameters)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value;
            command.Parameters.Add(parameter);
        }

        return command;
    }
}
