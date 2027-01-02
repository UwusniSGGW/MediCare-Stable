namespace MediCare;

public class Referral
{
    public int Id { get; }
    public int PatientId { get; }
    public int SpecialtyId { get; }
    public DateOnly IssueDate { get; }
    public bool IsUsed { get; }

    public Referral(int id, int patientId, int specialtyId,
                    DateOnly issueDate, bool isUsed)
    {
        Id = id;
        PatientId = patientId;
        SpecialtyId = specialtyId;
        IssueDate = issueDate;
        IsUsed = isUsed;
    }
}