#nullable enable
using System;

namespace Application.Contracts.Identity;

public sealed record RegisterUserRequest(
    string Login,
    string Email,
    string Phone,
    string Password,
    string FirstName,
    string LastName,
    string Gender,
    DateTime? DateOfBirth,
    int ExperienceMonths,
    string EmergencyContactName,
    string EmergencyContactPhone,
    bool ConsentToPdProcessing);