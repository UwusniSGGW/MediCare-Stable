namespace MediCare.Enums;

public enum StatusCode : uint
{
    Ok = 0,
    Error = 1,
    Unauthorized = 2,   
    NotFound = 3,
    ValidationError = 4,   
    Conflict = 5
}