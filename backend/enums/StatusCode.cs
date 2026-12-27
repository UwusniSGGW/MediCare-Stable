namespace MediCare.Enums;

public enum StatusCode : uint
{
	Ok = 0,
	UnknownError = 1,
	Unauthorized = 2,
	InvalidCredentials = 3,
	ValidationError = 4,
	UserAlreadyExists = 5,
	NotFound = 6,
	SlotUnavailable = 7,
	ReferralAlreadyUsed = 8,
	InternalError = 9
}