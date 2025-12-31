namespace RentACarAPI.Application.Users.Contracts;

public sealed record MeResponse(
    int Id,
    string FullName,
    string Email,
    string Phone,
    string DrivingLicenseNumber,
    bool IsActive);
