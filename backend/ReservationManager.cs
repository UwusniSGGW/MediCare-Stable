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
