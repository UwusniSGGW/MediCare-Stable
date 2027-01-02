namespace MediCare;

// Snapshot skierowania z bazy — czyste dane, bez logiki (stąd record, nie class).
// Zachowanie (rezerwacja, wykorzystanie) siedzi w ReferralManager / przyszłych managerach.
public record Referral(
    int Id,
    string NrSkierowania,
    int PatientId,
    int SpecialtyId,
    DateOnly IssueDate,
    bool IsUsed);
