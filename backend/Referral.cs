namespace MediCare;

public class Referral
{
    public int Id { get; }
    public string NrSkierowania { get; }
    public int PatientId { get; }
    public int SpecialtyId { get; }
    public DateOnly IssueDate { get; }
    public bool IsUsed { get; }

    public Referral(int id, string nrSkierowania, int patientId, int specialtyId,
                    DateOnly issueDate, bool isUsed)
    {
        Id = id;
        NrSkierowania = nrSkierowania;
        PatientId = patientId;
        SpecialtyId = specialtyId;
        IssueDate = issueDate;
        IsUsed = isUsed;
    }
}